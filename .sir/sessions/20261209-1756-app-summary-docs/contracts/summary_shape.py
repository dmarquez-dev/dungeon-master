r"""Shape of the XML documentation comments of C# source files, for session
20261209-1756-app-summary-docs. Frozen at Gate 2 with the rest of contracts/.

usage:
  python -I summary_shape.py census <root>
      every *.cs file under <root>, skipping any directory named bin or obj,
      one line per file, then a TOTAL line.
  python -I summary_shape.py shape <root> <relative path>...
      the named files only, one line per file, then a TOTAL line.
  python -I summary_shape.py selftest
      runs the fixture controls of section 4 of
      C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/C1-summary-form.md
      and prints one line per fixture, then SELFTEST PASS=<n> FAIL=<m>.

Each file line is:
  <relative path> LF= CR= LONECR= BOM= SUMMARIES= SUMBLOCKS= NOTFORM= MIDSENT= XMLBAD= CODE= CODEX= DOCW= DOCX=
The TOTAL line is:
  TOTAL FILES=<files> SUMMARIES=<sum> SUMBLOCKS=<sum> NOTFORM=<sum> FILESNOTFORM=<files with NOTFORM>0> MIDSENT=<sum> XMLBAD=<sum>

A /// line is a line whose first characters other than spaces and tabs are ///.
LF, CR      byte counts of 0x0A and 0x0D in the file.
LONECR      CR bytes not followed by LF.
BOM         1 when the file starts with EF BB BF, else 0.
SUMMARIES   occurrences of '<summary>' in the text after /// on /// lines.
SUMBLOCKS   matches, over the CRLF bytes decoded as UTF-8, of the multiline regex
            ^(\t*)/// <summary>\r\n(?:\1///\t\t\S[^\r\n]*\.\r\n)+\1/// </summary>\r\n
            which is the dotnet-format section 9 form of a <summary> element.
NOTFORM     SUMMARIES - SUMBLOCKS: the census of the backlog row this session closes.
MIDSENT     text lines of SUMBLOCKS elements that hold a sentence boundary inside
            the line: a '.' followed by whitespace and then an uppercase letter, a
            digit, '<', '(' or '"'.  The regex of SUMBLOCKS cannot see a line holding
            two sentences; this field can.
XMLBAD      runs of consecutive /// lines whose text after ///, wrapped in one root
            element, does not parse as XML (what the compiler reports as CS1570).
CODE        first 16 hex digits of the SHA-256 of every non-/// line with all
            whitespace removed, concatenated: unchanged by a re-indent or re-wrap.
CODEX       the same over every non-/// line exactly as it stands, CR included,
            each followed by LF: changed by any byte of any non-/// line.
DOCW        the same over the text after /// on every /// line, with all
            whitespace removed and the six tags <summary> </summary> <remarks>
            </remarks> <para> </para> removed: unchanged by re-breaking lines or by
            moving a <para> out of a <summary> into a new <remarks>; changed by any
            word, punctuation mark or other inline tag added, removed or altered.
DOCX        the same over every /// line exactly as it stands, CR excluded, each
            followed by LF: changed by any byte of any /// line.
"""
import hashlib
import os
import re
import sys
import xml.etree.ElementTree as ET

SUMBLOCK = re.compile(
	r'^(\t*)/// <summary>\r\n'
	r'(?:\1///\t\t\S[^\r\n]*\.\r\n)+'
	r'\1/// </summary>\r\n',
	re.M)
MIDBOUNDARY = re.compile(r'\.\s+[A-Z0-9<("]')
STRUCTURAL = ('<summary>', '</summary>', '<remarks>', '</remarks>', '<para>', '</para>')


def digest(parts):
	return hashlib.sha256(''.join(parts).encode('utf-8')).hexdigest()[:16]


def doc_line(line):
	stripped = line.lstrip(' \t')
	return stripped.startswith('///'), stripped


