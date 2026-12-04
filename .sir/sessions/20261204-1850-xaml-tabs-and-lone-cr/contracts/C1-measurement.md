# C1 — measurement instrument

Session `20261204-1850-xaml-tabs-and-lone-cr`. Consumed by T1 and by T1's reviewer.

This contract declares no operation. Everything in it is a **rule** whose Gate 3 end state is `applied`, evidenced by the runs T1's criteria quote (lessons.md:61): the program below is a scratch-only instrument, extracted by whoever runs it into their own scratch directory and never committed. No repository file calls it.

The program reads exactly the 27 tracked `.xaml` paths it lists (the output of `git ls-files 'src/*.xaml'` in the worktree at `eacfa74`) plus `.dir-sdlc/backlog.md`, by name, from a root passed as its first argument. It never globs, so the build copy a solution build writes at `src/DungeonMaster.App/obj/Debug/net10.0-windows10.0.19041.0/win-x64/Platforms/Windows/App.xaml` is outside its population (that file existed in the worktree at authoring: `find <worktree>/src -name '*.xaml' | grep -cE '/(obj|bin)/'` printed 1). Every figure it prints reads the **working-tree** bytes of the file it names, never a blob or the index.

## R1 — Extraction

Extract the program from this file (the main-checkout path `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261204-1850-xaml-tabs-and-lone-cr/contracts/C1-measurement.md`) with:

```
python -c "import sys;t=open(sys.argv[1],encoding='utf-8').read();a=t.index('# BEGIN'+' c1.py');b=t.index('# END'+' c1.py');open(sys.argv[2],'w',encoding='utf-8',newline='\n').write(t[a:b]+'# END'+' c1.py\n')" C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261204-1850-xaml-tabs-and-lone-cr/contracts/C1-measurement.md <your-scratch>/c1.py
```

The markers are written split in that command so it cannot match itself. Text mode reads CRLF and LF alike, so the extraction is the same whichever line endings this file carries on disk. Control: `sha256sum <your-scratch>/c1.py` must print `2012f76650d4e12fef12edbc62d81674794fe56773c8e6c40d1b7ed310febc1b`. Any other value means the extraction is broken and no figure the program prints counts.

## R2 — Self-test (instrument controls)

`python <your-scratch>/c1.py - selftest` must print 18 lines beginning `PASS`, 0 beginning `FAIL`, and a last line `SELFTEST OK` (measured at authoring: `grep -c '^PASS'` 18, `grep -c '^FAIL'` 0 over its saved output).

- **Must-pass controls:** the census counts on a fixture with a BOM, CRLF lines, a blank line, a whitespace-only line, a tab-led line and a mixed ` \t` line; the signature of a correctly E1-converted copy of that fixture equals the fixture's; the lone-CR census of `a\r\nb\rc\n` prints CR 2, CRLF 1, lone 1 (the fixture lessons.md:16 names).
- **Must-fail controls (each must print `differ` and PASS):** the signature changes when one converted line has the wrong width (9 spaces rendered as 3 tabs), when one content byte changes, when one CRLF becomes LF, and when the BOM is dropped; the sha256 changes on one disturbed byte and on one deleted byte (lessons.md:21).

## R3 — `census` mode (XAML indentation and line endings)

`python <your-scratch>/c1.py C:/dm-wt/20261204-1850-xaml-tabs-and-lone-cr census` prints one line per file and a `TOTAL` line. Definitions: a line is a `\n`-delimited span of the file after any leading UTF-8 BOM; a line is blank when, with one trailing `\r` removed, it holds only spaces and tabs (blank lines are not counted); `space_led` / `tab_led` count non-blank lines whose first byte is a space / a tab; `bad_form` counts non-blank lines whose leading whitespace is non-empty and is not zero or more tabs followed by zero to three spaces (the E1 shape); `CR`, `LF`, `CRLF` count bytes and pairs over the whole file; `lone` = CR − CRLF; `final_nl` is 1 when the file's last byte is LF.

Base, at `eacfa74` (measured at authoring):

