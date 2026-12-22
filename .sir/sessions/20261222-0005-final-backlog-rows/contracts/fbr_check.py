# BEGIN fbr_check.py
# FBR_CHECK -- byte-level check of the files the 20261222-0005-final-backlog-rows tasks edit
# (contracts C1 and C2 of that session; generated from the measured base and predicted bytes).
#
# Usage: python -I fbr_check.py check <key> <file>
#     <key> is one of palette, register, uikit, csproj, release, lock (see SHAS below). Reads <file>
#     as bytes, so no tool in between can strip or add a CR, and prints, in this order:
#       KEY <key>
#       SHA256 <hex>
#       STATE BASE | AFTER | OTHER          (BASE: the bytes at 62adb4a as checked out with CRLF;
#                                            AFTER: the predicted bytes once the key's edits land)
#       EOL CRLF=<n> LONECR=<n> BARELF=<n> BOM=<0|1> FINAL=<CRLF|LF|CR|NONE>
#       EDIT <id> OLD=<n> NEW=<n>           (one line per edit: how many times the edit's old_string
#                                            and new_string occur, CRLF form; E4's old_string is the
#                                            first line of its new_string, so OLD stays 1)
#       REVERSE SHA256 <hex> BASE=<yes|no>  (every new_string replaced by its old_string, last edit
#                                            first; printed only when each new_string occurs once;
#                                            BASE=yes proves nothing outside the edits differs from
#                                            the base; otherwise the line reads REVERSE UNAVAILABLE)
#       ROW <n> PIPES <n> STATUS <class>    (key register only: register rows 158 and 176; the
#                                            status cell classified on its leading token after
#                                            stripping `*`, testing deliberately unchanged before
#                                            part done before done, never by substring)
# python -I fbr_check.py selftest <work-dir>
#     writes fixtures into <work-dir> (an existing directory), checks the census, the reverse
#     check and the classifier against them, and prints one CHECK line per case and then
#     SELFTEST PASS=<n> FAIL=<n>.
import hashlib
import os
import sys

