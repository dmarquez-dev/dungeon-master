r"""Must-fire controls of session 20261216-0042-dungeonmaster-tests-description-lines. Frozen at Gate 2.

The runner of sessions 20261214-2312-production-description-lines, 20261215-1717-app-description-lines,
20261215-1834-app-tests-description-lines and 20261215-2125-app-unittests-description-lines, with this
session's tasks and rows; the measuring code (from 'def run' to the end) is unchanged from the last of
them. run() starts each instrument with 'python -I -B', so no instrument writes a __pycache__ into a
session's contracts/ (doc_tokens.py imports summary_shape.py), and the word-boundary instrument it
runs is the first session's doc_tokens.py, unchanged, named by its absolute path in TOK below.

usage:
  python -I -B ctl_run.py <task> <finished file> <scratch dir>
      <task> is T1, T2, T3, T4 or T5. <finished file> is the task's control file as it stands, under
      src/DungeonMaster.Tests of the session worktree (T1: App/Theme/DmThemeKeysResolveTests.cs,
      T2: App/Theme/TrueTypeCmapTests.cs, T3: App/Accessibility/FloorExpandToggleTests.cs,
      T4: App/Layout/FloorDragHandleTests.cs,
      T5: Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs).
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
	'T1': ('App/Theme/DmThemeKeysResolveTests.cs', [
		('c1', b'the keys the application WILL ask for at run time', b'the keys the application WILL ask for\r\n\t///\t\tat run time'),
		('c2', b'///\t\tTHE XAML HALF IS NO LONGER A LINT.\r\n///\t\tThe keyed-element scan', b'///\t\tTHE XAML HALF IS NO LONGER A LINT. The keyed-element scan'),
		('c3', b'///\t\tTHE XAML HALF IS NO LONGER A LINT.\r\n', b'///\t\t\tTHE XAML HALF IS NO LONGER A LINT.\r\n'),
		('c4', b'the keys the application WILL ask for at run time', b'the keys the application WILL ask forat run time'),
		('c5', b'whatever the call site looks like.', b'whatever the call site reads like.'),
		('c6', b'public class DmThemeKeysResolveTests\r\n', b'public class DmThemeKeysResolveTests \r\n'),
		('c7', b'///\t\tTHE XAML HALF IS NO LONGER A LINT.\r\n', b'///\t\tTHE XAML HALF IS NO LONGER A LINT.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\tTHE XAML HALF', b'///\t\t<para>\r\n///\t\tTHE XAML HALF'),
	]),
	'T2': ('App/Theme/TrueTypeCmapTests.cs', [
		('c1', b'so a reviewer can read what each test feeds the parser', b'so a reviewer can read\r\n///\t\twhat each test feeds the parser'),
		('c2', b'///\t\tMASTER-101 / TEST-015.\r\n///\t\tThe parser used to be', b'///\t\tMASTER-101 / TEST-015. The parser used to be'),
		('c3', b'///\t\tThey execute here.\r\n', b'///\t\t\tThey execute here.\r\n'),
		('c4', b'so a reviewer can read what each test feeds the parser', b'so a reviewer can readwhat each test feeds the parser'),
		('c5', b'They execute here.', b'They run here.'),
		('c6', b'public class TrueTypeCmapTests\r\n', b'public class TrueTypeCmapTests \r\n'),
		('c7', b'///\t\tThey execute here.\r\n', b'///\t\tThey execute here.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\tEvery fixture is BYTES', b'///\t\t<para>\r\n///\t\tEvery fixture is BYTES'),
	]),
	'T3': ('App/Accessibility/FloorExpandToggleTests.cs', [
		('c1', b'walk reached the chevron zero times', b'walk reached the chevron\r\n///\t\tzero times'),
		('c2', b'///\t\tMASTER-164.\r\n///\t\tThe toggle was a', b'///\t\tMASTER-164. The toggle was a'),
		('c3', b'///\t\tTHE FOOTPRINT ASSERTIONS ARE NOT COSMETIC.\r\n', b'///\t\t\tTHE FOOTPRINT ASSERTIONS ARE NOT COSMETIC.\r\n'),
		('c4', b'walk reached the chevron zero times', b'walk reached the chevronzero times'),
		('c5', b'the chevron zero times.', b'the chevron nil times.'),
		('c6', b'public class FloorExpandToggleTests\r\n', b'public class FloorExpandToggleTests \r\n'),
		('c7', b'///\t\tTHE FOOTPRINT ASSERTIONS ARE NOT COSMETIC.\r\n', b'///\t\tTHE FOOTPRINT ASSERTIONS ARE NOT COSMETIC.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\tTHE FOOTPRINT', b'///\t\t<para>\r\n///\t\tTHE FOOTPRINT'),
	]),
	'T4': ('App/Layout/FloorDragHandleTests.cs', [
		('c1', b'a drop that misses every target is discarded silently', b'a drop that misses every target\r\n///\t\tis discarded silently'),
		('c2', b'///\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD.\r\n///\t\tThe reorder itself', b'///\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD. The reorder itself'),
		('c3', b'///\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD.\r\n', b'///\t\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD.\r\n'),
		('c4', b'a drop that misses every target is discarded silently', b'a drop that misses every targetis discarded silently'),
		('c5', b'not an ergonomics entry.', b'not an ergonomic entry.'),
		('c6', b'public class FloorDragHandleTests\r\n', b'public class FloorDragHandleTests \r\n'),
		('c7', b'///\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD.\r\n', b'///\t\tTHE SEVERITY IS UPWARD, NOT DOWNWARD.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\tTHE SEVERITY IS UPWARD', b'///\t\t<para>\r\n///\t\tTHE SEVERITY IS UPWARD'),
	]),
	'T5': ('Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs', [
		('c1', b'row, each with the <c>typeof()</c> SQLite', b'row, each with the\r\n\t///\t\t<c>typeof()</c> SQLite'),
		('c2', b'///\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two.\r\n///\t\tThe statement', b'///\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two. The statement'),
		('c3', b'///\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two.\r\n', b'///\t\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two.\r\n'),
		('c4', b"the fixture's one open connection", b"the fixture's oneopen connection"),
		('c5', b"the fixture's one open connection", b"the fixture's single open connection"),
		('c6', b'public sealed class CanvasPointNonFinitePersistenceTests : SqliteInMemoryTestBase\r\n', b'public sealed class CanvasPointNonFinitePersistenceTests : SqliteInMemoryTestBase \r\n'),
		('c7', b'///\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two.\r\n', b'///\t\tSo the store stops exactly <b>one</b> of the three cases and stores the other two.\n'),
		('c8', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\t<b>NO LONGER REACHABLE.</b>', b'///\t\t<para>\r\n///\t\t<b>NO LONGER REACHABLE.</b>'),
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