```
TOTAL files=27 space_led=3951 tab_led=0 bad_form=3951 bom=12 CR=4483 LF=4483 CRLF=4483 lone=0 final_nl=27
```

Required after T1:

```
TOTAL files=27 space_led=0 tab_led=3951 bad_form=0 bom=12 CR=4483 LF=4483 CRLF=4483 lone=0 final_nl=27
```

Per file, base: `src/DungeonMaster.App/App.xaml` space_led=19 tab_led=0 bad_form=19 bom=1 CR=23 LF=23; `src/DungeonMaster.App/AppShell.xaml` space_led=11 tab_led=0 bad_form=11 bom=0 CR=17 LF=17; `src/DungeonMaster.App/Controls/AreaSidebarItem/AreaSidebarItem.xaml` space_led=143 tab_led=0 bad_form=143 bom=1 CR=159 LF=159; `src/DungeonMaster.App/Controls/DmCard/DmCard.xaml` space_led=74 tab_led=0 bad_form=74 bom=1 CR=82 LF=82; `src/DungeonMaster.App/Controls/DmConfirmPopup/DmConfirmPopup.xaml` space_led=64 tab_led=0 bad_form=64 bom=1 CR=72 LF=72; `src/DungeonMaster.App/Controls/DmDivider/DmDivider.xaml` space_led=40 tab_led=0 bad_form=40 bom=1 CR=49 LF=49; `src/DungeonMaster.App/Controls/DmFlagBanner/DmFlagBanner.xaml` space_led=31 tab_led=0 bad_form=31 bom=1 CR=38 LF=38; `src/DungeonMaster.App/Controls/DmInlineEditor/DmInlineEditor.xaml` space_led=80 tab_led=0 bad_form=80 bom=0 CR=87 LF=87; `src/DungeonMaster.App/Controls/DmPopup/DmPopup.xaml` space_led=54 tab_led=0 bad_form=54 bom=1 CR=63 LF=63; `src/DungeonMaster.App/Controls/DmSearchBar/DmSearchBar.xaml` space_led=70 tab_led=0 bad_form=70 bom=1 CR=77 LF=77; `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml` space_led=363 tab_led=0 bad_form=363 bom=1 CR=398 LF=398; `src/DungeonMaster.App/Controls/NotebookView/NotebookView.xaml` space_led=318 tab_led=0 bad_form=318 bom=0 CR=353 LF=353; `src/DungeonMaster.App/Platforms/Windows/App.xaml` space_led=20 tab_led=0 bad_form=20 bom=0 CR=26 LF=26; `src/DungeonMaster.App/Resources/Theme/Controls.Base.xaml` space_led=186 tab_led=0 bad_form=186 bom=0 CR=209 LF=209; `src/DungeonMaster.App/Resources/Theme/Controls.Parchment.xaml` space_led=32 tab_led=0 bad_form=32 bom=0 CR=43 LF=43; `src/DungeonMaster.App/Resources/Theme/Controls.Semantic.xaml` space_led=70 tab_led=0 bad_form=70 bom=0 CR=81 LF=81; `src/DungeonMaster.App/Resources/Theme/Controls.Tavern.xaml` space_led=40 tab_led=0 bad_form=40 bom=0 CR=50 LF=50; `src/DungeonMaster.App/Resources/Theme/Implicit.xaml` space_led=274 tab_led=0 bad_form=274 bom=0 CR=334 LF=334; `src/DungeonMaster.App/Resources/Theme/Tokens.xaml` space_led=610 tab_led=0 bad_form=610 bom=0 CR=727 LF=727; `src/DungeonMaster.App/Resources/Theme/Typography.xaml` space_led=65 tab_led=0 bad_form=65 bom=0 CR=80 LF=80; `src/DungeonMaster.App/Views/CreateDungeonPopup/CreateDungeonPopup.xaml` space_led=125 tab_led=0 bad_form=125 bom=1 CR=142 LF=142; `src/DungeonMaster.App/Views/DungeonDetailPage/ControlsPaletteView.xaml` space_led=193 tab_led=0 bad_form=193 bom=1 CR=202 LF=202; `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml` space_led=772 tab_led=0 bad_form=772 bom=0 CR=836 LF=836; `src/DungeonMaster.App/Views/DungeonDetailPage/ObjectPaletteView.xaml` space_led=50 tab_led=0 bad_form=50 bom=0 CR=58 LF=58; `src/DungeonMaster.App/Views/DungeonDetailPage/SecondaryPaletteView.xaml` space_led=51 tab_led=0 bad_form=51 bom=0 CR=58 LF=58; `src/DungeonMaster.App/Views/DungeonDetailPage/ToolTileView.xaml` space_led=32 tab_led=0 bad_form=32 bom=0 CR=37 LF=37; `src/DungeonMaster.App/Views/DungeonListPage/DungeonListPage.xaml` space_led=164 tab_led=0 bad_form=164 bom=1 CR=182 LF=182

