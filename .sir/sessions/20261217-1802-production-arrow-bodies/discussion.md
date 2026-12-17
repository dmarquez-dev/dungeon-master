# production-arrow-bodies

Close backlog row 41 (`.sir/backlog.md:41`, filed by 20261216-1848-production-call-arguments and trimmed to its part (3) by 20261216-2320-call-argument-layout): put each one-line `=>` body in the five production projects on its own line, one tab deeper, as dotnet-format §7 requires (`../dm-conventions/backend/dotnet-format.md:290-317`), changing no token.

## Context

- Base: `main` at `3c7bbb3` (preflight fast-forwarded and printed this head). PR mode, `gh` ready; preflight found no `CLAUDE.md` or auto-memory line overriding the PR closeout.
- §7 reads "Everything after `=>` goes on a new line, indented one level", with three examples: a lambda in a chain (`.Where(user =>` / `user.IsActive)`), a multi-line lambda body, and expression-bodied members (`public string FullName =>` / `$"{FirstName} {LastName}";`) (`dotnet-format.md:292-316`).
- Production projects: `src/DungeonMaster.Domain`, `src/DungeonMaster.Application`, `src/DungeonMaster.Infrastructure`, `src/DungeonMaster.App.Core`, `src/DungeonMaster.App`, excluding `Migrations/` (and the untracked `obj/` and `bin/`).
- Sizing at `3c7bbb3`, by `git grep -c -E '=>[[:space:]]*[^[:space:]]' 3c7bbb3 -- 'src/DungeonMaster.Domain/*.cs' 'src/DungeonMaster.Application/*.cs' 'src/DungeonMaster.Infrastructure/*.cs' 'src/DungeonMaster.App.Core/*.cs' 'src/DungeonMaster.App/*.cs' ':!*/Migrations/*'` summed by project: 168 lines in 34 files (App 156 in 24, Application 4 in 4, App.Core 4 in 3, Domain 3 in 2, Infrastructure 1 in 1). This predicate is a sizing grep, not the census: it also matches switch arms, and it would match `=>` in comments and strings.
- A rough discuss-phase classifier (a scratch script, not kept; per the 20261210-0108 lesson its figures are not to be cited as the census) split the 168 into 75 switch-expression arms in 5 files, 41 `get =>` accessors, 37 lambdas, 12 expression-bodied members and 3 bodies whose line opens with `=>`. Its classes were never checked against a control. The spec census replaces every one of these figures.
- The three leading-`=>` bodies at `3c7bbb3`: `src/DungeonMaster.Application/Features/Dungeons/Queries/GetDungeonDetail/GetDungeonDetailQueryHandler.cs:17`, `.../GetDungeons/GetDungeonsQueryHandler.cs:17`, `.../GetFloorDetail/GetFloorDetailQueryHandler.cs:18`.
- Test projects, same grep over `src/DungeonMaster.Tests`, `src/DungeonMaster.App.Tests`, `src/DungeonMaster.App.UnitTests`, `src/DungeonMaster.App.UiTests`: 297 lines in 67 files (DungeonMaster.Tests 125 in 35, App.Tests 85 in 21, App.UnitTests 59 in 6, App.UiTests 28 in 5), switch arms included.

## Decisions

- D1 (Gate 1): Track Standard.
- D2 (Gate 1, escalation E1, reason `ambiguous`, answered "Keep on one line"): switch-expression arms are out of §7's reach and stay on one line. Route: Gate 3 carries a backlog row to amend dotnet-format §7 to say switch-expression arms stay on one line. The spec phase carries E1 into `state.json`'s `escalations` with its question, options and this answer, in the same write that carries the metrics block (escalationsRaised 1).
- D3: In scope is every `=>` in code whose body text sits on the `=>` line: expression-bodied members (methods, properties, operators), expression-bodied accessors (`get =>`, `set =>`, `init =>`), and lambdas, including lambdas that are call arguments or sit inside a chain. The text after `=>` moves to the next line, one tab deeper than the line that holds `=>`, as §7's examples show.
- D4: The three leading-`=>` bodies (Context) take `=>` up to the end of the line before it, so the body stays on its own line under §7's shape.
- D5: A `=>` inside a comment or a string literal is not code and is kept.
- D6: A statement that spans lines after the move takes the §5 blank line after it, as 20261216-2320-call-argument-layout applied.
- D7: Proof, per the row's check: a census instrument written at spec and proved by a fixture holding a line it must report and a line it must not (switch arm, comment, string included as must-not cases); the census prints nothing over the owned files except kept lines; each edited file with all whitespace removed is identical to base; the solution builds with 0 warnings; every test suite passes.
- D8: The four test projects are out of scope. Route: no backlog row holds them, so Gate 3 carries a row for them (297 lines in 67 files by the sizing grep at `3c7bbb3`).
- D9: Row 41 is removed at Gate 3 when the census prints only kept lines over the five production projects, or trimmed to what is kept.
- D10: Branch type `style`, branch `style/production-arrow-bodies`. Implementers and reviewers dispatch on opus, sir-git on haiku, handed the 72-column body wrap and each file's owning project.
