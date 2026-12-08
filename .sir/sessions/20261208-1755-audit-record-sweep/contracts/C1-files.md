# C1 data -- every file the census and the BP repairs may write, as measured at e637d34

Read from the worktree `C:/dm-wt/20261208-1755-audit-record-sweep` at `e637d34` (worktree bytes, not git blobs).
The sha256 of each file is in `C1-base.sha256` beside this file, in `sha256sum -c` format with absolute
worktree paths. Columns: evidence ids (`C1-citation-evidence.json`); citing lines / occurrences; CR / LF /
CRLF / lone CR / lines; whether the file ends with CRLF; whether it starts with a UTF-8 BOM.
Totals: 68 citing files, 178 citing lines, 179 occurrences; two further rows (`00-master-index.md`,
`02-infrastructure.md`) cite nothing and are listed as must-stay-unchanged controls.

| file | evidence ids | lines / occurrences | CR / LF / CRLF / lone CR / lines | ends CRLF | BOM |
| --- | --- | --- | --- | --- | --- |
| `.dir-sdlc/sessions/2026-08-24-async-disposal-and-threading-discipline/reviews/T7.md` | C001 | 1 / 1 | 90 / 90 / 90 / 0 / 90 | yes | no |
| `.dir-sdlc/sessions/2026-08-26-settle-the-app-boundaries/reviews/T2.md` | C002-C004 | 3 / 3 | 89 / 89 / 89 / 0 / 89 | yes | no |
| `.dir-sdlc/sessions/2026-08-27-give-the-editor-a-seam/HANDOFF-5c.md` | C005 | 1 / 1 | 202 / 202 / 202 / 0 / 202 | yes | no |
| `.dir-sdlc/sessions/2026-08-27-give-the-editor-a-seam/log.md` | C006 | 1 / 1 | 108 / 108 / 108 / 0 / 108 | yes | no |
| `.dir-sdlc/sessions/2026-08-27-give-the-editor-a-seam/spec.md` | C007 | 1 / 1 | 129 / 129 / 129 / 0 / 129 | yes | no |
| `.dir-sdlc/sessions/2026-08-28-the-control-kit/HANDOFF-session-6.md` | C008 | 1 / 1 | 128 / 128 / 128 / 0 / 128 | yes | no |
| `.dir-sdlc/sessions/2026-08-28-the-control-kit/contracts/audit-status-vocabulary.md` | C009 | 1 / 1 | 125 / 125 / 125 / 0 / 125 | yes | no |
| `.dir-sdlc/sessions/2026-08-28-the-control-kit/contracts/dm-card-trailing-content.md` | C010-C012 | 3 / 3 | 97 / 97 / 97 / 0 / 97 | yes | no |
| `.dir-sdlc/sessions/2026-08-28-the-control-kit/manifest.json` | C013-C015 | 3 / 3 | 316 / 316 / 316 / 0 / 317 | no | no |
| `.dir-sdlc/sessions/2026-08-28-the-control-kit/reviews/T2.md` | C016-C017 | 2 / 2 | 72 / 72 / 72 / 0 / 72 | yes | no |
| `.dir-sdlc/sessions/2026-08-28-the-control-kit/reviews/T9.md` | C018-C020 | 3 / 3 | 66 / 66 / 66 / 0 / 66 | yes | no |
| `.dir-sdlc/sessions/2026-08-28-the-control-kit/spec.md` | C021 | 1 / 1 | 80 / 80 / 80 / 0 / 80 | yes | no |
| `.dir-sdlc/sessions/2026-08-28-the-control-kit/state.json` | C022-C023 | 2 / 2 | 302 / 302 / 302 / 0 / 303 | no | no |
| `.dir-sdlc/sessions/2026-09-11-make-the-floor-sidebar-operable/contracts/audit-record-allocation.md` | C024-C031 | 8 / 8 | 116 / 116 / 116 / 0 / 116 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-make-the-floor-sidebar-operable/contracts/floor-card-header-footprint.md` | C032-C033 | 2 / 2 | 126 / 126 / 126 / 0 / 126 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-make-the-floor-sidebar-operable/log.md` | C034-C035 | 2 / 2 | 60 / 60 / 60 / 0 / 60 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-make-the-floor-sidebar-operable/manifest.json` | C036-C039 | 3 / 4 | 178 / 178 / 178 / 0 / 178 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-make-the-floor-sidebar-operable/measurement.md` | C040-C048 | 9 / 9 | 336 / 336 / 336 / 0 / 336 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-make-the-floor-sidebar-operable/observations/T2-keyboard.md` | C049 | 1 / 1 | 81 / 81 / 81 / 0 / 81 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-make-the-floor-sidebar-operable/reviews/T2.md` | C050 | 1 / 1 | 58 / 58 / 58 / 0 / 58 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-measure-then-close-the-test-gaps/contracts/closure-evidence.md` | C051 | 1 / 1 | 97 / 97 / 97 / 0 / 97 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-measure-then-close-the-test-gaps/contracts/new-entries.md` | C052 | 1 / 1 | 102 / 102 / 102 / 0 / 102 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-measure-then-close-the-test-gaps/log.md` | C053 | 1 / 1 | 33 / 33 / 33 / 0 / 33 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-measure-then-close-the-test-gaps/manifest.json` | C054 | 1 / 1 | 137 / 137 / 137 / 0 / 137 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-measure-then-close-the-test-gaps/measurement.md` | C055 | 1 / 1 | 178 / 178 / 178 / 0 / 178 | yes | no |
| `.dir-sdlc/sessions/2026-09-11-measure-then-close-the-test-gaps/spec.md` | C056 | 1 / 1 | 126 / 126 / 126 / 0 / 126 | yes | no |
| `.dir-sdlc/sessions/2026-09-14-pluralise-entity-namespaces/manifest.json` | C057 | 1 / 1 | 180 / 180 / 180 / 0 / 180 | yes | no |
| `.dir-sdlc/sessions/2026-09-14-pluralise-entity-namespaces/reviews/T1.md` | C058 | 1 / 1 | 48 / 48 / 48 / 0 / 48 | yes | no |
| `.dir-sdlc/sessions/2026-09-14-pluralise-entity-namespaces/reviews/T7.md` | C059 | 1 / 1 | 50 / 50 / 50 / 0 / 50 | yes | no |
| `.dir-sdlc/sessions/2026-09-14-pluralise-entity-namespaces/spec.md` | C060 | 1 / 1 | 71 / 71 / 71 / 0 / 71 | yes | no |
| `.dir-sdlc/sessions/2026-09-16-core-domain-invariants/measurement.md` | C061-C062 | 2 / 2 | 181 / 181 / 181 / 0 / 181 | yes | no |
| `.dir-sdlc/sessions/2026-09-16-floor-sidebar-keyboard-route/contracts/C3-master-098-closure-evidence.md` | C063 | 1 / 1 | 143 / 143 / 143 / 0 / 143 | yes | no |
| `.dir-sdlc/sessions/2026-09-16-floor-sidebar-keyboard-route/measurement.md` | C064-C065 | 2 / 2 | 204 / 204 / 204 / 0 / 204 | yes | no |
| `.dir-sdlc/sessions/2026-09-16-floor-sidebar-keyboard-route/state.json` | C066 | 1 / 1 | 87 / 87 / 87 / 0 / 87 | yes | no |
| `.dir-sdlc/sessions/2026-09-17-core-type-identity/coverage.md` | C067 | 1 / 1 | 99 / 99 / 99 / 0 / 99 | yes | no |
| `.dir-sdlc/sessions/2026-09-17-core-type-identity/measurement.md` | C068 | 1 / 1 | 191 / 191 / 191 / 0 / 191 | yes | no |
| `.dir-sdlc/sessions/2026-09-17-core-type-identity/spec.md` | C069-C070 | 2 / 2 | 106 / 106 / 106 / 0 / 106 | yes | no |
| `.dir-sdlc/sessions/2026-09-18-drawsessionresult-none-rejection/manifest.json` | C071 | 1 / 1 | 54 / 54 / 54 / 0 / 54 | yes | no |
| `.dir-sdlc/sessions/2026-09-18-drawsessionresult-none-rejection/measurement.md` | C072 | 1 / 1 | 184 / 184 / 184 / 0 / 184 | yes | no |
| `.dir-sdlc/sessions/2026-09-18-result-value-nullability/measurement.md` | C073 | 1 / 1 | 168 / 168 / 168 / 0 / 168 | yes | no |
| `.dir-sdlc/sessions/2026-09-18-result-value-nullability/spec.md` | C074 | 1 / 1 | 112 / 112 / 112 / 0 / 112 | yes | no |
| `.dir-sdlc/sessions/2026-09-29-dungeon-facade-lookup-extraction/log.md` | C075 | 1 / 1 | 186 / 186 / 186 / 0 / 186 | yes | no |
| `.dir-sdlc/sessions/2026-09-29-dungeon-facade-lookup-extraction/manifest.json` | C076 | 1 / 1 | 88 / 88 / 88 / 0 / 88 | yes | no |
| `.dir-sdlc/sessions/2026-09-29-dungeon-facade-lookup-extraction/measurement.md` | C077 | 1 / 1 | 438 / 438 / 438 / 0 / 438 | yes | no |
| `.dir-sdlc/sessions/2026-09-29-dungeon-facade-lookup-extraction/reviews/T3.md` | C078-C079 | 2 / 2 | 201 / 201 / 201 / 0 / 201 | yes | no |
| `.dir-sdlc/sessions/2026-09-29-dungeon-facade-lookup-extraction/spec.md` | C080-C082 | 3 / 3 | 156 / 156 / 156 / 0 / 156 | yes | no |
| `.dir-sdlc/sessions/2026-09-29-scaleless-overload-removal/coverage.md` | C083 | 1 / 1 | 87 / 87 / 87 / 0 / 87 | yes | no |
| `.dir-sdlc/sessions/2026-09-29-scaleless-overload-removal/reviews/T3.md` | C084-C086 | 3 / 3 | 207 / 207 / 207 / 0 / 207 | yes | no |
| `.dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard/BRIEF-session-6b-xvi.md` | C087 | 1 / 1 | 120 / 120 / 120 / 0 / 120 | yes | no |
| `.dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard/manifest.json` | C088 | 1 / 1 | 155 / 155 / 155 / 0 / 155 | yes | no |
| `.dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard/measurement.md` | C089 | 1 / 1 | 301 / 301 / 301 / 0 / 301 | yes | no |
| `.dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard/reviews/T5.md` | C090-C092 | 3 / 3 | 136 / 136 / 136 / 0 / 136 | yes | no |
| `.dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard/spec.md` | C093 | 1 / 1 | 108 / 108 / 108 / 0 / 108 | yes | no |
| `.dir-sdlc/sessions/2026-10-09-core-layer-batch/manifest.json` | C094-C103 | 10 / 10 | 202 / 202 / 202 / 0 / 202 | yes | no |
| `.dir-sdlc/sessions/2026-10-09-core-layer-batch/reviews/T3.md` | C104 | 1 / 1 | 106 / 106 / 106 / 0 / 106 | yes | no |
| `.dir-sdlc/sessions/2026-10-09-core-layer-batch/reviews/T6.md` | C105 | 1 / 1 | 147 / 147 / 147 / 0 / 147 | yes | no |
| `.dir-sdlc/sessions/2026-10-09-uikit-layer-batch/reviews/T9.md` | C106-C107 | 2 / 2 | 85 / 85 / 85 / 0 / 85 | yes | no |
| `.dir-sdlc/sessions/2026-10-12-ui-layer-batch/manifest.json` | C108-C116 | 9 / 9 | 221 / 221 / 221 / 0 / 221 | yes | no |
| `.dir-sdlc/sessions/2026-10-16-infra-layer-batch/BRIEF-session-6b-xxi.md` | C117 | 1 / 1 | 314 / 314 / 314 / 0 / 314 | yes | no |
| `.dir-sdlc/sessions/2026-10-16-infra-layer-batch/log.md` | C118-C119 | 2 / 2 | 52 / 52 / 52 / 0 / 52 | yes | no |
| `.dir-sdlc/sessions/2026-10-16-infra-layer-batch/manifest.json` | C120 | 1 / 1 | 179 / 179 / 179 / 0 / 179 | yes | no |
| `.dir-sdlc/sessions/2026-10-16-infra-layer-batch/measurement.md` | C121 | 1 / 1 | 417 / 417 / 417 / 0 / 417 | yes | no |
| `.dir-sdlc/sessions/2026-10-16-infra-layer-batch/reviews/T5.md` | C122 | 1 / 1 | 142 / 142 / 142 / 0 / 142 | yes | no |
| `docs/audit/00-master-index.md` | none | 0 / 0 | 691 / 691 / 691 / 0 / 691 | yes | no |
| `docs/audit/01-domain-application.md` | C123-C158 | 36 / 36 | 3608 / 3608 / 3608 / 0 / 3608 | yes | no |
| `docs/audit/02-infrastructure.md` | none | 0 / 0 | 1300 / 1300 / 1300 / 0 / 1300 | yes | no |
| `docs/audit/03-app-shell-and-views.md` | C159-C160 | 2 / 2 | 2706 / 2706 / 2706 / 0 / 2706 | yes | no |
| `docs/audit/04-app-controls-and-theme.md` | C161-C171 | 11 / 11 | 1979 / 1979 / 1979 / 0 / 1979 | yes | no |
| `docs/audit/05-tests.md` | C172-C178 | 7 / 7 | 2600 / 2600 / 2600 / 0 / 2600 | yes | no |
| `docs/audit/06-cross-cutting.md` | C179 | 1 / 1 | 977 / 977 / 977 / 0 / 977 | yes | no |
