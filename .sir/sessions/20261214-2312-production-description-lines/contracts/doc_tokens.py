r"""Word-boundary fingerprint of the XML documentation text of C# source files, for session
20261214-2312-production-description-lines. Frozen at Gate 2 with the rest of contracts/.

summary_shape.py's DOCW (20261209-1756-app-summary-docs) deletes ALL whitespace before hashing,
so two words joined into one ("is ignored" -> "isignored"), or one word split in two, leaves DOCW
unchanged. This instrument keeps the word boundaries and drops only their width and placement,
so a re-broken or re-indented line keeps DOCT and a joined or split word changes it.

usage:
  python -I doc_tokens.py shape <root> <relative path>...
      the named files only, one line per file, then a TOTAL line.
  python -I doc_tokens.py selftest
      runs the fixtures below and prints one line per fixture, then SELFTEST PASS=<n> FAIL=<m>.

Each file line is:
  <relative path> DOCN=<tokens> DOCT=<fingerprint>
The TOTAL line is:
  TOTAL FILES=<files> DOCN=<sum>

A /// line is summary_shape.py's: a line whose first characters other than spaces and tabs are ///.
The file is decoded as UTF-8 (a BOM is dropped) and split on LF; one trailing CR is dropped per line.
The body of a /// line is the text after its first ///. In every body, in file order, each of the
six structural tags <summary> </summary> <remarks> </remarks> <para> </para> is replaced by one
space (the same six DOCW removes), and the result is split on whitespace (Python str.split() with
no argument). The tokens of every body, in order, form the file's token sequence.
DOCN  the number of tokens.
DOCT  the first 16 hex digits of the SHA-256 of the UTF-8 bytes of the tokens, each followed by LF.
      Unchanged by re-breaking lines at a space, by indentation, or by moving one of the six
      structural tags; changed by any token added, removed, altered or reordered, by two tokens
      joined into one, by one token split in two, and by a space added or removed between a
      tag and the text it touches (for example '</c>.' versus '</c> .').
"""
import hashlib
import importlib.util
import sys

STRUCTURAL = ('<summary>', '</summary>', '<remarks>', '</remarks>', '<para>', '</para>')
SUMMARY_SHAPE = 'C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py'


def tokens_of(raw):
	text = raw.decode('utf-8-sig')
	tokens = []
	for line in text.split('\n'):
		if line.endswith('\r'):
			line = line[:-1]
		stripped = line.lstrip(' \t')
		if not stripped.startswith('///'):
			continue
		body = stripped[3:]
		for tag in STRUCTURAL:
			body = body.replace(tag, ' ')
		tokens.extend(body.split())
	return tokens


def shape_bytes(raw):
	tokens = tokens_of(raw)
	digest = hashlib.sha256(''.join(t + '\n' for t in tokens).encode('utf-8')).hexdigest()[:16]
	return {'DOCN': len(tokens), 'DOCT': digest}


def report(root, rels):
	files = 0
	docn = 0
	for rel in rels:
		with open(root + '/' + rel, 'rb') as handle:
			s = shape_bytes(handle.read())
		print(rel + ' ' + ' '.join(f'{k}={v}' for k, v in s.items()))
		files += 1
		docn += s['DOCN']
	print(f'TOTAL FILES={files} DOCN={docn}')


R = '\r\n'
BASE = '/// <remarks>' + R + '///\t\tThe band is ignored entirely rather than treated as a line.' + R + '///\t\tIt is <c>None</c>.' + R + '/// </remarks>' + R + 'class A { }' + R
PAIRS = [
	# name, text a, text b, field, expect equal
	('a sentence re-broken across two lines keeps DOCT', BASE, BASE.replace('ignored entirely', 'ignored' + R + '///\t\tentirely'), 'DOCT', True),
	('two lines joined at a space keeps DOCT', BASE, BASE.replace('line.' + R + '///\t\tIt', 'line. It'), 'DOCT', True),
	('three tabs instead of two keeps DOCT', BASE, BASE.replace('///\t\tIt is', '///\t\t\tIt is'), 'DOCT', True),
	('LF instead of CRLF keeps DOCT', BASE, BASE.replace(R, '\n'), 'DOCT', True),
	('a <para> moved off its text keeps DOCT', '/// <remarks>' + R + '///\t\t<para>One.' + R + '///\t\t</para>' + R + '/// </remarks>' + R, '/// <remarks>' + R + '///\t\t<para>' + R + '///\t\tOne.' + R + '///\t\t</para>' + R + '/// </remarks>' + R, 'DOCT', True),
	('a code line changed keeps DOCT', BASE, BASE.replace('class A', 'class B'), 'DOCT', True),
	('two words joined changes DOCT', BASE, BASE.replace('ignored entirely', 'ignoredentirely'), 'DOCT', False),
	('one word split changes DOCT', BASE, BASE.replace('entirely', 'entire ly'), 'DOCT', False),
	('a space before the period after a tag changes DOCT', BASE, BASE.replace('</c>.', '</c> .'), 'DOCT', False),
	('a changed word changes DOCT', BASE, BASE.replace('ignored', 'ignores'), 'DOCT', False),
	('two sentences swapped changes DOCT', BASE, BASE.replace('///\t\tThe band is ignored entirely rather than treated as a line.' + R + '///\t\tIt is <c>None</c>.' + R, '///\t\tIt is <c>None</c>.' + R + '///\t\tThe band is ignored entirely rather than treated as a line.' + R), 'DOCT', False),
	('a duplicated doc line changes DOCT', BASE, BASE.replace('///\t\tIt is <c>None</c>.' + R, '///\t\tIt is <c>None</c>.' + R + '///\t\tIt is <c>None</c>.' + R), 'DOCT', False),
	('a joined word changes DOCN', BASE, BASE.replace('ignored entirely', 'ignoredentirely'), 'DOCN', False),
]
FIXTURES = [
	# name, file text, field, expected value
	('fixture token count: 11 + 3, the remarks tags dropped', BASE, 'DOCN', 14),
	('a //// line is a /// line, as in summary_shape.py', '//// One two' + R, 'DOCN', 3),
	('a code line holding /// later is not a /// line', 'int x = 1; /// One' + R, 'DOCN', 0),
]


def load_summary_shape():
	# Never write a __pycache__ into another session's contracts directory.
	sys.dont_write_bytecode = True
	spec =importlib.util.spec_from_file_location('summary_shape', SUMMARY_SHAPE)
	module = importlib.util.module_from_spec(spec)
	spec.loader.exec_module(module)
	return module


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
	# The hole this instrument closes: summary_shape.py's DOCW is blind to a joined pair.
	ss = load_summary_shape()
	joined = BASE.replace('ignored entirely', 'ignoredentirely')
	wa = ss.shape_bytes(BASE.encode('utf-8'))['DOCW']
	wb = ss.shape_bytes(joined.encode('utf-8'))['DOCW']
	ok = wa == wb
	passed += ok
	failed += not ok
	print(f'{"PASS" if ok else "FAIL"} summary_shape.py DOCW is blind to two words joined: DOCW {wa} {"==" if wa == wb else "!="} {wb}')
	print(f'SELFTEST PASS={passed} FAIL={failed}')


def main(argv):
	sys.stdout.reconfigure(newline='\n')
	if len(argv) == 2 and argv[1] == 'selftest':
		selftest()
	elif len(argv) >= 4 and argv[1] == 'shape':
		report(argv[2].rstrip('/\\'), argv[3:])
	else:
		print(__doc__)
		sys.exit(2)


if __name__ == '__main__':
	main(sys.argv)
