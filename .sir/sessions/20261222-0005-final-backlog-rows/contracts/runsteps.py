# BEGIN runsteps.py
# RUNSTEPS -- runs named `run:` steps of a GitHub Actions workflow locally, in workflow order
# (contract C1 of 20261222-0005-final-backlog-rows).
#
# Usage: python -I runsteps.py run <workflow.yml> <root> <log> [NAME=VALUE ...] -- <step name>...
#     Each named step's `run: |` block is taken verbatim from <workflow.yml>, dedented, written to
#     <log>.step<N>.ps1 and run as `pwsh -NoProfile -NonInteractive -File <that file>` with the working
#     directory <root>. The environment is the caller's, plus each NAME=VALUE given, plus GITHUB_ENV
#     set to <log>.env (created empty); after a step, every NAME=VALUE line in <log>.env is added to
#     the environment of the steps after it, as the GitHub runner does. Steps run in the order the
#     workflow declares them, whatever order they are named in.
#     <log> is created afresh. It receives the command line first, then for each step `STEP <name>`,
#     the script text, the script's full output (stdout and stderr together) and
#     `STEP <name> EXIT=<n>`; the run stops at the first non-zero exit with `RUN FAILED AT <name>`,
#     and otherwise ends `RUN COMPLETE`. The STEP ... EXIT lines and the final line are also printed.
# python -I runsteps.py selftest <work-dir>
#     writes a three-step fixture workflow into <work-dir> (an existing directory), runs it four
#     ways, and prints one CHECK line per expectation and then SELFTEST PASS=<n> FAIL=<n>.
import os
import re
import subprocess
import sys


def find_steps(workflow_path, names):
	lines = open(workflow_path, 'rb').read().decode('utf-8').replace('\r\n', '\n').split('\n')
	found = []
	for index, line in enumerate(lines):
		match = re.match(r'^(\s*)- name: (.+?)\s*$', line)
		if match is None or match.group(2) not in names:
			continue
		step_indent = len(match.group(1))
		body = []
		run_indent = None
		cursor = index + 1
		while cursor < len(lines):
			current = lines[cursor]
			stripped = current.strip()
			indent = len(current) - len(current.lstrip(' '))
			if stripped and indent <= step_indent:
				break
			if run_indent is None:
				if re.match(r'^\s*run: \|\s*$', current):
					run_indent = indent
			else:
				if stripped and indent <= run_indent:
					break
				body.append(current)
			cursor += 1
		if run_indent is None:
			sys.exit('step has no `run: |` block: ' + match.group(2))
		while body and not body[-1].strip():
			body.pop()
		margin = min(len(b) - len(b.lstrip(' ')) for b in body if b.strip())
		script = '\n'.join(b[margin:] if b.strip() else '' for b in body) + '\n'
		found.append((match.group(2), script))
	missing = [n for n in names if n not in [f[0] for f in found]]
	if missing:
		sys.exit('no such step: ' + ', '.join(missing))
	return found


def read_env_file(path):
	values = {}
	if os.path.exists(path):
		for line in open(path, 'rb').read().decode('utf-8-sig').splitlines():
			if '=' in line:
				name, value = line.split('=', 1)
				values[name.strip()] = value.strip()
	return values


def run(workflow_path, root, log_path, assignments, names, echo=True):
	env = dict(os.environ)
	for assignment in assignments:
		name, value = assignment.split('=', 1)
		env[name] = value
	env_file = log_path + '.env'
	open(env_file, 'wb').close()
	env['GITHUB_ENV'] = env_file
	results = []
	with open(log_path, 'wb') as log:
		log.write(('COMMAND python -I runsteps.py run %s %s %s %s -- %s\n' % (
			workflow_path, root, log_path, ' '.join(assignments),
			' '.join('"%s"' % n for n in names))).encode('utf-8'))
		final = 'RUN COMPLETE'
		for number, (name, script) in enumerate(find_steps(workflow_path, names), 1):
			script_path = '%s.step%d.ps1' % (log_path, number)
			open(script_path, 'wb').write(script.encode('utf-8'))
			log.write(('STEP %s\n%s' % (name, script)).encode('utf-8'))
			log.flush()
			completed = subprocess.run(
				['pwsh', '-NoProfile', '-NonInteractive', '-File', script_path],
				cwd=root, env=env, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
			log.write(completed.stdout)
			line = 'STEP %s EXIT=%d' % (name, completed.returncode)
			log.write(('\n' + line + '\n').encode('utf-8'))
			log.flush()
			results.append(line)
			if echo:
				print(line)
			env.update(read_env_file(env_file))
			if completed.returncode != 0:
				final = 'RUN FAILED AT %s' % name
				break
		log.write((final + '\n').encode('utf-8'))
	if echo:
		print(final)
	return results, final


FIXTURE = '''jobs:
  j:
    steps:
      - name: One
        run: |
          "X=1" | Out-File -FilePath $env:GITHUB_ENV -Append -Encoding utf8
          Write-Output "one ran"
      - name: Two
        run: |
          Write-Output "x is $env:X"
          if ($env:X -ne '1') {
            exit 5
          }
      - name: Three
        run: |
          exit 3
'''


def selftest(work):
	workflow = os.path.join(work, 'fx-workflow.yml')
	open(workflow, 'wb').write(FIXTURE.encode('utf-8'))
	cases = [
		('carry', ['One', 'Two'], ['STEP One EXIT=0', 'STEP Two EXIT=0'], 'RUN COMPLETE'),
		('order', ['Two', 'One'], ['STEP One EXIT=0', 'STEP Two EXIT=0'], 'RUN COMPLETE'),
		('no-carry-must-fail', ['Two'], ['STEP Two EXIT=5'], 'RUN FAILED AT Two'),
		('stops', ['One', 'Three', 'Two'], ['STEP One EXIT=0', 'STEP Two EXIT=0', 'STEP Three EXIT=3'], 'RUN FAILED AT Three'),
	]
	passed = 0
	failed = 0
	for label, names, expected, expected_final in cases:
		log = os.path.join(work, 'fx-%s.log' % label)
		results, final = run(workflow, work, log, [], names, echo=False)
		ok = results == expected and final == expected_final
		print('CHECK %s %s' % (label, 'PASS' if ok else 'FAIL'))
		passed, failed = (passed + 1, failed) if ok else (passed, failed + 1)
	text = open(os.path.join(work, 'fx-carry.log'), 'rb').read().decode('utf-8')
	ok = 'x is 1' in text and 'one ran' in text
	print('CHECK carry-output %s' % ('PASS' if ok else 'FAIL'))
	passed, failed = (passed + 1, failed) if ok else (passed, failed + 1)
	print('SELFTEST PASS=%d FAIL=%d' % (passed, failed))


if len(sys.argv) == 3 and sys.argv[1] == 'selftest' and os.path.isdir(sys.argv[2]):
	selftest(sys.argv[2])
elif len(sys.argv) >= 7 and sys.argv[1] == 'run' and '--' in sys.argv[5:]:
	split = sys.argv.index('--')
	run(sys.argv[2], sys.argv[3], sys.argv[4], sys.argv[5:split], sys.argv[split + 1:])
else:
	sys.exit('usage: python -I runsteps.py run <workflow.yml> <root> <log> [NAME=VALUE ...] -- <step name>... | selftest <work-dir>')
# END runsteps.py
