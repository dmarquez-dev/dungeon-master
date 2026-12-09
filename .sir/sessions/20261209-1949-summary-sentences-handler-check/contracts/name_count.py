r"""Counts an ASCII name in a file's bytes, for session
20261209-1949-summary-sentences-handler-check. Frozen at Gate 2 with the rest of contracts/.

usage:
  python -I name_count.py <file> <name>
      prints '<count> <file>', where <count> is the number of non-overlapping
      occurrences of the ASCII bytes of <name> in the file.

Used on a compiled assembly: a method an assembly calls in another assembly is named in
its metadata #Strings heap (the MemberRef name), so the name's bytes are present when the
call is compiled in and absent when nothing in the assembly names it. A C# string literal
is UTF-16 in the #US heap and is not matched; a test method whose name contains the
name is matched, so count only an assembly that declares no such method.
"""
import sys


def main(argv):
	sys.stdout.reconfigure(newline='\n')
	if len(argv) != 3:
		print(__doc__)
		sys.exit(2)
	with open(argv[1], 'rb') as handle:
		data = handle.read()
	print(str(data.count(argv[2].encode('ascii'))) + ' ' + argv[1])


if __name__ == '__main__':
	main(sys.argv)
