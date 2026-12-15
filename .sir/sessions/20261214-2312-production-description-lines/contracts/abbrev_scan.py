r"""Inverse-hole scan, for session 20261214-2312-production-description-lines (an authoring
measurement for Gate 2; no acceptance criterion runs it).

DESC lines (desc_shape.py's definition) whose body ends with a '.' that may
not end a sentence, and every '.'+whitespace inside a body preceded by such a token.

usage: python -I abbrev_scan.py scan <root> <rel>...
       python -I abbrev_scan.py selftest

A suspect token is the run of non-space characters ending at the '.', when it is one of the listed
abbreviations, holds an interior '.', is one or two letters long, or is '...'.
"""
import re
import sys

DOC = re.compile(r'^[ \t]*///($|[^/])')
TAGONLY = re.compile(r'^<[^<>]*>$')
ABBR = {'e.g.', 'i.e.', 'etc.', 'vs.', 'cf.', 'approx.', 'no.', 'fig.', 'al.', 'mr.', 'dr.', 'st.', 'ca.', 'resp.', 'viz.', 'incl.', 'min.', 'max.', 'p.', 'pp.', 'ch.', 'sec.', 'ver.', 'v.'}


def suspect(token):
	t = token.lstrip('(["\'').lower()
	if t in ABBR or t.endswith('...'):
		return True
	core = t[:-1]
	if '.' in core and not core.endswith('>'):
		return True
	return len(core) <= 2 and core.isalpha()


def scan(texts):
	hits = 0
	lines_seen = 0
	for rel, text in texts:
		inside = False
		for n, keep in enumerate(text.split('\n'), 1):
			line = keep[:-1] if keep.endswith('\r') else keep
			if not DOC.match(line):
				continue
			body = re.sub(r'^[ \t]*///', '', line, count=1).strip(' \t')
			described = body != '' and not TAGONLY.match(body)
			if '<summary>' in body:
				inside = True
			if not inside and described:
				lines_seen += 1
				for m in re.finditer(r'(\S+\.)(\s+|$)', body):
					if suspect(m.group(1)):
						hits += 1
						where = 'END' if m.group(2) == '' else 'MID'
						print(f'{rel}:{n} {where} {m.group(1)!r} | {body}')
			if '</summary>' in body:
				inside = False
	print(f'TOTAL DESCLINES={lines_seen} SUSPECTS={hits}')
	return lines_seen, hits


FIXTURES = [
	# name, text, expected (DESCLINES, SUSPECTS)
	('e.g. ending a remarks line is a suspect', '/// <remarks>\r\n///\t\tSmall ones, e.g.\r\n///\t\tThe sidebar.\r\n/// </remarks>\r\n', (2, 1)),
	('a plain sentence end is not a suspect', '/// <remarks>\r\n///\t\tThe sidebar is small.\r\n/// </remarks>\r\n', (1, 0)),
	('a summary line is not scanned', '/// <summary>\r\n///\t\tSmall ones, e.g.\r\n/// </summary>\r\n', (0, 0)),
	('i.e. inside a line is a MID suspect', '/// <remarks>\r\n///\t\tOne, i.e. two.\r\n/// </remarks>\r\n', (1, 1)),
]


def selftest():
	passed = failed = 0
	for name, text, want in FIXTURES:
		got = scan([('fixture', text)])
		ok = got == want
		passed += ok
		failed += not ok
		print(f'{"PASS" if ok else "FAIL"} {name}: {got} want {want}')
	print(f'SELFTEST PASS={passed} FAIL={failed}')


def main(argv):
	sys.stdout.reconfigure(encoding='utf-8', newline='\n')
	if len(argv) == 2 and argv[1] == 'selftest':
		selftest()
	elif len(argv) >= 4 and argv[1] == 'scan':
		scan([(rel, open(argv[2] + '/' + rel, 'rb').read().decode('utf-8-sig')) for rel in argv[3:]])
	else:
		print(__doc__)
		sys.exit(2)


if __name__ == '__main__':
	main(sys.argv)
