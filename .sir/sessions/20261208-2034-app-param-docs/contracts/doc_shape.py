"""Per-file shape of the XML documentation comments in C# source files.

usage: python -I doc_shape.py <root> <relative path>...
prints one line per file:
  <relative path> LF= CR= LONECR= BOM= SINGLE= PARAMS= BLOCKS= SUMMARIES= SUMBLOCKS= CODE= DOC=

LF, CR      byte counts of 0x0A and 0x0D.
LONECR      CR bytes not followed by LF.
BOM         1 when the file starts with EF BB BF, else 0.
SINGLE      lines holding a whole <param ...>...</param> element on one /// line.
PARAMS      occurrences of '<param name=' on /// lines.
BLOCKS      <param> elements in the dotnet-format section 9 form: an opener line
            '<indent>/// <param name="X">', one or more text lines
            '<indent>///<TAB><TAB><text ending in a period>', and a closer line
            '<indent>/// </param>', every line CRLF-terminated, the same <indent>
            (tabs only) on all of them, no trailing whitespace on any of them.
SUMMARIES   occurrences of '<summary>' on /// lines.
SUMBLOCKS   <summary> elements in the same section 9 form as BLOCKS, with the
            opener '<indent>/// <summary>' and the closer '<indent>/// </summary>'.
CODE        first 16 hex digits of the SHA-256 of every line that is not a ///
            line, with all whitespace removed and the lines concatenated.
DOC         first 16 hex digits of the SHA-256 of the text after the /// marker
            on every /// line, with all whitespace removed and concatenated.
A /// line is a line whose first non-whitespace characters are ///.
"""
import hashlib
import re
import sys

BLOCK = re.compile(
	r'^(\t*)/// <param name="[^"\r\n]+">\r\n'
	r'(?:\1///\t\t\S[^\r\n]*\.\r\n)+'
	r'\1/// </param>\r\n',
	re.M)
SUMBLOCK = re.compile(
	r'^(\t*)/// <summary>\r\n'
	r'(?:\1///\t\t\S[^\r\n]*\.\r\n)+'
	r'\1/// </summary>\r\n',
	re.M)
SINGLE =re.compile(r'^\s*/// <param name="[^"]*">.*</param>\s*$')


def digest(parts):
	return hashlib.sha256(''.join(parts).encode('utf-8')).hexdigest()[:16]


def shape(path):
	raw = open(path, 'rb').read()
	lf = raw.count(b'\n')
	cr = raw.count(b'\r')
	crlf = raw.count(b'\r\n')
	bom = 1 if raw.startswith(b'\xef\xbb\xbf') else 0
	text = raw.decode('utf-8')
	lines = text.split('\n')
	code = []
	doc = []
	single = 0
	params = 0
	summaries = 0
	for line in lines:
		stripped = line.lstrip()
		if stripped.startswith('///'):
			body = stripped[3:]
			doc.append(''.join(body.split()))
			params += body.count('<param name=')
			summaries += body.count('<summary>')
			if SINGLE.match(line):
				single += 1
		else:
			code.append(''.join(line.split()))
	blocks = len(BLOCK.findall(text))
	sumblocks = len(SUMBLOCK.findall(text))
	return (
		f'LF={lf} CR={cr} LONECR={cr - crlf} BOM={bom} SINGLE={single} '
		f'PARAMS={params} BLOCKS={blocks} SUMMARIES={summaries} SUMBLOCKS={sumblocks} '
		f'CODE={digest(code)} DOC={digest(doc)}')


def main(argv):
	root = argv[1].rstrip('/\\')
	for rel in argv[2:]:
		print(f'{rel} {shape(root + "/" + rel)}')


if __name__ == '__main__':
	main(sys.argv)