The 12 files carrying a BOM (`bom=1`) at base: `src/DungeonMaster.App/App.xaml`, `src/DungeonMaster.App/Controls/AreaSidebarItem/AreaSidebarItem.xaml`, `src/DungeonMaster.App/Controls/DmCard/DmCard.xaml`, `src/DungeonMaster.App/Controls/DmConfirmPopup/DmConfirmPopup.xaml`, `src/DungeonMaster.App/Controls/DmDivider/DmDivider.xaml`, `src/DungeonMaster.App/Controls/DmFlagBanner/DmFlagBanner.xaml`, `src/DungeonMaster.App/Controls/DmPopup/DmPopup.xaml`, `src/DungeonMaster.App/Controls/DmSearchBar/DmSearchBar.xaml`, `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml`, `src/DungeonMaster.App/Views/CreateDungeonPopup/CreateDungeonPopup.xaml`, `src/DungeonMaster.App/Views/DungeonDetailPage/ControlsPaletteView.xaml`, `src/DungeonMaster.App/Views/DungeonListPage/DungeonListPage.xaml`.

## R4 — `sig` mode (only leading whitespace changed, and by E1's width)

`python <your-scratch>/c1.py C:/dm-wt/20261204-1850-xaml-tabs-and-lone-cr sig` prints, per file, the first 16 hex digits of a sha256 over: the file's BOM flag, then for each line the line's leading-whitespace **width** (space = 1, tab = 4) and every byte after the leading whitespace, the trailing `\r` included; blank lines contribute their raw bytes. E1 maps a width-`n` lead to `n // 4` tabs and `n % 4` spaces, width `4 * (n // 4) + n % 4 = n`, so a correct conversion leaves every value unchanged, and any change to a byte after the leading whitespace, to a line terminator, to the BOM, or to a line's indentation width changes it (R2's must-fail controls). The required values after T1 are the base values:

