# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 1. New DispatcherTimer recorder fact: grows by one, exact type and marker, host still serves Invoke, 3 green runs | T1 (C1-C8) | covered | met (T1 C1-C8 met, `reviews/T1.md`) |
| 2. Enqueue deletion turns the fact red with the host up, sha256 restored | T1 (C9) | covered | met (T1 C9 met, injected defect, `reviews/T1.md`) |
| 3. Solution build 0/0; suite 150/217/1047 with no crash; Chevron count facts pass | T1 (C18-C20), T2 (C10-C11) | covered | met (T1 C18-C20 and T2 C10-C11 met, reviewer-run) |
| 4. Fixture remark: nothing raised on 2026-09-01; mask load-bearing; DispatcherQueue raises fail-fast; names the new fact; no other fixture line changes | T1 (C10-C15) | covered | met (T1 C10-C15 met, `reviews/T1.md`) |
| 5. Type-and-message fact: wording only, no healthy-state, survives-only-because or cannot-pass claims; says why no non-empty guard | T2 (C1-C7) | covered | met (T2 C1-C7 met, `reviews/T2.md`) |
| 6. No `.sir/` or `.dir-sdlc/` path in added source | T1 (C16), T2 (C8) | covered | met (T1 C16 and T2 C8 met) |
| 7. Backlog row filed by 2026-09-01-teardown-and-lifetime ("Show by a test that `MauiHostFixture.HandledExceptions` ...") removed at Gate 3 | orchestrator | uncovered: orchestrator's, decided at Gate 2 (D1: orchestrator at Gate 3; no task edits `.sir/backlog.md`). Evidence at Gate 3: T1's verdicts on C1, C4-C6 and C9 in `reviews/T1.md` (the row's own check), then the removal shown by `grep -c "Show by a test that .MauiHostFixture.HandledExceptions" .sir/backlog.md` printing 0 (1 at `3719f6f`) | met (orchestrator's row, applied after approval; T1 C1, C4-C6 and C9 met; after the Gate 3 backlog edit `grep -c "Show by a test that .MauiHostFixture.HandledExceptions" .sir/backlog.md` prints 0, against 1 at `3719f6f`) |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
