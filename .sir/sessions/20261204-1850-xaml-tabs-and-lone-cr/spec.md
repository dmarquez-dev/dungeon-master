# xaml-tabs-and-lone-cr

Tab-indent the 27 tracked `src` XAML files to match `.editorconfig`, and delete the 8 lone CR bytes in `.dir-sdlc/backlog.md`, closing the two remaining Build-section encoding rows of `.sir/backlog.md`.

## Context

- Base `main` at `eacfa74`. `.editorconfig:38-39` sets `[*.xaml]` `indent_style = tab`, yet all 27 files from `git ls-files 'src/*.xaml'` are space-indented: 3951 space-led lines, 0 tab-led, 0 mixed (C1 `census`). Nothing enforces indentation on XAML.
- 1195 of those lines have a leading width that is not a multiple of 4 (attribute runs aligned under an element name, comment continuations). Gate 1's E1 settled how they convert: `n` spaces become `n // 4` tabs then `n % 4` spaces.
- Of the 3951 indented lines, 1176 start inside a tag between attributes, 1283 between elements and 1492 inside comments. None starts inside an attribute value, element text or CDATA, and no file uses `xml:space` (tokenizer census, run by both the orchestrator and the architect, with a control fixture). So the converted whitespace never reaches a rendered string.
- `.dir-sdlc/backlog.md` holds 8 lone CR bytes, one `\r\r\n` on each of lines 257-264 (C1 `backlog`). Because of them git classifies the file as binary (`git ls-files --eol`: `i/-text w/-text`), so its blob stores CRLF verbatim. Every other tracked text file is `i/lf w/crlf` under `* text=auto` and `core.autocrlf=true`.
- Rows closed at Gate 3: in `.sir/backlog.md`, 20261112-0153-floor-name-tooltip's XAML tab row and 2026-09-16-core-domain-invariants's lone-CR row.

## Definition of done

- [ ] The 27 tracked `src` XAML files are tab-indented per E1: C1 `census` TOTAL reads `space_led=0 tab_led=3951 bad_form=0` on the working-tree files.
- [ ] Only leading whitespace changed in those files, and every line kept its indentation width: C1 `sig` prints its base value for all 27.
- [ ] Each XAML file is byte-exactly its E1 conversion, with BOM (12 files), CRLF terminators (4483) and final newlines (27) kept in the working tree: C1 `sha` equals R5's required column, and `census` TOTAL reads `bom=12 CR=4483 LF=4483 CRLF=4483 lone=0 final_nl=27`.
- [ ] The 8 lone CR bytes in `.dir-sdlc/backlog.md` are deleted and no other working-tree byte changes: C1 `backlog` reads `bytes=204220 CR=525 LF=525 CRLF=525 lone=0`, and C1 `sha` reads `c108e947109cf714`.
- [ ] Every owned file is written by a byte-level script, never by the Write or Edit tool.
- [ ] `dotnet build src/DungeonMaster.sln` ends `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`.
- [ ] `dotnet test src/DungeonMaster.sln --no-build` passes 238 (App.UnitTests), 1048 (DungeonMaster.Tests) and 150 (App.Tests), 0 failed.
- [ ] T1's commit changes exactly the 28 owned paths and nothing else.
- [ ] The XAML commit diff changes only indented lines: `git diff --numstat eacfa74 <T1 commit> -- 'src/*.xaml'` sums to 3951 added and 3951 deleted.
- [ ] `.dir-sdlc/backlog.md` is committed as an LF blob (Gate 2 D1): `git ls-files --eol .dir-sdlc/backlog.md` reads `i/lf w/crlf`, and `git diff --numstat eacfa74 <T1 commit> -- .dir-sdlc/backlog.md` shows the whole file rewritten (predicted 525 added, 525 deleted). No `.gitattributes` change.
- [ ] At Gate 3 both rows are removed from `.sir/backlog.md`. They are named by session and subject, and nothing else in the file changes apart from what Gate 3 itself carries in.

## Scope

T1 changes the 27 XAML files and `.dir-sdlc/backlog.md`, all by script. The orchestrator owns the git evidence (commit file list, diff, blob line-ending state) and the Gate 3 backlog edit.

### Not in scope

- Reformatting any XAML beyond leading whitespace, such as reflowing attribute runs (E1 option 2) or touching trailing whitespace. This is deferred work, not a ban. C1 `sig` measures it.
- Adding indentation enforcement for XAML, whether an analyzer, a `dotnet format` rule or a CI check. This is deferred work.
- Updating `.sir/lessons.md:21`, which says `.dir-sdlc/backlog.md` holds 8 lone CR. It goes stale with this change and is left to a tend.
- Generated XAML under `obj/` and `bin/`. The build writes `src/DungeonMaster.App/obj/.../Platforms/Windows/App.xaml`. It is not tracked, and C1 reads files by name, so it is outside the population.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| How do alignment-indented lines convert? | `n` spaces become `n // 4` tabs then `n % 4` spaces. Nothing after the lead changes. | user (E1, Gate 1) | `state.json` E1 |
| Can whitespace in converted lines reach a rendered string? | No: 0 of 3951 indented lines start inside an attribute value, text content or CDATA, and no file uses `xml:space`. No human check is needed. | 1 repo | tokenizer census with control fixture, run independently by the orchestrator and the architect |
| Which XAML population? | The 27 paths `git ls-files 'src/*.xaml'` prints at `eacfa74`, read by name. The build copy under `obj/` is excluded. | 1 repo | C1 preamble. The architect diffed `find` outside `obj`/`bin` against the tracked list: same set |
| Does every indented line keep a tab after conversion? | Yes: every leading width is between 4 and 48 | 1 repo | orchestrator width census over the 27 files |
| What does git commit for `.dir-sdlc/backlog.md` once its lone CRs are gone? | Git reclassifies it as text, stores an LF blob (`i/lf w/crlf`), and the commit diff rewrites every line, although the working-tree change is 8 bytes | 1 repo | throwaway repo with `autocrlf=true`, `* text=auto`: `i/-text` → `i/lf`, numstat 4/4 on a 4-line fixture |
| Agent and task count | One task, `sir-frontend-engineer` on opus | user (Gate 1 default) + 3 judgment | discussion.md Decisions |
| Can the toolchain build concurrently? | No: one worktree shares `obj/`/`bin/`, and a running App locks `bin`. With one task there is nothing to order. | 1 repo | lessons.md:29, :42 |
| Injected defects | None. Red steps are C1 runs at startRef, and the must-fail controls run on C1's built-in fixtures | 3 judgment | C1 R2 |
| Hash width | The first 16 hex digits of sha256 | 3 judgment | 28 distinct files |

## Contracts

- [`contracts/C1-measurement.md`](contracts/C1-measurement.md): the measurement instrument (rules R1-R7; extraction, self-test, `census`, `sig`, `sha`, `backlog`), with base and required values. It declares no operations. Every rule's end state is `applied`.

## Open questions

None. Gate 2 resolved D1: accept the LF blob. It also resolved D2: the orchestrator fills the four git rows.