```
6c16842cca2298c3 src/DungeonMaster.App/App.xaml
2027ac524f143e14 src/DungeonMaster.App/AppShell.xaml
7c1806a5d134b180 src/DungeonMaster.App/Controls/AreaSidebarItem/AreaSidebarItem.xaml
22c53591c0adbab7 src/DungeonMaster.App/Controls/DmCard/DmCard.xaml
a9bef18d622525a8 src/DungeonMaster.App/Controls/DmConfirmPopup/DmConfirmPopup.xaml
5ca1b8f036da6ed1 src/DungeonMaster.App/Controls/DmDivider/DmDivider.xaml
4e739d73040e105e src/DungeonMaster.App/Controls/DmFlagBanner/DmFlagBanner.xaml
17b7dc7779cf7b9a src/DungeonMaster.App/Controls/DmInlineEditor/DmInlineEditor.xaml
12cbb93e655dc63c src/DungeonMaster.App/Controls/DmPopup/DmPopup.xaml
c6140e16d4f9c6a4 src/DungeonMaster.App/Controls/DmSearchBar/DmSearchBar.xaml
324c63c665b92085 src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml
5c80a9a64c70d3c2 src/DungeonMaster.App/Controls/NotebookView/NotebookView.xaml
ed01a6064ef31cde src/DungeonMaster.App/Platforms/Windows/App.xaml
a91f3b7c3ef16eaf src/DungeonMaster.App/Resources/Theme/Controls.Base.xaml
184b78e1f3b6c01e src/DungeonMaster.App/Resources/Theme/Controls.Parchment.xaml
a177745ff2fba01a src/DungeonMaster.App/Resources/Theme/Controls.Semantic.xaml
0f3022314b171a87 src/DungeonMaster.App/Resources/Theme/Controls.Tavern.xaml
d56c86cd4cc39cde src/DungeonMaster.App/Resources/Theme/Implicit.xaml
6095256323958e9a src/DungeonMaster.App/Resources/Theme/Tokens.xaml
32b27a1e4a76cd95 src/DungeonMaster.App/Resources/Theme/Typography.xaml
92dc900e54378924 src/DungeonMaster.App/Views/CreateDungeonPopup/CreateDungeonPopup.xaml
bde8248c0a94936a src/DungeonMaster.App/Views/DungeonDetailPage/ControlsPaletteView.xaml
19ddc42eb0998af6 src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml
a5857933ee0dab4c src/DungeonMaster.App/Views/DungeonDetailPage/ObjectPaletteView.xaml
1a29fed182f4fad9 src/DungeonMaster.App/Views/DungeonDetailPage/SecondaryPaletteView.xaml
1d61df849b95ed3c src/DungeonMaster.App/Views/DungeonDetailPage/ToolTileView.xaml
7795d1ca4a2171a9 src/DungeonMaster.App/Views/DungeonListPage/DungeonListPage.xaml
```

## R5 — `sha` mode (exact bytes)

`python <your-scratch>/c1.py C:/dm-wt/20261204-1850-xaml-tabs-and-lone-cr sha` prints the first 16 hex digits of each file's sha256 over its working-tree bytes. The **required** values were produced at authoring by applying E1 to each base file (a width-`n` lead becomes `n // 4` tabs then `n % 4` spaces; blank lines, BOM and CRLF untouched) and, for `.dir-sdlc/backlog.md`, by replacing each `\r\r\n` with `\r\n`; that expected tree was then checked a second way, by this program's `census` (TOTAL `space_led=0 tab_led=3951 bad_form=0`) and `sig` (all 27 identical to base) modes.

