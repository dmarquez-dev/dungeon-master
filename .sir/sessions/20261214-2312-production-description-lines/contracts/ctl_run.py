r"""Must-fire controls of session 20261214-2312-production-description-lines. Frozen at Gate 2.

usage:
  python -I ctl_run.py <task> <finished file> <scratch dir>
      <task> is T1 or T2. <finished file> is the task's control file as it stands (T1:
      src/DungeonMaster.App.Core/Editor/FloorReorderNearest.cs, T2:
      src/DungeonMaster.Domain/ValueObjects/PathSegment.cs, both under the session worktree).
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
The rows are the control table of C1-description-form.md section 6: the bytes there and here are
the same, written here as Python bytes literals (\r, \n and \t are the single bytes 0x0D, 0x0A and
0x09). Every new byte string is the stated injection's exact output, not an operation on it.
"""
import os
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__)).replace('\\', '/')
DESC = 'C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261210-2300-app-tests-summary-shape/contracts/desc_shape.py'
SUM = 'C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py'
TOK = HERE + '/doc_tokens.py'

TASKS = {
	'T1': ('Editor/FloorReorderNearest.cs', [
		('c1', b'such a band is ignored entirely', b'such a band is ignored\r\n///\t\tentirely'),
		('c2', b"///\t\tThe drop target's height.\r\n///\t\tZero", b"///\t\tThe drop target's height. Zero"),
		('c3', b'///\t\tWho acts on this drop.\r\n', b'///\t\t\tWho acts on this drop.\r\n'),
		('c4', b'such a band is ignored entirely', b'such a band is ignoredentirely'),
		('c5', b'Who acts on this drop.', b'Who acts on that drop.'),
		('c6', b'public enum FloorListBandKind\r\n', b'public enum FloorListBandKind \r\n'),
		('c7', b'///\t\tWho acts on this drop.\r\n', b'///\t\tWho acts on this drop.\n'),
		('c8', b'/// </param>\r\n/// <param name="BandIndex">', b'/// <param name="BandIndex">'),
	]),
	'T2': ('ValueObjects/PathSegment.cs', [
		('c1', b'and either control point is <see langword="null"/>, or', b'and either control point is\r\n///\t\t<see langword="null"/>, or'),
		('c2', b'///\t\tThe first control point.\r\n///\t\tRequired', b'///\t\tThe first control point. Required'),
		('c3', b'///\t\tThe first control point.\r\n', b'///\t\t\tThe first control point.\r\n'),
		('c4', b'The first control point.', b'The firstcontrol point.'),
		('c5', b'The first control point.', b'The initial control point.'),
		('c6', b'public record PathSegment(\r\n', b'public record PathSegment( \r\n'),
		('c7', b'///\t\tThe first control point.\r\n', b'///\t\tThe first control point.\n'),
		('c8', b'/// </param>\r\n/// <param name="Ctrl2">', b'/// <param name="Ctrl2">'),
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