EDITS = {
	'palette': [
		('E1',
		 '// Main palette: 8px left margin + 216px wide = 224px right edge; 8px gap before secondary.',
		 '// Main palette: 8px left margin + 220px wide (DmWidthPalette) = 228px right edge; 4px gap before secondary.'),
	],
	'register': [
		('E2',
		 'expose no bindable surface at all | UIKIT-027 | |',
		 'expose no bindable surface at all | UIKIT-027 | **DELIBERATELY UNCHANGED** (20261222-0005-final-backlog-rows, 2026-12-22) -- **closed with no code change: `DmConfirmPopup` and `NotebookView` keep their non-bindable surfaces, as `UIKIT-027`\'s own Suggested direction recommends ("No action recommended today").** The closure was decided at this session\'s Gate 1, escalation E2. Re-measured at `62adb4a`, this session\'s base: `git grep -c BindableProperty 62adb4a -- src/DungeonMaster.App/Controls/DmConfirmPopup src/DungeonMaster.App/Controls/NotebookView` prints nothing, while the same command over `src/DungeonMaster.App/Controls` lists 9 files, so it can match. The entry is revisited if the host page moves to declarative binding, `NotebookView` first, as `UIKIT-027` says. The full record is the `AMENDED 20261222-0005-final-backlog-rows` block on `UIKIT-027` in `04-app-controls-and-theme.md`. **No commit hash for this session is cited:** no code changed for this row, and this session\'s tasks run without git; the orchestrator makes the commit. |'),
		('E3',
		 'without consuming the pointer press. |',
		 "without consuming the pointer press. **[AMENDED 20261222-0005-final-backlog-rows, 2026-12-22 -- 2026-09-16-floor-sidebar-keyboard-route, the drag handle as its own tab stop: the carried item is closed as the accepted cost this row already discloses.** The item carried above, a way to make the handle focusable without consuming the pointer press, was closed at this session's Gate 1, escalation E3, with no code change. Its evidence at `62adb4a`: `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml:106-110` records that the card body takes no focus and cannot be made to, because `IsTabStop`, `TabIndex` and `ITabStopElement` are absent from the public API of .NET MAUI 10 (`:109`), and `:257-279` records the 6b-vi `Button` handle that broke the pointer drag and was reverted, and the keyboard route that now gates on focus anywhere within the floor card. The requirement this row closed on, that a keyboard-only user can reorder floors, stands; the handle stays a `Label` that is not its own tab stop. Every line number in this note is as numbered at `62adb4a`. No existing wording in this cell is changed.**]** |"),
	],
	'uikit': [
		('E4',
		 '`Target` bindable property whose `propertyChanged` runs the same sequence.',
		 '`Target` bindable property whose `propertyChanged` runs the same sequence.\r\n\r\n**[AMENDED 20261222-0005-final-backlog-rows, 2026-12-22 -- 2026-08-17-code-quality-audit, the\r\npermanent deferral of `MASTER-158`: closed as DELIBERATELY UNCHANGED, with no code change.\r\nClassification: CONFIRMED.** This session\'s Gate 1 closed the entry (escalation E2), adopting its own\r\nSuggested direction above: "No action recommended today". The finding was re-measured at `62adb4a`,\r\nthis session\'s base. Neither control declares a bindable property:\r\n`git grep -c BindableProperty 62adb4a -- src/DungeonMaster.App/Controls/DmConfirmPopup src/DungeonMaster.App/Controls/NotebookView`\r\nprints nothing, while the same command over `src/DungeonMaster.App/Controls` lists 9 files, so it\r\ncan match. The "ten types under `Controls/`" are the 10 directories that\r\n`git ls-tree -d --name-only 62adb4a src/DungeonMaster.App/Controls/` lists, and\r\n`git grep -c \'BindableProperty[.]Create\' 62adb4a -- src/DungeonMaster.App/Controls` lists 8 files,\r\none in each of the other eight, so "eight declare bindable properties" still holds. `DmConfirmPopup`\'s\r\nfive inputs are still constructor parameters (`DmConfirmPopup.xaml.cs:30-35`), and `NotebookView`\'s\r\nsurface is still `SaveRequested` (`NotebookView.xaml.cs:120`), `CurrentId` (`:137`), `Open` (`:172`),\r\n`Close` (`:218`) and `SyncName` (`:239`); its constructor is at `:143`, and the `locations:` above\r\nare as the audit numbered them. Closing the entry changes no code, so no other entry\'s claim about\r\neither control moves. The entry is revisited if the host page moves to declarative binding,\r\n`NotebookView` first, as the Suggested direction says. The register row is `MASTER-158` in\r\n`00-master-index.md`. Every line number in this note is as numbered at `62adb4a`.\r\n**Nothing above is changed.**]'),
	],
	'csproj': [
		('E5',
		 '\t\t<!-- Note for MacCatalyst:\r\n\t\tThe default runtime is maccatalyst-x64, except in Release config, in which case the default is maccatalyst-x64;maccatalyst-arm64.\r\n\t\tWhen specifying both architectures, use the plural <RuntimeIdentifiers> instead of the singular <RuntimeIdentifier>.\r\n\t\tThe Mac App Store will NOT accept apps with ONLY maccatalyst-arm64 indicated;\r\n\t\teither BOTH runtimes must be indicated or ONLY macatalyst-x64. -->\r\n\t\t<!-- For example: <RuntimeIdentifiers>maccatalyst-x64;maccatalyst-arm64</RuntimeIdentifiers> -->',
		 '\t\t<!-- Mac Catalyst restores and builds both Mac architectures in every configuration.\r\n\t\t     Left to its defaults, the Mac Catalyst SDK picks one RuntimeIdentifier in Debug\r\n\t\t     (maccatalyst-x64, or maccatalyst-arm64 on an arm64 machine) and RuntimeIdentifiers\r\n\t\t     maccatalyst-x64;maccatalyst-arm64 in Release. NuGet restores one runtime set for\r\n\t\t     the whole project, so a Release restore added maccatalyst-arm64 sections under\r\n\t\t     every target framework in packages.lock.json, and a locked restore failed with\r\n\t\t     NU1004. Naming the set here gives every configuration and machine the same lock\r\n\t\t     file. The Mac App Store accepts both architectures, or maccatalyst-x64 alone,\r\n\t\t     never maccatalyst-arm64 alone. -->\r\n\t\t<RuntimeIdentifiers Condition="$([MSBuild]::GetTargetPlatformIdentifier(\'$(TargetFramework)\')) == \'maccatalyst\'">maccatalyst-x64;maccatalyst-arm64</RuntimeIdentifiers>'),
	],
	'release': [
		('E6',
		 "      # package identity version (v0.2.0 on run 7 gives Identity Version 0.2.0.7).\r\n      #\r\n      # The restore is not locked (no RestoreLockedMode): a Release restore of the App adds\r\n      # maccatalyst-arm64 runtime-identifier sections to packages.lock.json, so locked mode\r\n      # fails with NU1004 (measured on a copy of the tree at 2487792). The runner's checkout is\r\n      # discarded after the job, so the rewritten lock file reaches nothing.\r\n      - name: Publish",
		 '      # package identity version (v0.2.0 on run 7 gives Identity Version 0.2.0.7).\r\n      - name: Publish'),
		('E7',
		 '            -p:WindowsAppSDKSelfContained=true `\r\n            -p:ApplicationDisplayVersion=$env:RELEASE_VERSION `',
		 '            -p:WindowsAppSDKSelfContained=true `\r\n            -p:RestoreLockedMode=true `\r\n            -p:ApplicationDisplayVersion=$env:RELEASE_VERSION `'),
	],
	'lock': [
	],
}

