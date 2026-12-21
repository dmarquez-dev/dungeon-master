# C4 — Join the 13 switch-expression arms whose value is one line onto their `=>` line

Session `20261218-2243-startup-and-conventions-batch`. Frozen at Gate 2. Owner: T7. Worktree
`C:/dm-wt/20261218-2243-startup-and-conventions-batch`, base `60472ab`; paths below are relative to it.

## 0. Why

Gate 2 D1 answered: if the wrapped arms are single lines, the rule form and unwrap them now; if they are
multi-line, a permission under which both layouts conform. Measured per arm at `60472ab` (the orchestrator's
span count: the lines after the `=>` line that are indented deeper than the arm line): of the 31 wrapped arms,
**13** have a value that is one line and **18** have a value spanning several lines. Applied arm by arm:
dotnet-format section 7 states that an arm whose value fits on one line keeps it on the `=>` line, and that an
arm whose value spans several lines may start it on the next line, one tab deeper (C2 section 4). This task joins
the 13.

## 1. The 13 arms (line numbers at `60472ab`)

| File | Arm lines |
|---|---|
| `src/DungeonMaster.App.UnitTests/ViewModels/FloorScopedRefreshTests.cs` | 344, 413, 415, 421 |
| `src/DungeonMaster.App/Views/DungeonDetailPage/DrawSessionResultGuard.cs` | 26, 28, 30 |
| `src/DungeonMaster.Application/Common/Handlers/MutationOutcomeExtensions.cs` | 63 |
| `src/DungeonMaster.Application/Common/Results/ResultMessage.cs` | 60, 62, 64, 66, 68 |

Each listed line ends in `=>`; the next line holds the whole value, one tab deeper, and the line after it is at
the arm's depth or shallower.

## 2. The transformation, in bytes

For each listed arm: the arm line's terminating CR is dropped, one space (0x20) is appended, the value line's
leading TABs are removed and the rest of it (its CR included) is appended, and the value line is deleted. Nothing
else in the four files changes. Joining is done from the bottom of each file up, so the listed numbers stay valid.

Example, `ResultMessage.cs:60-61` at `60472ab` (`^I` one TAB):

```
^I^I^IResults.ErrorCategory.NotFound =>
^I^I^I^Ierror,
```

becomes the single line

```
^I^I^IResults.ErrorCategory.NotFound => error,
```

## 3. Predicted bytes (measured on a copy of the four files with exactly section 2 applied)

| File | sha256 after | `eol.py` after (CRLF at `60472ab`) |
|---|---|---|
| `FloorScopedRefreshTests.cs` | `9ba330c85341460d219cd0ff4cce061f23a036e02816ae5092bfd68985a83fa5` | `CRLF=535 LONECR=0 BARELF=0 BOM=0 FINAL=CRLF` (539) |
| `DrawSessionResultGuard.cs` | `bb584838dcb1cc155787d18abe2c88cc7d98e5610bca2ac67a6c20ed05997306` | `CRLF=40 LONECR=0 BARELF=0 BOM=0 FINAL=CRLF` (43) |
| `MutationOutcomeExtensions.cs` | `8471542d6b4bc405ddb9e5dd5b701a401e83277a3dce31f93194dfc3c8ca1417` | `CRLF=83 LONECR=0 BARELF=0 BOM=0 FINAL=CRLF` (84) |
| `ResultMessage.cs` | `461d067fdb12300eb8a61b09bc27c61fe5fda0c2df2a1f82b73b3cde64d83cc4` | `CRLF=79 LONECR=0 BARELF=0 BOM=0 FINAL=CRLF` (84) |

The arm census over the 13 files of `arms-files.txt` on that copy is `arms-expected-post.txt` (150 lines), ending
`TOTAL FILES=13 ARMS=149 INLINE=131 LEAD=0 WRAPPED=18`. Over the worktree at `60472ab` the same census differs
from it on 62 `diff` lines (`... | diff --strip-trailing-cr - arms-expected-post.txt | grep -c -e '^[<>]'`).

No test names these files, and neither dotnet-format nor `.editorconfig` sets a line length
(`grep -n -E -e 'max_line_length|[Ll]ine length|characters'` over both prints only an unrelated code sample).
