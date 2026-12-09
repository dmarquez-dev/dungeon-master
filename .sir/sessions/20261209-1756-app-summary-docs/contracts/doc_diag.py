r"""Tally of the C# diagnostics in a dotnet build log, for session
20261209-1756-app-summary-docs. Frozen at Gate 2 with the rest of contracts/.

usage: python -I doc_diag.py <build log>

A diagnostic line is a log line holding '<path>.cs(<line>,<col>): warning|error CS<n>'.
MSBuild prints a diagnostic once per project and target framework that reports
it, so a figure here counts log lines, not distinct sites.

prints one line per (code, project, place) with its count, where project is
the file name of the .csproj in the line's [...] suffix and place is 'obj'
when the path holds a \obj\ segment and 'src' otherwise, sorted; then
  FILES <code> <path>        one line per distinct src-place path and code
  TOTAL LINES=<n> NON1591=<lines whose code is not CS1591>
        APPSRC1591=<CS1591 lines whose path is under \src\DungeonMaster.App\ or
                    \src\DungeonMaster.App.Core\ and holds no \obj\ segment>
        APPCS1570=<CS1570, CS1572, CS1573 or CS1574 lines whose path is under
                   either of those two directories>
"""
import collections
import re
import sys

LINE = re.compile(r'^\s*(\S.*?\.cs)\(\d+,\d+\): (warning|error) (CS\d+)')
BS = chr(92)
OBJ = BS + 'obj' + BS
APP_DIRS = (BS + 'src' + BS + 'DungeonMaster.App' + BS, BS + 'src' + BS + 'DungeonMaster.App.Core' + BS)
XMLCODES = ('CS1570', 'CS1572', 'CS1573', 'CS1574')


def main(path):
	sys.stdout.reconfigure(newline='\n')
	counts = collections.Counter()
	files = set()
	total = non1591 = appsrc1591 = appxml = 0
	with open(path, encoding='utf-8', errors='replace') as handle:
		for line in handle:
			m = LINE.search(line)
			if not m:
				continue
			file_path, _, code = m.groups()
			proj = re.search(r'\[([^\]]*?\.csproj)', line)
			project = proj.group(1).split(BS)[-1] if proj else '?'
			place = 'obj' if OBJ in file_path else 'src'
			counts[(code, project, place)] += 1
			total += 1
			in_app = any(d in file_path for d in APP_DIRS)
			if code != 'CS1591':
				non1591 += 1
			if code == 'CS1591' and in_app and place == 'src':
				appsrc1591 += 1
			if code in XMLCODES and in_app:
				appxml += 1
			if place == 'src':
				files.add((code, file_path))
	for (code, project, place), n in sorted(counts.items()):
		print(f'{code} {project} {place} {n}')
	for code, file_path in sorted(files):
		print(f'FILES {code} {file_path}')
	print(f'TOTAL LINES={total} NON1591={non1591} APPSRC1591={appsrc1591} APPCS1570={appxml}')


if __name__ == '__main__':
	main(sys.argv[1])
