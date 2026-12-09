r"""Second count of the two-sentence <summary> text lines, for session
20261209-1949-summary-sentences-handler-check. Frozen at Gate 2 with the rest of contracts/.

It shares no code with summary_shape.py (the first count, its MIDSENT field): this one
does not require the element to match the section 9 regex, it only tracks the opener and
closer lines, so it also sees a two-sentence line inside an element that is out of form.

usage:
  python -I sentence_lines.py count <root>
      every *.cs file under <root>, skipping any directory named bin or obj; prints one
      line per hit, '<relative path>:<line number>: <line, tabs shown as <T>>', then
      'COUNT <n>'.
  python -I sentence_lines.py selftest
      runs the fixtures below and prints one line per fixture, then
      'SELFTEST PASS=<n> FAIL=<m>'.

A hit is a line, read from the CRLF bytes split on CRLF, that lies strictly between a line
whose text after its leading tabs is exactly '/// <summary>' and the next line whose text
after its leading tabs is exactly '/// </summary>', and that contains a match of
\.\s+[A-Z0-9<("]  (the backlog row's sentence predicate). A line holding three sentences
is one hit.
"""
import os
import re
import sys

BOUNDARY = re.compile(r'\.\s+[A-Z0-9<("]')


def hits(raw):
	found = []
	inside = False
	for number, line in enumerate(raw.decode('utf-8-sig').split('\r\n'), 1):
		text = line.lstrip('\t')
		if text == '/// <summary>':
			inside = True
			continue
		if text == '/// </summary>':
			inside = False
			continue
		if inside and BOUNDARY.search(text):
			found.append((number, line))
	return found


def count(root):
	total = 0
	for dirpath, dirnames, filenames in os.walk(root):
		dirnames[:] = sorted(d for d in dirnames if d not in ('bin', 'obj'))
		for name in sorted(filenames):
			if not name.endswith('.cs'):
				continue
			path = os.path.join(dirpath, name)
			rel = os.path.relpath(path, root).replace(os.sep, chr(47))
			with open(path, 'rb') as handle:
				for number, line in hits(handle.read()):
					total += 1
					print(rel + ':' + str(number) + ': ' + line.replace('\t', '<T>'))
	print('COUNT ' + str(total))


FIXTURES = [
	# name, file text, expected hits
	('row control: One. Two. counts 1', '/// <summary>\r\n///\t\tOne. Two.\r\n/// </summary>\r\n', 1),
	('row control: e.g. before lowercase counts 0', '/// <summary>\r\n///\t\tSmall (e.g. the sidebar) ones.\r\n/// </summary>\r\n', 0),
	('three sentences on one indented line count 1', '\t/// <summary>\r\n\t///\t\tZoom. Clamped to [0.25, 4.0]. Default 1.0.\r\n\t/// </summary>\r\n', 1),
	('sentence then inline tag counts 1', '/// <summary>\r\n///\t\tOne. <see cref="X"/> two.\r\n/// </summary>\r\n', 1),
	('one sentence per line counts 0', '/// <summary>\r\n///\t\tOne.\r\n///\t\tTwo.\r\n/// </summary>\r\n', 0),
	('two sentences in remarks count 0', '/// <remarks>\r\n///\t\tOne. Two.\r\n/// </remarks>\r\n', 0),
]


def selftest():
	passed = failed = 0
	for name, text, want in FIXTURES:
		got = len(hits(text.encode('utf-8')))
		ok = got == want
		passed += ok
		failed += not ok
		print(('PASS' if ok else 'FAIL') + ' ' + name + ': ' + str(got) + ' want ' + str(want))
	print('SELFTEST PASS=' + str(passed) + ' FAIL=' + str(failed))


def main(argv):
	sys.stdout.reconfigure(newline='\n')
	if len(argv) == 2 and argv[1] == 'selftest':
		selftest()
	elif len(argv) == 3 and argv[1] == 'count':
		count(argv[2].rstrip('/\\'))
	else:
		print(__doc__)
		sys.exit(2)


if __name__ == '__main__':
	main(sys.argv)
