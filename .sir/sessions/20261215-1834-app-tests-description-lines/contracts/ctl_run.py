r"""Must-fire controls of session 20261215-1834-app-tests-description-lines. Frozen at Gate 2.

The runner of sessions 20261214-2312-production-description-lines and
20261215-1717-app-description-lines, with this session's tasks and rows; the measuring code is
unchanged, and the word-boundary instrument it runs is the first session's doc_tokens.py,
unchanged, named by its absolute path in TOK below.

usage:
  python -I ctl_run.py <task> <finished file> <scratch dir>
      <task> is T1, T2 or T3. <finished file> is the task's control file as it stands, under
      src/DungeonMaster.App.Tests of the session worktree (T1: Graphics/FakeAssetSource.cs, T2:
      Hosting/MauiHostFixture.cs, T3: Views/FloorReorderDropRoundTripTests.cs).
      <scratch dir> is a directory in the caller's own scratch space; never the worktree.

What it does, in this order, reading the worktree file and never writing it:
  TIP  runs summary_shape.py shape, desc_shape.py shape and doc_tokens.py shape on a byte copy of
       the finished file at <scratch dir>/tip/<rel>, concatenates the three outputs, and compares
       them with ctl-<task>-tip-expected.txt beside this script.
  cN   for each row of ROWS below, counts the row's old bytes in the finished file (it must be
       exactly 1), writes the finished bytes with that one occurrence replaced by the row's new
       bytes to <scratch dir>/<cN>/<rel>, runs the same three commands on that copy, and compares
       the concatenated output with ctl-<task>-<cN>-expected.txt.
Each comparison prints '<name> MATCH' or '<name> DIFFER' (followed by the differing lines, '-'
expected and '+' got) or '<name> NOTFOUND count=<n>'. The last line is
  CONTROLS TIP=<MATCH|DIFFER> MATCH=<rows> DIFFER=<rows> NOTFOUND=<rows>
The rows are the control tables of C1-description-form.md section 6: the bytes there and here are
the same, written here as Python bytes literals (\r, \n and \t are the single bytes 0x0D, 0x0A and
0x09). Every new byte string is the stated injection's exact output, not an operation on it.
"""
import os
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__)).replace('\\', '/')
DESC = 'C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py'
SUM = 'C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py'
TOK = 'C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261214-2312-production-description-lines/contracts/doc_tokens.py'

