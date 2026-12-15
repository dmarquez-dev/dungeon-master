r"""Must-fire control for the documentation builds of session 20261214-2312-production-description-lines.
Frozen at Gate 2.

usage: python -I docctl.py <worktree root> <copy dir>
  <copy dir> must not exist yet and must lie in the caller's own scratch directory, never the worktree.

Copies Directory.Build.props, Directory.Packages.props, global.json, nuget.config, .editorconfig and
.gitattributes from <worktree root>, and src/DungeonMaster.Domain, src/DungeonMaster.Application and
src/DungeonMaster.App.Core (skipping every directory named bin, obj or TestResults), into <copy dir>.
It then makes the three byte replacements of INJECTIONS in the copy only, each old string required to
occur exactly once in its file, and prints one line per injection, 'INJECTED <file>' or
'NOTFOUND <file> count=<n>', then 'COPY <copy dir>'. It exits 1 if any injection is NOTFOUND.
It never writes under <worktree root>.

Building <copy dir>/src/DungeonMaster.App.Core/DungeonMaster.App.Core.csproj compiles all three
projects, so one documentation build shows the check firing in each of them:
  d1  App.Core  a lost </param> line (malformed doc XML, CS1570)
  d2  Domain    a lost </param> line (CS1570)
  d3  Application a cref to a type that does not exist (CS1574)
The injected old strings are tag lines and one cref that no task rewrites, so they hold the same bytes
at 422d022 and at the session tip. \r and \n are the single bytes 0x0D and 0x0A.
"""
import os
import shutil
import sys

ROOT_FILES = ('Directory.Build.props', 'Directory.Packages.props', 'global.json', 'nuget.config', '.editorconfig', '.gitattributes')
PROJECTS = ('DungeonMaster.Domain', 'DungeonMaster.Application', 'DungeonMaster.App.Core')
INJECTIONS = [
	('src/DungeonMaster.App.Core/Editor/FloorReorderNearest.cs', b'/// </param>\r\n/// <param name="BandIndex">', b'/// <param name="BandIndex">'),
	('src/DungeonMaster.Domain/ValueObjects/PathSegment.cs', b'/// </param>\r\n/// <param name="Ctrl2">', b'/// <param name="Ctrl2">'),
	('src/DungeonMaster.Application/Common/Interfaces/IDungeonReadRepository.cs', b'<see cref="FloorDto"/>', b'<see cref="FloorDtoMissing"/>'),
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