| file | base (eacfa74) | required after T1 |
|---|---|---|
| `src/DungeonMaster.App/App.xaml` | `5858b84a4dbbb60b` | `0f1d7422900dfef4` |
| `src/DungeonMaster.App/AppShell.xaml` | `2ac11346bba95e9f` | `6b9ba702431c086d` |
| `src/DungeonMaster.App/Controls/AreaSidebarItem/AreaSidebarItem.xaml` | `c85f6e9727e149b1` | `e7d0856ffc65be13` |
| `src/DungeonMaster.App/Controls/DmCard/DmCard.xaml` | `2e87fe58fb4fa130` | `775930fcf45ec0be` |
| `src/DungeonMaster.App/Controls/DmConfirmPopup/DmConfirmPopup.xaml` | `5a69e731d2cf1036` | `c7552edd2c3a9d89` |
| `src/DungeonMaster.App/Controls/DmDivider/DmDivider.xaml` | `0fe4136887228263` | `0a348d4e983efe3a` |
| `src/DungeonMaster.App/Controls/DmFlagBanner/DmFlagBanner.xaml` | `c993ee0a0b45982a` | `0c47dc741d0f0ecc` |
| `src/DungeonMaster.App/Controls/DmInlineEditor/DmInlineEditor.xaml` | `04f60d245325b1ea` | `3baa7cbfce2a31b0` |
| `src/DungeonMaster.App/Controls/DmPopup/DmPopup.xaml` | `705fb9c470600f21` | `bce4213019d68a5d` |
| `src/DungeonMaster.App/Controls/DmSearchBar/DmSearchBar.xaml` | `87a6c696585beaf5` | `150f2ca5a10923e2` |
| `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml` | `c08f94f8ed0159fe` | `72e7742049db8205` |
| `src/DungeonMaster.App/Controls/NotebookView/NotebookView.xaml` | `388aa1589bbffcde` | `f8e7069b00cac257` |
| `src/DungeonMaster.App/Platforms/Windows/App.xaml` | `8306c7cb1f81f17a` | `68e62d1de7429fde` |
| `src/DungeonMaster.App/Resources/Theme/Controls.Base.xaml` | `9068f8a0e6ba4660` | `93372ec8d281d250` |
| `src/DungeonMaster.App/Resources/Theme/Controls.Parchment.xaml` | `bc37906f18e7f78f` | `a01c70b15395ad73` |
| `src/DungeonMaster.App/Resources/Theme/Controls.Semantic.xaml` | `be6c5980431e88b6` | `f5c65c8783d5f380` |
| `src/DungeonMaster.App/Resources/Theme/Controls.Tavern.xaml` | `286629bc786436ec` | `2c3745b35dce665d` |
| `src/DungeonMaster.App/Resources/Theme/Implicit.xaml` | `ef482b30bccaa706` | `f9a8bfcbc735fed4` |
| `src/DungeonMaster.App/Resources/Theme/Tokens.xaml` | `6344021bd7db961b` | `abb37d0731a295cd` |
| `src/DungeonMaster.App/Resources/Theme/Typography.xaml` | `86a142eee3f6ebb0` | `ff7f03e826b40e85` |
| `src/DungeonMaster.App/Views/CreateDungeonPopup/CreateDungeonPopup.xaml` | `dec2048435e98405` | `c80f28e41f1cc263` |
| `src/DungeonMaster.App/Views/DungeonDetailPage/ControlsPaletteView.xaml` | `9dc392703477de4d` | `bb891bda2db14df9` |
| `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml` | `b2e01f60c36614f7` | `74045bb96e22ffa5` |
| `src/DungeonMaster.App/Views/DungeonDetailPage/ObjectPaletteView.xaml` | `f958b649d4020ab7` | `1889aaaf3f17127b` |
| `src/DungeonMaster.App/Views/DungeonDetailPage/SecondaryPaletteView.xaml` | `6447f3e1509b1701` | `3502f8ee07b6c443` |
| `src/DungeonMaster.App/Views/DungeonDetailPage/ToolTileView.xaml` | `d5c1bb9952219b86` | `ef343e3c5f87b3c2` |
| `src/DungeonMaster.App/Views/DungeonListPage/DungeonListPage.xaml` | `279e03a530524953` | `ef82279863f3db69` |
| `.dir-sdlc/backlog.md` | `1671046af6688b5e` | `c108e947109cf714` |

## R6 — `backlog` mode (lone-CR repair)

`python <your-scratch>/c1.py C:/dm-wt/20261204-1850-xaml-tabs-and-lone-cr backlog` prints the working-tree file's byte length, CR, LF, CRLF and lone-CR counts, the count of `\r\r\n` triples, and the LF-counted line numbers whose body (the line with one trailing `\r` removed) still holds a CR.

Base, at `eacfa74`:

```
.dir-sdlc/backlog.md bytes=204228 CR=533 LF=525 CRLF=525 lone=8 CRCRLF=8 lone_lines=[257, 258, 259, 260, 261, 262, 263, 264]
```

Required after T1:

```
.dir-sdlc/backlog.md bytes=204220 CR=525 LF=525 CRLF=525 lone=0 CRCRLF=0 lone_lines=[]
```

## R7 — Program

The program is the fenced text below, from its BEGIN marker line to its END marker line, both included. No other text in this file spells either marker contiguously, so R1's `index` finds these two.