SHAS = {
	'palette': ('src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs', '21a0488bc404f722e31ffc6d2042a61f10871548e11499d9502f77ef6e957e3e', 'd8df22c6745b5fea8b2463042d27ad27f0acc903c8ed7fd8ce75e414d8cd9644'),
	'register': ('docs/audit/00-master-index.md', '10c4b8913ea3300ebb3c3e4fbccf89d264c3f1176ddb917ef80f51db0e91dc2c', 'bb32b12888fe0815cbae669d3d48b921054d79688f4407c6b136861226bd2150'),
	'uikit': ('docs/audit/04-app-controls-and-theme.md', '198929934498f8894dce022a196c00fe8cbd8c629f826da9f6f2434f947f08a0', '5aa75a4251beb74300d1cc8a999fe5c6eb3d6747107fbfa3764eb4d2714c628f'),
	'csproj': ('src/DungeonMaster.App/DungeonMaster.App.csproj', '2d0d0ef424e44718c4fade9ab6222761e6e446294b6836f5dcca5e9d401d14ca', 'ded8c7a573aeec4c629787ed122e71555d60dbdab2a771ef6b8479c0a7690b8c'),
	'release': ('.github/workflows/release.yml', '37f53eff652952a5a2d8464b25593336040952390b6e7b25be56e6c0663e9552', 'a0c1caef7bcdb8ae719d02349e917b8ea66e60d7988e5cefdc0e05c64c198cd8'),
	'lock': ('src/DungeonMaster.App/packages.lock.json', 'fe45e2d9a4c89d1fe7d05219002f86957e9849d62a30dbb73247a1f318214822', 'd8cb03544c583aae8f383c6fc4ac7bd09348c2b6e28967394bc85999492c2db9'),
}


def eol(data):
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
	return 'EOL CRLF=%d LONECR=%d BARELF=%d BOM=%d FINAL=%s' % (crlf, lone_cr, bare_lf, bom, final)


def classify(cell):
	text = cell.replace('*', '').strip().lower()
	if text == '':
		return 'EMPTY'
	for token, label in (('deliberately unchanged', 'DELIBERATELY_UNCHANGED'), ('part done', 'PART_DONE'), ('done', 'DONE'), ('open', 'OPEN')):
		if text.startswith(token):
			rest = text[len(token):]
			if rest == '' or not (rest[0].isalnum() or rest[0] in '-_'):
				return label
	return 'UNCLASSIFIED'


def row_report(text, number):
	marker = '| %d | MASTER-%d |' % (number, number)
	rows = [line for line in text.split('\r\n') if line.startswith(marker)]
	if len(rows) != 1:
		return 'ROW %d FOUND %d' % (number, len(rows))
	fields = rows[0].split('|')
	status = fields[10] if len(fields) == 12 else ''
	return 'ROW %d PIPES %d STATUS %s' % (number, rows[0].count('|'), classify(status) if len(fields) == 12 else 'UNREADABLE')


def check(key, data, edits=None, shas=None):
	edits = EDITS[key] if edits is None else edits
	base_sha, after_sha = (SHAS[key][1], SHAS[key][2]) if shas is None else shas
	out = ['KEY %s' % key]
	digest = hashlib.sha256(data).hexdigest()
	out.append('SHA256 %s' % digest)
	out.append('STATE %s' % ('BASE' if digest == base_sha else 'AFTER' if digest == after_sha else 'OTHER'))
	out.append(eol(data))
	text = data.decode('utf-8', errors='replace')
	for eid, old, new in edits:
		out.append('EDIT %s OLD=%d NEW=%d' % (eid, text.count(old), text.count(new)))
	if edits:
		if all(text.count(new) == 1 for _, _, new in edits):
			reverse = text
			for _, old, new in reversed(edits):
				reverse = reverse.replace(new, old)
			reverse_sha = hashlib.sha256(reverse.encode('utf-8')).hexdigest()
			out.append('REVERSE SHA256 %s BASE=%s' % (reverse_sha, 'yes' if reverse_sha == base_sha else 'no'))
		else:
			out.append('REVERSE UNAVAILABLE')
	if key == 'register':
		out.append(row_report(text, 158))
		out.append(row_report(text, 176))
	return out


