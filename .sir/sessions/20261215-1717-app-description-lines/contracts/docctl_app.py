r"""Must-fire control for the src/DungeonMaster.App documentation build of session
20261215-1717-app-description-lines. Frozen at Gate 2.

usage: python -I docctl_app.py <worktree root> <copy dir>
  <copy dir> must not exist yet and must lie in the caller's own scratch directory, never the worktree.

Copies Directory.Build.props, Directory.Packages.props, global.json, nuget.config, .editorconfig and
.gitattributes from <worktree root>, and src/DungeonMaster.App with the four projects it compiles
(src/DungeonMaster.App.Core, src/DungeonMaster.Application, src/DungeonMaster.Domain and
src/DungeonMaster.Infrastructure), skipping every directory named bin, obj or TestResults, into
<copy dir>. It then makes the three byte replacements of INJECTIONS in the copy only, each old
string required to occur exactly once in its file, and prints one line per injection,
'INJECTED <file>' or 'NOTFOUND <file> count=<n>', then 'COPY <copy dir>'. It exits 1 if any
injection is NOTFOUND. It never writes under <worktree root>.

Every injection is in a src/DungeonMaster.App file, one in a file of each editing task, so the
documentation build of the copy's src/DungeonMaster.App project shows the check firing in the
project whose documentation build the verification task reads:
  d1  Graphics/FloorMapDrawable.cs            (T1)  a lost </param> line, malformed doc XML (CS1570)
  d2  Theme/DmTheme.cs                         (T2)  a cref to a member that does not exist (CS1574)
  d3  ViewModels/FloorListViewModel.cs         (T3)  a lost </param> line (CS1570)
The old strings are a tag line pair, a cref with the word after it, and a tag line pair; no task
rewrites a tag line or splits a line inside those bytes, so they hold the same bytes at 97dbf47 and
at the session tip. \r and \n are the single bytes 0x0D and 0x0A; \t is 0x09.

The copy is built with -f net10.0, the App's plain TFM, which runs no WinUI XAML compiler, so the
long scratch path does not meet the MAX_PATH trap that the platform TFM meets.
"""
import os
import shutil
import sys

ROOT_FILES = ('Directory.Build.props', 'Directory.Packages.props', 'global.json', 'nuget.config', '.editorconfig', '.gitattributes')
PROJECTS = ('DungeonMaster.App', 'DungeonMaster.App.Core', 'DungeonMaster.Application', 'DungeonMaster.Domain', 'DungeonMaster.Infrastructure')
INJECTIONS = [
	('src/DungeonMaster.App/Graphics/FloorMapDrawable.cs', b'\t/// </param>\r\n\t/// <param name="streamSource">', b'\t/// <param name="streamSource">'),
	('src/DungeonMaster.App/Theme/DmTheme.cs', b'<see cref="Resolve{T}"/> raises', b'<see cref="ResolveMissing{T}"/> raises'),
	('src/DungeonMaster.App/ViewModels/FloorListViewModel.cs', b'\t/// </param>\r\n\t/// <param name="floor">', b'\t/// <param name="floor">'),
]


def main(argv):
	sys.stdout.reconfigure(newline='\n')
	if len(argv) != 3:
		print(__doc__)
		sys.exit(2)
	src = argv[1].rstrip('/\\')
	dst = argv[2].rstrip('/\\')
	if os.path.exists(dst):
		print(f'EXISTS {dst}')
		sys.exit(2)
	os.makedirs(dst)
	for name in ROOT_FILES:
		shutil.copyfile(src + '/' + name, dst + '/' + name)
	ignore = shutil.ignore_patterns('bin', 'obj', 'TestResults')
	for project in PROJECTS:
		shutil.copytree(src + '/src/' + project, dst + '/src/' + project, ignore=ignore)
	bad = 0
	for rel, old, new in INJECTIONS:
		path = dst + '/' + rel
		with open(path, 'rb') as handle:
			data = handle.read()
		count = data.count(old)
		if count != 1:
			print(f'NOTFOUND {rel} count={count}')
			bad += 1
			continue
		with open(path, 'wb') as handle:
			handle.write(data.replace(old, new))
		print(f'INJECTED {rel}')
	print(f'COPY {dst}')
	sys.exit(1 if bad else 0)


if __name__ == '__main__':
	main(sys.argv)
