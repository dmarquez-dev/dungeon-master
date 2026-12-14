r"""Shape of the XML documentation description lines OUTSIDE <summary> elements, for session
20261210-2300-app-tests-summary-shape. Frozen at Gate 2 with the rest of contracts/.

summary_shape.py (20261209-1756-app-summary-docs) judges <summary> elements and fingerprints
words and code; this instrument judges the other elements' text lines, which it cannot see.

usage:
  python -I desc_shape.py census <root>
      every *.cs file under <root>, skipping any directory named bin or obj,
      one line per file, then a TOTAL line.
  python -I desc_shape.py shape <root> <relative path>...
      the named files only, one line per file, then a TOTAL line.
  python -I desc_shape.py selftest
      runs the fixtures below and prints one line per fixture, then SELFTEST PASS=<n> FAIL=<m>.

Each file line is:
  <relative path> ONESPACE= I1= DESC= DTAB= DEND= DMID=
The TOTAL line is:
  TOTAL FILES=<files> ONESPACE=<sum> I1=<sum> DESC=<sum> DTAB=<sum> DEND=<sum> DMID=<sum> FILESOUT=<files with DTAB+DEND+DMID > 0>

The file is decoded as UTF-8 (a BOM is dropped) and split on LF; a line keeps its CR for
ONESPACE and drops one trailing CR for every other field.
A doc line is a line matching ^[ \t]*///($|[^/]); its body is the text after the first ///
with spaces and tabs stripped from both ends; its prefix is the spaces and tabs between ///
and the body.

ONESPACE  lines matching ^[ \t]*/// [^<\s]: the count of .sir/backlog.md's row filed by
          20261210-1842-unit-ui-test-summary-shape (its git grep -E predicate), every element.
I1        the I1 description-line indentation program (section 5 of the 20261105-0106-core-two-row-sweep
          contract C1-measurement.md), every element: doc lines whose body is not empty and is
          not one tag (^<[^<>]*>$) and whose prefix is not one or more tabs only, two at least.
DESC      description lines outside <summary>: doc lines whose body is not empty and is not one
          tag (^<[^<>]*>$), not lying on or between a doc line holding '<summary>' and the next
          doc line holding '</summary>'.
DTAB      DESC lines whose prefix is not exactly two tabs.
DEND      DESC lines whose body does not end with '.'.
DMID      DESC lines whose body holds a sentence boundary: \.\s+[A-Z0-9<("], the regex of
          summary_shape.py's MIDSENT and of sentence_lines.py.
"""
import os
import re
import sys

DOC = re.compile(r'^[ \t]*///($|[^/])')
ONESPACE = re.compile(r'^[ \t]*/// [^<\s]')
TAGONLY = re.compile(r'^<[^<>]*>$')
BOUNDARY = re.compile(r'\.\s+[A-Z0-9<("]')


def split_doc(line):
	t = re.sub(r'^[ \t]*///', '', line, count=1)
	body = t.strip(' \t')
	prefix = t[:len(t) - len(t.lstrip(' \t'))]
	return prefix, body


def shape_bytes(raw):
	text = raw.decode('utf-8-sig')
	f = dict(ONESPACE=0, I1=0, DESC=0, DTAB=0, DEND=0, DMID=0)
	inside = False
	for keep in text.split('\n'):
		if ONESPACE.match(keep):
			f['ONESPACE'] += 1
		line = keep[:-1] if keep.endswith('\r') else keep
		if not DOC.match(line):
			continue
		prefix, body = split_doc(line)
		described = body != '' and not TAGONLY.match(body)
		if described and not re.fullmatch(r'\t\t+', prefix):
			f['I1'] += 1
		opens = '<summary>' in body
		closes = '</summary>' in body
		if opens:
			inside = True
		if not inside and described:
			f['DESC'] += 1
			if prefix != '\t\t':
				f['DTAB'] += 1
			if not body.endswith('.'):
				f['DEND'] += 1
			if BOUNDARY.search(body):
				f['DMID'] += 1
		if closes:
			inside = False
	return f


def walk(root):
	found = []
	for dirpath, dirnames, filenames in os.walk(root):
		dirnames[:] = [d for d in dirnames if d not in ('bin', 'obj')]
		for name in filenames:
			if name.endswith('.cs'):
				found.append(os.path.relpath(os.path.join(dirpath, name), root).replace('\\', '/'))
	return sorted(found)


def report(root, rels):
	totals = dict(FILES=0, ONESPACE=0, I1=0, DESC=0, DTAB=0, DEND=0, DMID=0, FILESOUT=0)
	for rel in rels:
		with open(root + '/' + rel, 'rb') as handle:
			s = shape_bytes(handle.read())
		print(rel + ' ' + ' '.join(f'{k}={v}' for k, v in s.items()))
		totals['FILES'] += 1
		for k in s:
			totals[k] += s[k]
		totals['FILESOUT'] += 1 if s['DTAB'] + s['DEND'] + s['DMID'] else 0
	print('TOTAL ' + ' '.join(f'{k}={v}' for k, v in totals.items()))


