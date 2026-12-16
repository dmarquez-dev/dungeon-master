"""Hidden-boundary scan over DESC lines (desc_shape.py's definition), for session
20261216-0042-dungeonmaster-tests-description-lines. Frozen at Gate 2; an authoring measurement
(C1-description-form.md section 5), no acceptance criterion runs it.

usage: python -I -B hidden.py <root> <rel>...   |   python -I -B hidden.py selftest
HIDDEN: a '.' (optionally then ')' or '"' or a closing </b>/</i>) then whitespace then a character DMID does not open on.
CLOSED: a '.' then a closing ')' '"' </b> </i> then whitespace then a DMID opener (DMID's regex misses these).
"""
import re
import sys

DOC = re.compile(r'^[ \t]*///($|[^/])')
TAGONLY = re.compile(r'^<[^<>]*>$')
HIDDEN = re.compile(r'\.(?:[)"]|</b>|</i>)?\s+[^A-Z0-9<("\s]')
CLOSED = re.compile(r'\.(?:[)"]|</b>|</i>)\s+[A-Z0-9<("]')


def scan_text(text, rel, out):
	n_desc = hid = clo = 0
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
			n_desc += 1
			if HIDDEN.search(body):
				hid += 1
				out(f'HIDDEN {rel}:{n} | {body}')
			if CLOSED.search(body):
				clo += 1
				out(f'CLOSED {rel}:{n} | {body}')
		if '</summary>' in body:
			inside = False
	return n_desc, hid, clo


def main(argv):
	sys.stdout.reconfigure(encoding='utf-8', newline='\n')
	if argv[1] == 'selftest':
		cases = [('///\t\tOne. two.\r\n', (1, 1, 0)), ('///\t\tOne. Two.\r\n', (1, 0, 0)), ('///\t\t<b>One.</b> Two.\r\n', (1, 0, 1)), ('///\t\t(One.) two.\r\n', (1, 1, 0))]
		p = f = 0
		for text, want in cases:
			got = scan_text(text, 'x', lambda s: None)
			ok = got == want
			p += ok
			f += not ok
			print(f'{"PASS" if ok else "FAIL"} {text!r} {got} want {want}')
		print(f'SELFTEST PASS={p} FAIL={f}')
		return
	root = argv[1]
	td = th = tc = 0
	for rel in argv[2:]:
		with open(root + '/' + rel, 'rb') as h:
			d, hh, c = scan_text(h.read().decode('utf-8-sig'), rel, print)
		td += d
		th += hh
		tc += c
	print(f'TOTAL DESCLINES={td} HIDDEN={th} CLOSED={tc}')


if __name__ == '__main__':
	main(sys.argv)
