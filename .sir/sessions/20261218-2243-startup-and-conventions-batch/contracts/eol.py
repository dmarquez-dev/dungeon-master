# BEGIN eol.py
# EOL -- byte census of line terminators (contract C2 of 20261218-2243-startup-and-conventions-batch).
# Reads the file as bytes, so no tool in between can strip or add a CR.
# Usage: python eol.py <file>...
#            prints one line per file:
#            <file>: CRLF=<n> LONECR=<n> BARELF=<n> BOM=<0|1> FINAL=<CRLF|LF|CR|NONE>
#            LONECR counts CR bytes not followed by LF; BARELF counts LF bytes not preceded by CR;
#            FINAL is the file's last terminator if the file ends in one, else NONE.
#        python eol.py selftest <work-dir>
#            writes three fixtures into <work-dir> (an existing directory), runs the census on each, and prints
#            one line per check and then SELFTEST PASS=<n> FAIL=<n>.
import os
import sys


def census(path):
	data = open(path, 'rb').read()
	crlf = data.count(b'\r\n')
	lone_cr = data.count(b'\r') - crlf
	bare_lf = data.count(b'\n') - crlf
	bom = 1 if data.startswith(b'\xef\xbb\xbf') else 0
	if data.endswith(b'\r\n'):
		final = 'CRLF'
	elif data.endswith(b'\n'):
		final = 'LF'
	elif data.endswith(b'\r'):
		final = 'CR'
	else:
		final = 'NONE'
	return 'CRLF=%d LONECR=%d BARELF=%d BOM=%d FINAL=%s' % (crlf, lone_cr, bare_lf, bom, final)


def selftest(work):
	cases = [
		('fx-eol-clean.txt', b'a\r\nb\r\n', 'CRLF=2 LONECR=0 BARELF=0 BOM=0 FINAL=CRLF'),
		('fx-eol-mixed.txt', b'a\r\nb\nc\rd', 'CRLF=1 LONECR=1 BARELF=1 BOM=0 FINAL=NONE'),
		('fx-eol-bom.txt', b'\xef\xbb\xbfa\r\nb\n', 'CRLF=1 LONECR=0 BARELF=1 BOM=1 FINAL=LF'),
	]
	passed = 0
	failed = 0
	for name, data, expected in cases:
		path = os.path.join(work, name)
		with open(path, 'wb') as handle:
			handle.write(data)
		ok = census(path) == expected
		print('CHECK %s %s' % (name, 'PASS' if ok else 'FAIL'))
		if ok:
			passed += 1
		else:
			failed += 1
	print('SELFTEST PASS=%d FAIL=%d' % (passed, failed))


if len(sys.argv) >= 2 and sys.argv[1] == 'selftest':
	if len(sys.argv) != 3 or not os.path.isdir(sys.argv[2]):
		sys.exit('usage: python eol.py selftest <work-dir>')
	selftest(sys.argv[2])
elif len(sys.argv) >= 2:
	for argument in sys.argv[1:]:
		print('%s: %s' % (argument, census(argument)))
else:
	sys.exit('usage: python eol.py <file>... | selftest <work-dir>')
# END eol.py
