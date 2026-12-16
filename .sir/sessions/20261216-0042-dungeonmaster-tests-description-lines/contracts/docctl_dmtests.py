r"""Must-fire control for the src/DungeonMaster.Tests documentation build of session
20261216-0042-dungeonmaster-tests-description-lines. Frozen at Gate 2.

The docctl_unittests.py of session 20261215-2125-app-unittests-description-lines, with this
session's project set and injections; the copying code (main) is unchanged.

usage: python -I -B docctl_dmtests.py <worktree root> <copy dir>
  <copy dir> must not exist yet and must lie in the caller's own scratch directory, never the worktree.

Copies Directory.Build.props, Directory.Packages.props, global.json, nuget.config, .editorconfig and
.gitattributes from <worktree root>, and src/DungeonMaster.Tests with the four projects it compiles
against (src/DungeonMaster.Domain, src/DungeonMaster.Application, src/DungeonMaster.Infrastructure and
src/DungeonMaster.App.Core; src/DungeonMaster.Tests/DungeonMaster.Tests.csproj references those four,
and they reference nothing else), skipping every directory named bin, obj or TestResults, into
<copy dir>. It then makes the five byte replacements of INJECTIONS in the copy only, each old string
required to occur exactly once in its file, and prints one line per injection, 'INJECTED <file>' or
'NOTFOUND <file> count=<n>', then 'COPY <copy dir>'. It exits 1 if any injection is NOTFOUND. It never
writes under <worktree root>.

Every injection is in a src/DungeonMaster.Tests file, one in a file of each editing task, so the
documentation build of the copy's src/DungeonMaster.Tests project shows the check firing in the
project whose documentation build the verification task reads (.sir/lessons.md line 84):
  d1  App/Theme/DmThemeKeysResolveTests.cs                     (T1)  a lost </para> line (CS1570)
  d2  App/Theme/TrueTypeCmap.cs                                (T2)  a cref to a type that does not exist (CS1574)
  d3  App/Accessibility/SemanticDescriptionTests.cs            (T3)  a lost </para> line (CS1570)
  d4  App/Layout/FloorDragHandleDropTargetTests.cs             (T4)  a lost </para> line (CS1570)
  d5  Application/Common/Handlers/CommandHandlerTestBase.cs    (T5)  a cref to a type that does not exist (CS1574)
The old strings are tag lines (d1 with the first words of the text line after them, d3 and d4 with
the /// </remarks> line after them) and crefs; no task rewrites a tag line or splits a line inside
those bytes, so they hold the same bytes at 5085b8b and at the session tip. \r and \n are the single
bytes 0x0D and 0x0A; \t is 0x09. Each new byte string is the injection's exact output.
"""
import os
import shutil
import sys

ROOT_FILES = ('Directory.Build.props', 'Directory.Packages.props', 'global.json', 'nuget.config', '.editorconfig', '.gitattributes')
PROJECTS = ('DungeonMaster.Tests', 'DungeonMaster.Domain', 'DungeonMaster.Application', 'DungeonMaster.Infrastructure', 'DungeonMaster.App.Core')
INJECTIONS = [
	('src/DungeonMaster.Tests/App/Theme/DmThemeKeysResolveTests.cs', b'///\t\t</para>\r\n\t///\t\t<para>\r\n\t///\t\tTHE COMPENSATING CONTROL', b'///\t\t<para>\r\n\t///\t\tTHE COMPENSATING CONTROL'),
	('src/DungeonMaster.Tests/App/Theme/TrueTypeCmap.cs', b'<see cref="IconFontCoverageTests"/>', b'<see cref="NoSuchCoverageTests"/>'),
	('src/DungeonMaster.Tests/App/Accessibility/SemanticDescriptionTests.cs', b'///\t\t</para>\r\n/// </remarks>', b'/// </remarks>'),
	('src/DungeonMaster.Tests/App/Layout/FloorDragHandleDropTargetTests.cs', b'///\t\t</para>\r\n/// </remarks>', b'/// </remarks>'),
	('src/DungeonMaster.Tests/Application/Common/Handlers/CommandHandlerTestBase.cs', b'<see cref="DungeonNotFoundHandlerTestBase{THandler}"/>', b'<see cref="NoSuchHandlerTestBase{THandler}"/>'),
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