def shape_bytes(raw):
	text = raw.decode('utf-8-sig')
	lines = text.split('\n')
	code_ws = []
	code_exact = []
	doc_w = []
	doc_exact = []
	summaries = 0
	xmlbad = 0
	run = []
	for line in lines + ['']:
		is_doc, stripped = doc_line(line)
		if is_doc:
			body = stripped[3:].rstrip('\r')
			run.append(body)
			summaries += body.count('<summary>')
			words = ''.join(body.split())
			for tag in STRUCTURAL:
				words = words.replace(tag, '')
			doc_w.append(words)
			doc_exact.append(line.rstrip('\r') + '\n')
			continue
		if run:
			try:
				ET.fromstring('<doc>' + '\n'.join(run) + '</doc>')
			except ET.ParseError:
				xmlbad += 1
			run = []
		code_ws.append(''.join(line.split()))
		code_exact.append(line + '\n')
	code_ws.pop()
	code_exact.pop()
	blocks = SUMBLOCK.findall(text)
	midsent = 0
	for m in SUMBLOCK.finditer(text):
		for inner in m.group(0).split('\r\n')[1:-2]:
			if MIDBOUNDARY.search(inner):
				midsent += 1
	return {
		'LF': raw.count(b'\n'),
		'CR': raw.count(b'\r'),
		'LONECR': raw.count(b'\r') - raw.count(b'\r\n'),
		'BOM': 1 if raw.startswith(b'\xef\xbb\xbf') else 0,
		'SUMMARIES': summaries,
		'SUMBLOCKS': len(blocks),
		'NOTFORM': summaries - len(blocks),
		'MIDSENT': midsent,
		'XMLBAD': xmlbad,
		'CODE': digest(code_ws),
		'CODEX': digest(code_exact),
		'DOCW': digest(doc_w),
		'DOCX': digest(doc_exact),
	}


def walk(root):
	found = []
	for dirpath, dirnames, filenames in os.walk(root):
		dirnames[:] = [d for d in dirnames if d not in ('bin', 'obj')]
		for name in filenames:
			if name.endswith('.cs'):
				found.append(os.path.relpath(os.path.join(dirpath, name), root).replace('\\', '/'))
	return sorted(found)


def report(root, rels):
	totals = dict(FILES=0, SUMMARIES=0, SUMBLOCKS=0, NOTFORM=0, FILESNOTFORM=0, MIDSENT=0, XMLBAD=0)
	for rel in rels:
		with open(root + '/' + rel, 'rb') as handle:
			s = shape_bytes(handle.read())
		print(rel + ' ' + ' '.join(f'{k}={v}' for k, v in s.items()))
		totals['FILES'] += 1
		for k in ('SUMMARIES', 'SUMBLOCKS', 'NOTFORM', 'MIDSENT', 'XMLBAD'):
			totals[k] += s[k]
		totals['FILESNOTFORM'] += 1 if s['NOTFORM'] else 0
	print('TOTAL ' + ' '.join(f'{k}={v}' for k, v in totals.items()))


