r"""Must-fire controls of session 20261215-2125-app-unittests-description-lines. Frozen at Gate 2.

The runner of sessions 20261214-2312-production-description-lines, 20261215-1717-app-description-lines
and 20261215-1834-app-tests-description-lines, with this session's tasks and rows; the measuring
code (from 'def run' to the end) is unchanged from the last of them except that run() starts each
instrument with 'python -I -B', so no instrument writes a __pycache__ into a session's contracts/
(doc_tokens.py imports summary_shape.py), and the word-boundary
instrument it runs is the first session's doc_tokens.py, unchanged, named by its absolute path in
TOK below.

usage:
  python -I ctl_run.py <task> <finished file> <scratch dir>
      <task> is T1, T2 or T3. <finished file> is the task's control file as it stands, under
      src/DungeonMaster.App.UnitTests of the session worktree (T1: Theme/DmThemeResolutionTests.cs,
      T2: Fixtures/AppFixture.cs, T3: Controls/BookmarkTabShapeNotchTests.cs).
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
	'T1': ('Theme/DmThemeResolutionTests.cs', [
		('c1', b'the undeclared key is produced by detaching', b'the undeclared key is produced\r\n\t///\t\tby detaching'),
		('c2', b'///\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.\r\n///\t\t<c>DmTheme.Resolve&lt;T&gt;</c> is', b'///\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT. <c>DmTheme.Resolve&lt;T&gt;</c> is'),
		('c3', b'///\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.\r\n', b'///\t\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.\r\n'),
		('c4', b'the undeclared key is produced by detaching', b'the undeclared key is producedby detaching'),
		('c5', b'whatever the call site looks like.', b'whatever the call site reads like.'),
		('c6', b'public class DmThemeResolutionTests\r\n', b'public class DmThemeResolutionTests \r\n'),
		('c7', b'///\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.\r\n', b'///\t\tWHAT "FOR REAL" MEANS, AND ITS ONE LIMIT.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\tWHAT "FOR REAL"', b'///\t\t<para>\r\n///\t\tWHAT "FOR REAL"'),
	]),
	'T2': ('Fixtures/AppFixture.cs', [
		('c1', b'merges the seven theme dictionaries', b'merges the seven\r\n///\t\ttheme dictionaries'),
		('c2', b'///\t\tTwo prerequisites, both measured.\r\n///\t\tA constructed', b'///\t\tTwo prerequisites, both measured. A constructed'),
		('c3', b'///\t\tTwo prerequisites, both measured.\r\n', b'///\t\t\tTwo prerequisites, both measured.\r\n'),
		('c4', b'merges the seven theme dictionaries', b'merges the seventheme dictionaries'),
		('c5', b'Two prerequisites, both measured.', b'Two prerequisites, both observed.'),
		('c6', b'public sealed class AppFixture : IDisposable\r\n', b'public sealed class AppFixture : IDisposable \r\n'),
		('c7', b'///\t\tTwo prerequisites, both measured.\r\n', b'///\t\tTwo prerequisites, both measured.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\t<c>Application.Current</c> and', b'///\t\t<para>\r\n///\t\t<c>Application.Current</c> and'),
	]),
	'T3': ('Controls/BookmarkTabShapeNotchTests.cs', [
		('c1', b'the ribbon collapses to two triangles', b'the ribbon collapses\r\n///\t\tto two triangles'),
		('c2', b'///\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3.\r\n///\t\tThe path is built as', b'///\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3. The path is built as'),
		('c3', b'///\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3.\r\n', b'///\t\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3.\r\n'),
		('c4', b'the ribbon collapses to two triangles', b'the ribbon collapsesto two triangles'),
		('c5', b'not the safe limit.', b'not the safe bound.'),
		('c6', b'public class BookmarkTabShapeNotchTests\r\n', b'public class BookmarkTabShapeNotchTests \r\n'),
		('c7', b'///\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3.\r\n', b'///\t\tTHE APEX IS THE 4TH POINT OF THE PATH, index 3.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\tTHE APEX IS', b'///\t\t<para>\r\n///\t\tTHE APEX IS'),
	]),
}

def run(args):
	r = subprocess.run(['python', '-I', '-B'] + args, capture_output=True)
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
