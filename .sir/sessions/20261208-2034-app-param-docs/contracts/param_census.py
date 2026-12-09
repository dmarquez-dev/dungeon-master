"""Census of documented members in a C# XML documentation file whose
parameter count exceeds their <param> count.

usage: python -I param_census.py <DungeonMaster.App.xml>
prints one line per short member, then TOTAL=<n> MEMBERS=<m>.
"""
import sys
import xml.etree.ElementTree as ET


def split_params(sig):
	depth = 0
	parts = []
	cur = ''
	for ch in sig:
		if ch in '{[(':
			depth += 1
		elif ch in '}])':
			depth -= 1
		if ch == ',' and depth == 0:
			parts.append(cur)
			cur = ''
		else:
			cur += ch
	if cur:
		parts.append(cur)
	return parts


def main(path):
	root = ET.parse(path).getroot()
	members = root.find('members')
	short = []
	seen = 0
	for m in members.findall('member'):
		name = m.get('name')
		if '(' not in name:
			continue
		if m.find('inheritdoc') is not None:
			continue
		seen += 1
		sig = name[name.index('(') + 1:name.rindex(')')]
		n = len(split_params(sig))
		names = [p.get('name') for p in m.findall('param')]
		if len(names) < n:
			short.append((name, n, len(names)))
	for name, n, k in short:
		print(f'{name}  params={n} tags={k}')
	print(f'TOTAL={len(short)} MEMBERS={seen}')


if __name__ == '__main__':
	main(sys.argv[1])