T = '\t'
BLOCK = '/// <summary>\r\n///\t\tOne sentence.\r\n/// </summary>\r\n'
FIXTURES = [
	# name, file text, field, expected value
	('single-line summary counts 1', '/// <summary>X.</summary>\r\nclass A { }\r\n', 'NOTFORM', 1),
	('section 9 block counts 0', BLOCK + 'class A { }\r\n', 'NOTFORM', 0),
	('indented section 9 block counts 0', T + '/// <summary>\r\n' + T + '///\t\tOne sentence.\r\n' + T + '/// </summary>\r\n', 'NOTFORM', 0),
	('two sentence lines count 0', '/// <summary>\r\n///\t\tOne.\r\n///\t\tTwo.\r\n/// </summary>\r\n', 'NOTFORM', 0),
	('sentence line without its period counts 1', '/// <summary>\r\n///\t\tOne sentence\r\n/// </summary>\r\n', 'NOTFORM', 1),
	('one tab instead of two counts 1', '/// <summary>\r\n///\tOne sentence.\r\n/// </summary>\r\n', 'NOTFORM', 1),
	('one space instead of two tabs counts 1', '/// <summary>\r\n/// One sentence.\r\n/// </summary>\r\n', 'NOTFORM', 1),
	('sentence broken across two lines counts 1', '/// <summary>\r\n///\t\tOne long\r\n///\t\tsentence.\r\n/// </summary>\r\n', 'NOTFORM', 1),
	('para inside summary counts 1', '/// <summary>\r\n///\t\tOne.\r\n///\t\t<para>\r\n///\t\tTwo.\r\n///\t\t</para>\r\n/// </summary>\r\n', 'NOTFORM', 1),
	('trailing space after the period counts 1', '/// <summary>\r\n///\t\tOne sentence. \r\n/// </summary>\r\n', 'NOTFORM', 1),
	('closer indented unlike opener counts 1', T + '/// <summary>\r\n' + T + '///\t\tOne.\r\n/// </summary>\r\n', 'NOTFORM', 1),
	('LF-only block counts 1', '/// <summary>\n///\t\tOne sentence.\n/// </summary>\n', 'NOTFORM', 1),
	('text on the opener line counts 1', '/// <summary>One.\r\n///\t\tTwo.\r\n/// </summary>\r\n', 'NOTFORM', 1),
	('two sentences on one line: NOTFORM 0', '/// <summary>\r\n///\t\tOne. Two.\r\n/// </summary>\r\n', 'NOTFORM', 0),
	('two sentences on one line: MIDSENT 1', '/// <summary>\r\n///\t\tOne. Two.\r\n/// </summary>\r\n', 'MIDSENT', 1),
	('e.g. followed by lowercase: MIDSENT 0', '/// <summary>\r\n///\t\tSmall (e.g. the sidebar) ones.\r\n/// </summary>\r\n', 'MIDSENT', 0),
	('sentence then <see>: MIDSENT 1', '/// <summary>\r\n///\t\tOne. <see cref="X"/> two.\r\n/// </summary>\r\n', 'MIDSENT', 1),
	('well-formed doc run: XMLBAD 0', BLOCK + 'class A { }\r\n', 'XMLBAD', 0),
	('unclosed summary: XMLBAD 1', '/// <summary>\r\n///\t\tOne.\r\nclass A { }\r\n', 'XMLBAD', 1),
	('para moved out without its closer: XMLBAD 1', BLOCK + '/// <remarks>\r\n///\t\t<para>\r\n///\t\tTwo.\r\n/// </remarks>\r\nclass A { }\r\n', 'XMLBAD', 1),
]
PAIRS = [
	# name, text a, text b, field, expect equal
	('re-broken summary keeps DOCW', '/// <summary>\r\n///\t\tOne. Two\r\n///\t\tthree.\r\n/// </summary>\r\nclass A { }\r\n', '/// <summary>\r\n///\t\tOne.\r\n///\t\tTwo three.\r\n/// </summary>\r\nclass A { }\r\n', 'DOCW', True),
	('re-broken summary changes DOCX', '/// <summary>\r\n///\t\tOne. Two\r\n///\t\tthree.\r\n/// </summary>\r\nclass A { }\r\n', '/// <summary>\r\n///\t\tOne.\r\n///\t\tTwo three.\r\n/// </summary>\r\nclass A { }\r\n', 'DOCX', False),
	('para moved to remarks keeps DOCW', '/// <summary>\r\n///\t\tOne.\r\n///\t\t<para>\r\n///\t\tTwo.\r\n///\t\t</para>\r\n/// </summary>\r\n', '/// <summary>\r\n///\t\tOne.\r\n/// </summary>\r\n/// <remarks>\r\n///\t\t<para>\r\n///\t\tTwo.\r\n///\t\t</para>\r\n/// </remarks>\r\n', 'DOCW', True),
	('a changed word changes DOCW', BLOCK, BLOCK.replace('One', 'Une'), 'DOCW', False),
	('a duplicated doc line changes DOCW', BLOCK, BLOCK.replace('///\t\tOne sentence.\r\n', '///\t\tOne sentence.\r\n///\t\tOne sentence.\r\n'), 'DOCW', False),
	('a wrapped declaration keeps CODE', 'void M(int a, int b)\r\n{\r\n}\r\n', 'void M(\r\n\tint a,\r\n\tint b)\r\n{\r\n}\r\n', 'CODE', True),
	('a wrapped declaration changes CODEX', 'void M(int a, int b)\r\n{\r\n}\r\n', 'void M(\r\n\tint a,\r\n\tint b)\r\n{\r\n}\r\n', 'CODEX', False),
	('a doc-only change keeps CODEX', BLOCK + 'class A { }\r\n', BLOCK.replace('One', 'Une') + 'class A { }\r\n', 'CODEX', True),
	('a changed code token changes CODE', 'class A { }\r\n', 'class B { }\r\n', 'CODE', False),
]


def selftest():
	passed = failed = 0
	for name, text, field, want in FIXTURES:
		got = shape_bytes(text.encode('utf-8'))[field]
		ok = got == want
		passed += ok
		failed += not ok
		print(f'{"PASS" if ok else "FAIL"} {name}: {field}={got} want {want}')
	for name, a, b, field, equal in PAIRS:
		va = shape_bytes(a.encode('utf-8'))[field]
		vb = shape_bytes(b.encode('utf-8'))[field]
		ok = (va == vb) == equal
		passed += ok
		failed += not ok
		print(f'{"PASS" if ok else "FAIL"} {name}: {field} {va} {"==" if va == vb else "!="} {vb}')
	print(f'SELFTEST PASS={passed} FAIL={failed}')


def main(argv):
	sys.stdout.reconfigure(newline='\n')
	if len(argv) >= 2 and argv[1] == 'selftest':
		selftest()
	elif len(argv) >= 3 and argv[1] == 'census':
		root = argv[2].rstrip('/\\')
		report(root, walk(root))
	elif len(argv) >= 4 and argv[1] == 'shape':
		report(argv[2].rstrip('/\\'), argv[3:])
	else:
		print(__doc__)
		sys.exit(2)


if __name__ == '__main__':
	main(sys.argv)
