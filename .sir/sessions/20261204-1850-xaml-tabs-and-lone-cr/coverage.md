# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 27 XAML tab-indented per E1 (`census` `space_led=0 tab_led=3951 bad_form=0`) | T1 (c2, c6) | covered | met (T1 c2, c6 met, `reviews/T1.md`) |
| Only leading whitespace changed, widths kept (`sig` = base) | T1 (c5) | covered | met (T1 c5 met) |
| Byte-exact E1 conversion; BOM 12, CRLF 4483, final_nl 27 kept in working tree | T1 (c3, c4, c6) | covered | met (T1 c3, c4, c6 met) |
| 8 lone CR deleted, no other working-tree byte changed | T1 (c7, c8) | covered | met (T1 c7, c8 met) |
| Owned files written by byte-level script, no Write/Edit | T1 (c13) | covered | met (T1 c13 met) |
| Solution builds 0 warnings 0 errors | T1 (c9) | covered | met (T1 c9 met) |
| Tests 238 / 1048 / 150, 0 failed | T1 (c10, c11, c12) | covered | met (T1 c10, c11, c12 met) |
| T1's commit changes exactly the 28 owned paths | orchestrator | uncovered; orchestrator: `git diff --name-only eacfa74 <T1 commit>` lists exactly the 28 owned paths, recorded here | met: `git diff --name-only eacfa74 9a65bc7` (main checkout) prints 28 paths, and `diff --strip-trailing-cr` of its sorted output against manifest T1 `owns`, sorted, prints nothing (exit 0) |
| XAML commit diff changes only indented lines | orchestrator | uncovered; orchestrator: `git diff --numstat eacfa74 <T1 commit> -- 'src/*.xaml'` sums 3951 added / 3951 deleted, recorded here | met, Gate 2 prediction refuted: the Gate 2 command `git diff --numstat eacfa74 9a65bc7 -- 'src/*.xaml'` sums 4269 / 4269 over 27 files, because the default diff algorithm pairs 318 unchanged lines as deleted and re-added; `git diff --minimal --numstat` over the same range sums 3951 / 3951; in `git diff --minimal` every one of the 3951 deleted lines is space-led and every one of the 3951 added lines tab-led (a two-pair control fixture printed 1 of 2 each); `git diff -w --numstat` prints no file |
| `.dir-sdlc/backlog.md` committed as an LF blob (D1: accept) | orchestrator | uncovered; orchestrator (D2): `git ls-files --eol .dir-sdlc/backlog.md` reads `i/lf w/crlf` and `git diff --numstat eacfa74 <T1 commit> -- .dir-sdlc/backlog.md` predicted 525/525, recorded here | met, prediction confirmed: `git ls-files --eol .dir-sdlc/backlog.md` in the session worktree at `9a65bc7` reads `i/lf w/crlf attr/text=auto`; numstat prints `525 525`; the `9a65bc7` blob holds CR=0 LF=525 against CR=533 in the `eacfa74` blob (`git cat-file -p <ref>:.dir-sdlc/backlog.md \| tr -cd '\r' \| wc -c`) |
| Both `.sir/backlog.md` rows removed at Gate 3, nothing else changed but Gate 3's own carries | orchestrator | uncovered; orchestrator at Gate 3: `git diff --stat` and `git diff` on `.sir/backlog.md`, recorded in the report | applied after approval, then met: `git diff --stat -- .sir/backlog.md` in the main checkout prints `1 insertion(+), 2 deletions(-)`, and `git diff` shows the two removed rows (2026-09-16-core-domain-invariants lone CR, 20261112-0153-floor-name-tooltip XAML tabs) and Gate 3's one carried row (XAML indentation test), nothing else; CRLF 47 of 47 lines, lone CR 0 |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|

C1 declares no operations. Rules R1-R7 end `applied`: T1 and its reviewer each ran the extracted program (sha256 `2012f766...febc1b`, self-test 18 PASS, 0 FAIL) and its `census`, `sig`, `sha` and `backlog` modes, as `reviews/T1.md` criteria 1-8 record.
