r"""Must-fire control for the src/DungeonMaster.App.UnitTests documentation build of session
20261215-2125-app-unittests-description-lines. Frozen at Gate 2.

The docctl_tests.py of session 20261215-1834-app-tests-description-lines, with this session's
project set and injections; the copying code (main) is unchanged.

usage: python -I docctl_unittests.py <worktree root> <copy dir>
  <copy dir> must not exist yet and must lie in the caller's own scratch directory, never the worktree.

Copies Directory.Build.props, Directory.Packages.props, global.json, nuget.config, .editorconfig and
.gitattributes from <worktree root>, and src/DungeonMaster.App.UnitTests with the five projects it
compiles against (src/DungeonMaster.App, src/DungeonMaster.App.Core, src/DungeonMaster.Application,
src/DungeonMaster.Domain and src/DungeonMaster.Infrastructure), skipping every directory named bin,
obj or TestResults, into <copy dir>. It then makes the three byte replacements of INJECTIONS in the
copy only, each old string required to occur exactly once in its file, and prints one line per
injection, 'INJECTED <file>' or 'NOTFOUND <file> count=<n>', then 'COPY <copy dir>'. It exits 1 if
any injection is NOTFOUND. It never writes under <worktree root>.

Every injection is in a src/DungeonMaster.App.UnitTests file, one in a file of each editing task, so
the documentation build of the copy's src/DungeonMaster.App.UnitTests project shows the check firing
in the project whose documentation build the verification task reads (.sir/lessons.md line 84):
  d1  Theme/BindablePropertyDefaultTests.cs           (T1)  a lost </para> line, malformed doc XML (CS1570)
  d2  Fixtures/FakeDispatcher.cs                      (T2)  a cref to a type that does not exist (CS1574)
  d3  Assets/ObjectAssets/ObjectKindInfoTests.cs      (T3)  a lost </para> line (CS1570)
The old strings are a tag line pair with the first sentence of the text line after it, and a cref
with the words around it; no task rewrites a tag line or splits a line inside those bytes, so they
hold the same bytes at 74fa99c and at the session tip. \r and \n are the single bytes 0x0D and 0x0A;
\t is 0x09. Each new byte string is the injection's exact output.
"""
import os
import shutil
import sys

ROOT_FILES = ('Directory.Build.props', 'Directory.Packages.props', 'global.json', 'nuget.config', '.editorconfig', '.gitattributes')
PROJECTS = ('DungeonMaster.App.UnitTests', 'DungeonMaster.App', 'DungeonMaster.App.Core', 'DungeonMaster.Application', 'DungeonMaster.Domain', 'DungeonMaster.Infrastructure')
INJECTIONS = [
	('src/DungeonMaster.App.UnitTests/Theme/BindablePropertyDefaultTests.cs', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\tBOTH HALVES ARE NOW REAL RUNTIME VALUES.', b'///\t\t<para>\r\n///\t\tBOTH HALVES ARE NOW REAL RUNTIME VALUES.'),
	('src/DungeonMaster.App.UnitTests/Fixtures/FakeDispatcher.cs', b'by <see cref="AppFixture"/>, which', b'by <see cref="NoSuchFixture"/>, which'),
	('src/DungeonMaster.App.UnitTests/Assets/ObjectAssets/ObjectKindInfoTests.cs', b'///\t\t</para>\r\n///\t\t<para>\r\n///\t\tONE TABLE FEEDS ALL FOUR THEORIES.', b'///\t\t<para>\r\n///\t\tONE TABLE FEEDS ALL FOUR THEORIES.'),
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