T = '\t'
FIXTURES = [
	# name, file text, field, expected value
	('row control: a tab then /// Text. counts 1', T + '/// Text.\r\n', 'ONESPACE', 1),
	('row control: a tab then /// <summary> counts 0', T + '/// <summary>\r\n', 'ONESPACE', 0),
	('row control: a tab then /// two tabs Text. counts 0', T + '///\t\tText.\r\n', 'ONESPACE', 0),
	('one-space line on an LF-only file counts 1', T + '/// Text.\n', 'ONESPACE', 1),
	('one-space line starting with a tag: ONESPACE 0', '/// <c>GET</c> and more.\r\n', 'ONESPACE', 0),
	('one-space line starting with a tag: I1 1', '/// <c>GET</c> and more.\r\n', 'I1', 1),
	('I1 program fixture counts 2', '///\t\tGood line.\r\n/// Bad line with space.\r\n///    \tMixed.\r\n/// <summary>\r\n///\t\t<see cref="X"/> starts with tag.\r\n', 'I1', 2),
	('I1 accepts three tabs', '///\t\t\tText.\r\n', 'I1', 0),
	('DTAB rejects three tabs', '/// <remarks>\r\n///\t\t\tText.\r\n/// </remarks>\r\n', 'DTAB', 1),
	('DTAB rejects one tab', '/// <remarks>\r\n///\tText.\r\n/// </remarks>\r\n', 'DTAB', 1),
	('in-form remarks: DESC 2', '/// <remarks>\r\n///\t\tOne.\r\n///\t\tTwo.\r\n/// </remarks>\r\n', 'DESC', 2),
	('in-form remarks: DTAB 0', '/// <remarks>\r\n///\t\tOne.\r\n///\t\tTwo.\r\n/// </remarks>\r\n', 'DTAB', 0),
	('in-form remarks: DEND 0', '/// <remarks>\r\n///\t\tOne.\r\n///\t\tTwo.\r\n/// </remarks>\r\n', 'DEND', 0),
	('in-form remarks: DMID 0', '/// <remarks>\r\n///\t\tOne.\r\n///\t\tTwo.\r\n/// </remarks>\r\n', 'DMID', 0),
	('one-space remarks line: DTAB 1', '/// <remarks>\r\n/// One.\r\n/// </remarks>\r\n', 'DTAB', 1),
	('sentence across two lines: DEND 1', '/// <remarks>\r\n///\t\tOne long\r\n///\t\tsentence.\r\n/// </remarks>\r\n', 'DEND', 1),
	('two sentences on one line: DMID 1', '/// <remarks>\r\n///\t\tOne. Two.\r\n/// </remarks>\r\n', 'DMID', 1),
	('e.g. before lowercase: DMID 0', '/// <remarks>\r\n///\t\tSmall (e.g. the sidebar) ones.\r\n/// </remarks>\r\n', 'DMID', 0),
	('sentence then inline tag: DMID 1', '/// <remarks>\r\n///\t\tOne. <see cref="X"/> two.\r\n/// </remarks>\r\n', 'DMID', 1),
	('colon-ended line: DEND 1', '/// <para>\r\n///\t\tTwo things sit outside it:\r\n/// </para>\r\n', 'DEND', 1),
	('tag-only lines are not DESC', '/// <remarks>\r\n/// <para>\r\n///\t\t<para>\r\n/// </para>\r\n/// </remarks>\r\n', 'DESC', 0),
	('summary text is not DESC', '/// <summary>\r\n/// One long\r\n/// </summary>\r\n', 'DESC', 0),
	('summary text is ONESPACE', '/// <summary>\r\n/// One long\r\n/// </summary>\r\n', 'ONESPACE', 1),
	('single-line summary is not DESC', T + '/// <summary>One.</summary>\r\n' + T + '/// <remarks>\r\n' + T + '///\t\tTwo.\r\n' + T + '/// </remarks>\r\n', 'DESC', 1),
	('line after a summary closer is DESC', '/// <summary>\r\n///\t\tOne.\r\n/// </summary>\r\n/// <returns>Two.</returns>\r\n', 'DESC', 1),
	('single-line element: DTAB 1', '/// <returns>Two.</returns>\r\n', 'DTAB', 1),
	('single-line element: DEND 1', '/// <returns>Two.</returns>\r\n', 'DEND', 1),
	('split single-line element: DEND 0', '/// <returns>\r\n///\t\tTwo.\r\n/// </returns>\r\n', 'DEND', 0),
	('a //// line is not a doc line', '//// <remarks> One\r\n', 'DESC', 0),
	('a code line is not a doc line', 'int x = 1; /// One\r\n', 'DESC', 0),
]


def selftest():
	passed = failed = 0
	for name, text, field, want in FIXTURES:
		got = shape_bytes(text.encode('utf-8'))[field]
		ok = got == want
		passed += ok
		failed += not ok
		print(f'{"PASS" if ok else "FAIL"} {name}: {field}={got} want {want}')
	print(f'SELFTEST PASS={passed} FAIL={failed}')


def main(argv):
	sys.stdout.reconfigure(newline='\n')
	if len(argv) == 2 and argv[1] == 'selftest':
		selftest()
	elif len(argv) == 3 and argv[1] == 'census':
		root = argv[2].rstrip('/\\')
		report(root, walk(root))
	elif len(argv) >= 4 and argv[1] == 'shape':
		report(argv[2].rstrip('/\\'), argv[3:])
	else:
		print(__doc__)
		sys.exit(2)


if __name__ == '__main__':
	main(sys.argv)