def selftest(work):
	results = []

	def expect(label, condition):
		results.append(condition)
		print('CHECK %s %s' % (label, 'PASS' if condition else 'FAIL'))

	base = b'head\r\nkeep one\r\nold line\r\nkeep two\r\n'
	after = b'head\r\nkeep one\r\nnew line\r\nadded\r\nkeep two\r\n'
	edits = [('F1', 'old line', 'new line\r\nadded')]
	shas = (hashlib.sha256(base).hexdigest(), hashlib.sha256(after).hexdigest())
	paths = {}
	for name, data in (('fx-base.txt', base), ('fx-after.txt', after), ('fx-other.txt', after.replace(b'keep two', b'keep 2')), ('fx-lf.txt', after.replace(b'\r\n', b'\n'))):
		paths[name] = os.path.join(work, name)
		open(paths[name], 'wb').write(data)
	read = lambda name: open(paths[name], 'rb').read()
	out = check('fixture', read('fx-base.txt'), edits, shas)
	expect('base-state', 'STATE BASE' in out and 'EDIT F1 OLD=1 NEW=0' in out and 'REVERSE UNAVAILABLE' in out)
	out = check('fixture', read('fx-after.txt'), edits, shas)
	expect('after-state', 'STATE AFTER' in out and 'EDIT F1 OLD=0 NEW=1' in out and ('REVERSE SHA256 %s BASE=yes' % shas[0]) in out)
	out = check('fixture', read('fx-other.txt'), edits, shas)
	expect('other-must-fail', 'STATE OTHER' in out and any(line.startswith('REVERSE SHA256') and line.endswith('BASE=no') for line in out))
	out = check('fixture', read('fx-lf.txt'), edits, shas)
	expect('lf-must-fail', 'STATE OTHER' in out and 'EOL CRLF=0 LONECR=0 BARELF=5 BOM=0 FINAL=LF' in out and 'EDIT F1 OLD=0 NEW=0' in out)
	expect('eol-mixed', eol(b'a\r\nb\nc\rd') == 'EOL CRLF=1 LONECR=1 BARELF=1 BOM=0 FINAL=NONE')
	for cell, label in (
			(' **DELIBERATELY UNCHANGED** (x, 2026-12-22) -- **closed with no code change: done.** ', 'DELIBERATELY_UNCHANGED'),
			(' **done** (6b-vi, 2026-09-16). Floor reordering ... **[AMENDED x -- y.** deliberately unchanged **]** ', 'DONE'),
			(' **part done** (6b-iv) ', 'PART_DONE'),
			(' **open** -- filed ', 'OPEN'),
			(' ', 'EMPTY'),
			(' undone ', 'UNCLASSIFIED'),
			(' **doneness** ', 'UNCLASSIFIED')):
		expect('classify-%s' % label.lower(), classify(cell) == label)
	register = '| 158 | MASTER-158 | S5 | UIKIT | a | L | high | t | UIKIT-027 | **DELIBERATELY UNCHANGED** (x) |\r\n| 176 | MASTER-176 | S2 | UI | a | S | medium | t | s | **done** (y) |\r\n'
	expect('rows', row_report(register, 158) == 'ROW 158 PIPES 11 STATUS DELIBERATELY_UNCHANGED' and row_report(register, 176) == 'ROW 176 PIPES 11 STATUS DONE')
	broken = register.replace('(x) |', '(x) | extra |')
	expect('rows-pipe-must-fail', row_report(broken, 158) == 'ROW 158 PIPES 12 STATUS UNREADABLE')
	print('SELFTEST PASS=%d FAIL=%d' % (results.count(True), results.count(False)))


if len(sys.argv) == 3 and sys.argv[1] == 'selftest' and os.path.isdir(sys.argv[2]):
	selftest(sys.argv[2])
elif len(sys.argv) == 4 and sys.argv[1] == 'check' and sys.argv[2] in SHAS:
	for line in check(sys.argv[2], open(sys.argv[3], 'rb').read()):
		print(line)
else:
	sys.exit('usage: python -I fbr_check.py check <%s> <file> | selftest <work-dir>' % '|'.join(SHAS))
# END fbr_check.py
