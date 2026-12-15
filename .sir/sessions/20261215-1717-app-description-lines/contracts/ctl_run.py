r"""Must-fire controls of session 20261215-1717-app-description-lines. Frozen at Gate 2.

The runner of session 20261214-2312-production-description-lines, with this session's tasks and
rows; the measuring code is unchanged, and the word-boundary instrument it runs is that session's
doc_tokens.py, unchanged, named by its absolute path in TOK below.

usage:
  python -I ctl_run.py <task> <finished file> <scratch dir>
      <task> is T1, T2 or T3. <finished file> is the task's control file as it stands, under
      src/DungeonMaster.App of the session worktree (T1: Graphics/FloorMapDrawable.cs, T2:
      Theme/DmTheme.cs, T3: Views/DungeonDetailPage/DungeonDetailPage.xaml.cs).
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
	'T1': ('Graphics/FloorMapDrawable.cs', [
		('c1', b'stays usable in the degraded sense', b'stays usable in the\r\n\t///\t\tdegraded sense'),
		('c2', b'\t///\t\tIdempotent, and never throws.\r\n\t///\t\tAfter it runs', b'\t///\t\tIdempotent, and never throws. After it runs'),
		('c3', b'\t///\t\tIdempotent, and never throws.\r\n', b'\t///\t\t\tIdempotent, and never throws.\r\n'),
		('c4', b'stays usable in the degraded sense', b'stays usable in thedegraded sense'),
		('c5', b'Idempotent, and never throws.', b'Idempotent, and never fails.'),
		('c6', b'public sealed class FloorMapDrawable : IDrawable, IDisposable\r\n', b'public sealed class FloorMapDrawable : IDrawable, IDisposable \r\n'),
		('c7', b'\t///\t\tIdempotent, and never throws.\r\n', b'\t///\t\tIdempotent, and never throws.\n'),
		('c8', b'\t/// </param>\r\n\t/// <param name="imageFactory">', b'\t/// <param name="imageFactory">'),
	]),
	'T2': ('Theme/DmTheme.cs', [
		('c1', b'had nowhere to go and read', b'had nowhere to go\r\n\t///\t\tand read'),
		('c2', b'\t///\t\tTHE ONLY REASON THIS EXISTS.\r\n\t///\t\tEvery other', b'\t///\t\tTHE ONLY REASON THIS EXISTS. Every other'),
		('c3', b'\t///\t\tIt is <c>internal</c> deliberately.\r\n', b'\t///\t\t\tIt is <c>internal</c> deliberately.\r\n'),
		('c4', b'had nowhere to go and read', b'had nowhere to goand read'),
		('c5', b'It is <c>internal</c> deliberately.', b'It is <c>internal</c> intentionally.'),
		('c6', b'internal static Color ColorByKey(string key)\r\n', b'internal static Color ColorByKey(string key) \r\n'),
		('c7', b'\t///\t\tIt is <c>internal</c> deliberately.\r\n', b'\t///\t\tIt is <c>internal</c> deliberately.\n'),
		('c8', b'\t/// </param>\r\n\t/// <returns>\r\n\t///\t\tThe equivalent', b'\t/// <returns>\r\n\t///\t\tThe equivalent'),
	]),
	'T3': ('Views/DungeonDetailPage/DungeonDetailPage.xaml.cs', [
		('c1', b'share one <c>Auto</c> row', b'share one\r\n\t///\t\t<c>Auto</c> row'),
		('c2', b'\t///\t\tOpacity rather than <c>IsVisible</c>, on purpose.\r\n\t///\t\tThe toolbar', b'\t///\t\tOpacity rather than <c>IsVisible</c>, on purpose. The toolbar'),
		('c3', b'\t///\t\tESCALATION E6.\r\n', b'\t///\t\t\tESCALATION E6.\r\n'),
		('c4', b'the sidebar dungeon card', b'the sidebardungeon card'),
		('c5', b'ESCALATION E6.', b'ESCALATION E7.'),
		('c6', b'public partial class DungeonDetailPage : ContentPage\r\n', b'public partial class DungeonDetailPage : ContentPage \r\n'),
		('c7', b'\t///\t\tESCALATION E6.\r\n', b'\t///\t\tESCALATION E6.\n'),
		('c8', b'\t/// </param>\r\n\t/// <remarks>\r\n\t///\t\tOpacity', b'\t/// <remarks>\r\n\t///\t\tOpacity'),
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
