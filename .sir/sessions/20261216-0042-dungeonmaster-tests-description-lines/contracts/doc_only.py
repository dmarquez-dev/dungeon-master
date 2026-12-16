r"""Every-changed-line-is-a-/// check over a saved unified diff, for session
20261216-0042-dungeonmaster-tests-description-lines. Frozen at Gate 2. Run by the orchestrator, never a task.

usage:
  python -I doc_only.py check <diff file>
      <diff file> is the saved output of
        git diff --minimal -U0 5085b8b HEAD -- src
      run in the session worktree (every option before the --, lesson .sir/lessons.md line 59).
      Prints one 'NONDOC <file> <line>' line per changed line that is not a /// line, then
        FILES=<files with a change> ADDED=<+ lines> DELETED=<- lines> DOC=<changed /// lines> NONDOC=<other changed lines>
  python -I doc_only.py selftest
      runs the fixtures below and prints one line per fixture, then SELFTEST PASS=<n> FAIL=<m>.

A changed line is a diff line starting with '+' or '-' that is not a '+++ ' or '--- ' header line.
Its text is the line after that first character, with one trailing CR dropped. It is a /// line
when its first characters other than spaces and tabs are /// (summary_shape.py's definition).
A file is counted from each 'diff --git ' header line.
"""
import sys


def check(text, out=print):
	files = added = deleted = doc = nondoc = 0
	current = '?'
	for raw in text.split('\n'):
		line = raw[:-1] if raw.endswith('\r') else raw
		if line.startswith('diff --git '):
			files += 1
			current = line.split(' b/', 1)[-1]
			continue
		if line.startswith('+++ ') or line.startswith('--- '):
			continue
		if not line or line[0] not in '+-':
			continue
		if line[0] == '+':
			added += 1
		else:
			deleted += 1
		if line[1:].lstrip(' \t').startswith('///'):
			doc += 1
		else:
			nondoc += 1
			out(f'NONDOC {current} {line}')
	summary = f'FILES={files} ADDED={added} DELETED={deleted} DOC={doc} NONDOC={nondoc}'
	out(summary)
	return summary


HEAD = 'diff --git a/src/A.cs b/src/A.cs\nindex 1..2 100644\n--- a/src/A.cs\n+++ b/src/A.cs\n@@ -3,2 +3 @@\n'
FIXTURES = [
	('doc-only join', HEAD + '-\t///\t\tOne\n-\t///\t\ttwo.\n+\t///\t\tOne two.\n', 'FILES=1 ADDED=1 DELETED=2 DOC=3 NONDOC=0'),
	('a code line counts NONDOC', HEAD + '-\tint x;\n+\tint x; \n', 'FILES=1 ADDED=1 DELETED=1 DOC=0 NONDOC=2'),
	('a //// line is a /// line', HEAD + '+//// x\n', 'FILES=1 ADDED=1 DELETED=0 DOC=1 NONDOC=0'),
	('a // comment counts NONDOC', HEAD + '+\t// x\n', 'FILES=1 ADDED=1 DELETED=0 DOC=0 NONDOC=1'),
	('headers are not changed lines', HEAD, 'FILES=1 ADDED=0 DELETED=0 DOC=0 NONDOC=0'),
	('a CRLF diff reads the same', (HEAD + '-\t///\t\tOne\n+\tint y;\n').replace('\n', '\r\n'), 'FILES=1 ADDED=1 DELETED=1 DOC=1 NONDOC=1'),
]


def selftest():
	passed = failed = 0
	for name, text, want in FIXTURES:
		got = check(text, out=lambda s: None)
		ok = got == want
		passed += ok
		failed += not ok
		print(f'{"PASS" if ok else "FAIL"} {name}: {got} want {want}')
	print(f'SELFTEST PASS={passed} FAIL={failed}')


def main(argv):
	sys.stdout.reconfigure(encoding='utf-8', newline='\n')
	if len(argv) == 2 and argv[1] == 'selftest':
		selftest()
	elif len(argv) == 3 and argv[1] == 'check':
		with open(argv[2], 'rb') as handle:
			check(handle.read().decode('utf-8', 'replace'))
	else:
		print(__doc__)
		sys.exit(2)


if __name__ == '__main__':
	main(sys.argv)