TASKS = {
	'T1': ('Graphics/FakeAssetSource.cs', [
		('c1', b'every disposal fact would pass vacuously', b'every disposal fact\r\n///\t\twould pass vacuously'),
		('c2', b"///\t\tThis is the test side of the drawable's two load seams.\r\n///\t\tThe real ones", b"///\t\tThis is the test side of the drawable's two load seams. The real ones"),
		('c3', b'///\t\tEvery image it hands out is a <see cref="RecordingImage"/>.\r\n', b'///\t\t\tEvery image it hands out is a <see cref="RecordingImage"/>.\r\n'),
		('c4', b'every disposal fact would pass vacuously', b'every disposal fact wouldpass vacuously'),
		('c5', b"two load seams.", b"two load hooks."),
		('c6', b'internal sealed class FakeAssetSource\r\n', b'internal sealed class FakeAssetSource \r\n'),
		('c7', b'///\t\tEvery image it hands out is a <see cref="RecordingImage"/>.\r\n', b'///\t\tEvery image it hands out is a <see cref="RecordingImage"/>.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\tThe catalogue is process-wide', b'///\t\t<para>\r\n///\t\tThe catalogue is process-wide'),
	]),
	'T2': ('Hosting/MauiHostFixture.cs', [
		('c1', b"so no test run touches the user's real database", b"so no test run\r\n///\t\ttouches the user's real database"),
		('c2', b'///\t\tA dedicated background STA thread.\r\n///\t\tThe xunit test thread', b'///\t\tA dedicated background STA thread. The xunit test thread'),
		('c3', b'///\t\tA dedicated background STA thread.\r\n', b'///\t\t\tA dedicated background STA thread.\r\n'),
		('c4', b"so no test run touches the user's real database", b"so no test runtouches the user's real database"),
		('c5', b'A dedicated background STA thread.', b'A dedicated background MTA thread.'),
		('c6', b'public sealed class MauiHostFixture : IDisposable\r\n', b'public sealed class MauiHostFixture : IDisposable \r\n'),
		('c7', b'///\t\tA dedicated background STA thread.\r\n', b'///\t\tA dedicated background STA thread.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<list type="number">', b'///\t\t<list type="number">'),
	]),
	'T3': ('Views/FloorReorderDropRoundTripTests.cs', [
		('c1', b'writing the data package to', b'writing the data\r\n///\t\tpackage to'),
		('c2', b'///\t\tThe two handlers are private and are reached by reflection on purpose.\r\n///\t\tThey are', b'///\t\tThe two handlers are private and are reached by reflection on purpose. They are'),
		('c3', b'///\t\tThe two handlers are private and are reached by reflection on purpose.\r\n', b'///\t\t\tThe two handlers are private and are reached by reflection on purpose.\r\n'),
		('c4', b'writing the data package to', b'writing the datapackage to'),
		('c5', b'reached by reflection on purpose.', b'reached by reflection on design.'),
		('c6', b'public sealed class FloorReorderDropRoundTripTests(MauiHostFixture host)\r\n', b'public sealed class FloorReorderDropRoundTripTests(MauiHostFixture host) \r\n'),
		('c7', b'///\t\tThe two handlers are private and are reached by reflection on purpose.\r\n', b'///\t\tThe two handlers are private and are reached by reflection on purpose.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\tA host is required', b'///\t\t<para>\r\n///\t\tA host is required'),
	]),
}

def run(args):
	r = subprocess.run(['python', '-I'] + args, capture_output=True)
	if r.returncode != 0:
		raise SystemExit(r.stderr.decode('utf-8', 'replace'))
	return r.stdout.decode('utf-8').replace('\r\n', '\n')


def measure(root, rel):
	return run([SUM, 'shape', root, rel]) + run([DESC, 'shape', root, rel]) + run([TOK, 'shape', root, rel])


def compare(name, got, expected_path):
	with open(expected_path, 'rb') as handle:
		want = handle.read().decode('utf-8').replace('\r\n', '\n')
	if got == want:
		print(f'{name} MATCH')
		return True
	print(f'{name} DIFFER')
	for line in want.splitlines():
		if line not in got.splitlines():
			print('- ' + line)
	for line in got.splitlines():
		if line not in want.splitlines():
			print('+ ' + line)
	return False


def place(root, rel, data):
	path = root + '/' + rel
	os.makedirs(os.path.dirname(path), exist_ok=True)
	with open(path, 'wb') as handle:
		handle.write(data)


def main(argv):
	sys.stdout.reconfigure(newline='\n')
	if len(argv) != 4 or argv[1] not in TASKS:
		print(__doc__)
		sys.exit(2)
	task, finished, scratch = argv[1], argv[2], argv[3].rstrip('/\\')
	rel, rows = TASKS[task]
	with open(finished, 'rb') as handle:
		data = handle.read()
	place(scratch + '/tip', rel, data)
	tip_ok = compare('TIP', measure(scratch + '/tip', rel), f'{HERE}/ctl-{task}-tip-expected.txt')
	match = differ = notfound = 0
	for name, old, new in rows:
		count = data.count(old)
		if count != 1:
			print(f'{name} NOTFOUND count={count}')
			notfound += 1
			continue
		place(scratch + '/' + name, rel, data.replace(old, new))
		if compare(name, measure(scratch + '/' + name, rel), f'{HERE}/ctl-{task}-{name}-expected.txt'):
			match += 1
		else:
			differ += 1
	print(f'CONTROLS TIP={"MATCH" if tip_ok else "DIFFER"} MATCH={match} DIFFER={differ} NOTFOUND={notfound}')


if __name__ == '__main__':
	main(sys.argv)