```python
# BEGIN c1.py
import sys, hashlib, re

FILES = ['src/DungeonMaster.App/App.xaml', 'src/DungeonMaster.App/AppShell.xaml', 'src/DungeonMaster.App/Controls/AreaSidebarItem/AreaSidebarItem.xaml', 'src/DungeonMaster.App/Controls/DmCard/DmCard.xaml', 'src/DungeonMaster.App/Controls/DmConfirmPopup/DmConfirmPopup.xaml', 'src/DungeonMaster.App/Controls/DmDivider/DmDivider.xaml', 'src/DungeonMaster.App/Controls/DmFlagBanner/DmFlagBanner.xaml', 'src/DungeonMaster.App/Controls/DmInlineEditor/DmInlineEditor.xaml', 'src/DungeonMaster.App/Controls/DmPopup/DmPopup.xaml', 'src/DungeonMaster.App/Controls/DmSearchBar/DmSearchBar.xaml', 'src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml', 'src/DungeonMaster.App/Controls/NotebookView/NotebookView.xaml', 'src/DungeonMaster.App/Platforms/Windows/App.xaml', 'src/DungeonMaster.App/Resources/Theme/Controls.Base.xaml', 'src/DungeonMaster.App/Resources/Theme/Controls.Parchment.xaml', 'src/DungeonMaster.App/Resources/Theme/Controls.Semantic.xaml', 'src/DungeonMaster.App/Resources/Theme/Controls.Tavern.xaml', 'src/DungeonMaster.App/Resources/Theme/Implicit.xaml', 'src/DungeonMaster.App/Resources/Theme/Tokens.xaml', 'src/DungeonMaster.App/Resources/Theme/Typography.xaml', 'src/DungeonMaster.App/Views/CreateDungeonPopup/CreateDungeonPopup.xaml', 'src/DungeonMaster.App/Views/DungeonDetailPage/ControlsPaletteView.xaml', 'src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml', 'src/DungeonMaster.App/Views/DungeonDetailPage/ObjectPaletteView.xaml', 'src/DungeonMaster.App/Views/DungeonDetailPage/SecondaryPaletteView.xaml', 'src/DungeonMaster.App/Views/DungeonDetailPage/ToolTileView.xaml', 'src/DungeonMaster.App/Views/DungeonListPage/DungeonListPage.xaml']
BACKLOG = '.dir-sdlc/backlog.md'
BOM = b'\xef\xbb\xbf'


def split_lines(b):
    body = b[3:] if b.startswith(BOM) else b
    return body.split(b'\n')


def is_blank(line):
    return line.rstrip(b'\r').strip(b' \t') == b''


def lead(line):
    m = re.match(rb'[ \t]*', line)
    return m.group(0), line[m.end():]


def census_bytes(b):
    sp = tb = bad = 0
    for ln in split_lines(b):
        if is_blank(ln):
            continue
        ws, _ = lead(ln)
        if ln[:1] == b' ':
            sp += 1
        elif ln[:1] == b'\t':
            tb += 1
        if ws and not re.fullmatch(rb'\t* {0,3}', ws):
            bad += 1
    cr = b.count(b'\r')
    lf = b.count(b'\n')
    crlf = b.count(b'\r\n')
    return dict(space_led=sp, tab_led=tb, bad_form=bad, bom=int(b.startswith(BOM)),
                CR=cr, LF=lf, CRLF=crlf, lone=cr - crlf, final_nl=int(b.endswith(b'\n')))


def sig_bytes(b):
    h = hashlib.sha256(b'BOM' if b.startswith(BOM) else b'NOBOM')
    for ln in split_lines(b):
        if is_blank(ln):
            h.update(b'B:' + ln + b'\n')
            continue
        ws, rest = lead(ln)
        w = sum(4 if c == 9 else 1 for c in ws)
        h.update(str(w).encode() + b':' + rest + b'\n')
    return h.hexdigest()[:16]


def fmt(d):
    return ' '.join(f'{k}={v}' for k, v in d.items())


def run(root, mode):
    if mode == 'census':
        tot = dict(space_led=0, tab_led=0, bad_form=0, bom=0, CR=0, LF=0, CRLF=0, lone=0, final_nl=0)
        for p in FILES:
            d = census_bytes(open(f'{root}/{p}', 'rb').read())
            print(p, fmt(d))
            for k in tot:
                tot[k] += d[k]
        print('TOTAL files=27', fmt(tot))
    elif mode == 'sig':
        for p in FILES:
            print(sig_bytes(open(f'{root}/{p}', 'rb').read()), p)
    elif mode == 'sha':
        for p in FILES + [BACKLOG]:
            print(hashlib.sha256(open(f'{root}/{p}', 'rb').read()).hexdigest()[:16], p)
    elif mode == 'backlog':
        b = open(f'{root}/{BACKLOG}', 'rb').read()
        lone_lines = []
        for i, ln in enumerate(b.split(b'\n'), 1):
            body = ln[:-1] if ln.endswith(b'\r') else ln
            if b'\r' in body:
                lone_lines.append(i)
        print(BACKLOG, 'bytes=%d' % len(b), 'CR=%d LF=%d CRLF=%d lone=%d' % (
            b.count(b'\r'), b.count(b'\n'), b.count(b'\r\n'), b.count(b'\r') - b.count(b'\r\n')),
            'CRCRLF=%d' % b.count(b'\r\r\n'), 'lone_lines=%s' % lone_lines)
    elif mode == 'selftest':
        ok = True
        def check(name, got, want, must):
            nonlocal ok
            hit = (got == want)
            res = 'PASS' if hit == must else 'FAIL'
            ok &= hit == must
            print(res, name, 'got', got, '(must %s %r)' % ('equal' if must else 'differ from', want))
        f = b'\xef\xbb\xbf<a>\r\n    <b/>\r\n         x="1"\r\n\r\n  \r\n\t\t <c/>\r\n \t<d/>\r\n'
        d = census_bytes(f)
        check('census space_led', d['space_led'], 3, True)
        check('census tab_led', d['tab_led'], 1, True)
        check('census bad_form', d['bad_form'], 3, True)
        check('census lone', d['lone'], 0, True)
        e1 = b'\xef\xbb\xbf<a>\r\n\t<b/>\r\n\t\t x="1"\r\n\r\n  \r\n\t\t <c/>\r\n \t<d/>\r\n'
        d1 = census_bytes(e1)
        check('census E1 fixture space_led', d1['space_led'], 1, True)
        check('census E1 fixture tab_led', d1['tab_led'], 3, True)
        check('census E1 fixture bad_form', d1['bad_form'], 1, True)
        check('census tab-then-4-spaces is bad_form', census_bytes(b'\t    x\r\n')['bad_form'], 1, True)
        check('sig E1-converted fixture equals base', sig_bytes(e1), sig_bytes(f), True)
        bad1 = e1.replace(b'\t\t x', b'\t\t\tx')
        check('sig wrong width (9 -> 12) differs', sig_bytes(bad1), sig_bytes(f), False)
        bad2 = e1.replace(b'x="1"', b'x="2"')
        check('sig content byte changed differs', sig_bytes(bad2), sig_bytes(f), False)
        bad3 = e1.replace(b'<b/>\r\n', b'<b/>\n')
        check('sig CRLF->LF on one line differs', sig_bytes(bad3), sig_bytes(f), False)
        bad4 = e1[3:]
        check('sig BOM dropped differs', sig_bytes(bad4), sig_bytes(f), False)
        g = b'a\r\nb\rc\n'
        check('lone-CR fixture CR', g.count(b'\r'), 2, True)
        check('lone-CR fixture CRLF', g.count(b'\r\n'), 1, True)
        check('lone-CR fixture lone', g.count(b'\r') - g.count(b'\r\n'), 1, True)
        h0 = hashlib.sha256(g).hexdigest()[:16]
        check('sha one disturbed byte differs', hashlib.sha256(b'a\r\nb\rd\n').hexdigest()[:16], h0, False)
        check('sha one deleted byte differs', hashlib.sha256(b'a\r\nbc\n').hexdigest()[:16], h0, False)
        print('SELFTEST', 'OK' if ok else 'BROKEN')


if __name__ == '__main__':
    run(sys.argv[1], sys.argv[2])
# END c1.py
```
