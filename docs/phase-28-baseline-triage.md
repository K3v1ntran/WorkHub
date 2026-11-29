# WorkHub Phase 28 — Step 1: baseline failure triage

Status: **Step 1 investigation done — stopped at the Revision 2 review stop.** No product code, test code or README was changed.
Nothing here is a fix. Investigated commit: `033317fb49ba3efb638d5a4b86e5c8e58394d094` (`codex/phase-28-roadmap`, proposal
Revision 2); `origin/main` = `3678590133a8d199e4de0e198d72eb0a0d156820`. Clean detached worktree at that SHA; test data and test
roots only; no real profile.

## 0. Decisions recorded for this step, and carried status

| Decision | State |
| --- | --- |
| P28-Q1 scope | **Decided:** (a) C1 + C2 with Step 1 → review → Step 2 |
| P28-Q2 stale tests | **Decided:** (a) update with a citation of the approving phase |
| P28-Q3 items not fixable in Phase 28 | **Decided:** (a) goal = green gate; any exception needs approval, by name |
| P28-Q4 B16 | **Open** — this report gives the measurements (§3); no option is chosen |
| P28-Q5 K3 defects | **Decided:** (a) fix in Phase 28 after approval |
| P28-Q6 README | **Decided:** (a) sync as C2 (Step 2) |
| P28-Q7 Workspace permanent delete | **Decided:** (a) stays deferred |

Later goal: full Debug and Release green. Updating stale tests, fixing product defects, the README sync and any exception all
belong to Step 2, after this review.

Carried unchanged: the Phase 27 baseline of **23 failures in each full suite** (§0 of the proposal) and **O2, cause unknown**. O2
(`UnauthorizedAccessException` in teardown) did **not** occur in any run of this step (0 hits in six full-suite TRX files and logs).
Phase 15–23, D10 and P3 stay tracked separately; nothing here closes them.

## 1. Method

1. **Case list.** The 23 names and symptoms come from the Phase 27 TRX files (`p27-verify-3678590\trx\full-{Debug,Release}.trx`):
   the same 23 names in both configurations. Parameterised variants are listed separately.
2. **Rerun at `033317f`.** The 22 non-B16 cases fail when run alone (22/22 in Debug and in Release), so none depends on test order.
3. **History sweep (Debug).** Each checkpoint commit `e3cd895` (Phase 14) … `9ddbafc` (Phase 24) was built in its own worktree and
   the same 22 names were run. Every case **first fails at the commit that added it, or at the commit that added the feature it
   conflicts with** (all unverified checkpoints, Phase 17–22). Phase 14–16 pass every older case. The phase reports of 17–22 record
   that their tests were written but not run (Smart App Control), e.g. Phase 18 report §1 "BLOCKED — not run", Phase 19 report
   "WRITTEN, NOT RUN", Phase 21 report "PENDING — not run".
4. **Scratch probes (never committed).** A second throwaway worktree of `033317f` got log-only lines (no assertion changed) in the
   failing tests, plus three log-only probe tests, to record what the code actually does at the failing point.
5. **B16 measurements** (§3): external observation only — no code was changed to insert timings.
6. Six full-suite runs at `033317f` (3 Debug, 3 Release, §3) give a fresh failure set: the same 23 names, plus
   `Phase13AUiContractTests.BuiltExecutable_CarriesTheSameIconFrames` in runs made before `WorkHub.App` was built in the worktree
   ("Build the solution first …"); after building the app it passes in Debug and Release (setup artefact of this step, not a case).
   In `full-Debug-3`, **A5 passed** (see K3).

Raw evidence (outside the repository): `C:\WorkHubTest11\evidence\p28-triage-033317f\` — `trx\` (Phase 27 extract, reruns,
full-run failure sets), `history\` (per-commit TRX and `matrix.txt`), `diag\` (probe and observer scripts, `probe-out.txt`),
`b16\` (per-run watcher logs, TRX, `b16-segments.csv`).

## 2. The 23 cases

Verdict counts: **stale test 12**, **product defect 3**, **environment / timing 8**, **insufficient evidence 0**.
(K1–K5 were hypotheses from symptoms; the regrouping below follows the evidence. "Stale test" includes a test whose expectation was
wrong when written.)

| # | Test (variant) | Cfg | Symptom | Reproduction | Evidence of the expected behaviour | Verdict | Proposed handling (Step 2, needs approval) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `Phase13AUiContractTests.NewShortcuts_DoNotCollideWithExistingBindings` | D, R | "BulkArchiveWindow.xaml: Ctrl+A is already bound" | alone, both cfgs; first fails at `9438101` | Phase 19 approved Ctrl+A = tick all in the Bulk Archive dialog (Phase 19 proposal :271, G3; `README.md:188`). The binding is window-scoped (`BulkArchiveWindow.xaml:23`); the main window's own `Key.A` shortcut (Ctrl+Shift+A) is in `MainWindow.xaml.cs:153` | stale test | Restrict the scan to the windows where the Phase 13A shortcuts apply (MainWindow), or list the approved per-dialog binding; keep the "no collision" intent |
| 2 | `WorkspaceViewModelTests.DeferredActions_AreNotExposed` | D, R | Archive member list grew (`ArchiveProjectsInFolderCommand`, `ArchiveTopLevelProjectsCommand`); at `7aecdab` the `Tag` filter matched | first fails at `7aecdab` | Members added by approved phases: tag chips (17), Bulk Archive (19), Manage tags (21) | stale test | Update the expected lists to today's approved members; keep the still-deferred checks (no Purge/permanent delete, Delete only `DeleteCommand`, no Archived status in the editor) |
| 3 | `FolderLifecycleEnforcementTests.EveryStoreWriteMethod_HasACase` | D, R | write list ≠ covered cases | first fails at `9438101` | Two approved writes have no lifecycle case: `ArchiveProjectInPlaceAsync` (Phase 19, `9438101`) and `UnarchiveProjectBoundAsync` (Phase 20, `ecfe105`) | stale test (coverage gap) | Add the two cases with the rules of Phase 19 / 20 and update the count (31 → 33); no assertion weakened |
| 4 | `TagRenameStoreTests.R2a_ABaselineThatDiffersOnlyInSpelling_…` | D, R | expected `["clientA","Extra"]`, actual `["Extra","clientA"]` | first fails at `7e4ac51` | The test sorts the actual list with `StringComparer.Ordinal` ("E" 0x45 < "c" 0x63); `c1e92c2` fixed the same mistake in another file | stale test (expectation wrong when written) | Expected `["Extra","clientA"]`, as in `c1e92c2` |
| 5 | `WorkspaceSearchViewModelTests.V2_V3_InfoTagChips_…` | D, R | `MatchText` "name" instead of "Tag: Client A" | first fails at `7aecdab` (excluded from the Phase 17 targeted run) | Approved rule (Phase 17 R2-3, Q2): the reported field is the first field that contains a word, Name first. The query `Client A` has the term `A`, which is in the name "Portal" (`MaskOfFolded` is a substring match), so "name" is correct | stale test (fixture conflicts with the rule) | Use a project name without `A`, or a tag without a one-letter word; keep the chip / "Tag: …" intent |
| 6 | `WorkspaceServiceTests.Project_DetailsRoundTrip_…` | D, R | `Assert.Equal` on `ProjectDetails`: "Values differ", identical text | first fails at `7aecdab` | Probe: all scalar fields equal, `Tags` sequence-equal, but a new `List` per read; record equality compares `Tags` by reference (member added in Phase 17) | stale test (assertion technique) | Compare by value (scalars + `Tags`/`ChainFromRoot` sequences). Alternative for review: give `ProjectDetails` sequence equality — note `SelectedProject`'s `SetProperty` (`WorkspaceAreaViewModel.cs:676`) now raises on every identical reload |
| 7 | `WorkspaceViewModelTests.EditProject_ShowsSavedDetails_AndRenamesTheNode` | D, R | as #6 | as #6 | as #6 | stale test | as #6 |
| 8 | `WorkspaceDialogLifecycleTests.EditProject(succeed: True)` | D, R | as #6 | as #6 | as #6 | stale test | as #6 |
| 9 | `WorkspaceDialogLifecycleTests.EditProject(succeed: False)` | D, R | as #6 | as #6 | as #6 | stale test | as #6 |
| 10 | `BulkUnarchiveViewModelTests.BU6i_…` | D, R | `SelectedNode` = A2, expected null | first fails at `ecfe105` | Probe: **0** `unarchiveBound`, **0** `nodeState` calls — the batch never ran. The test selects a tree node inside the dialog callback; selecting a node closes the Archived panel (approved since Phase 12, `WorkspaceAreaViewModel.cs` `SelectedNode` setter, `README.md:180`); the Phase 20 R2a-1 guard then refuses the batch (panel not open). The modal dialog makes this step impossible in the UI | stale test (scenario conflicts with approved rules) | Codex to decide how to reach "the selected row is really removed" without closing the panel (or record it as unreachable); no deletion without approval |
| 11 | `BulkUnarchiveViewModelTests.BU8c_…` | D, R | `SelectedNode` = A3, expected null | first fails at `ecfe105` | Probe: 0 `unarchiveBound`, 0 `nodeState`; same mechanism as #10 | stale test | as #10 |
| 12 | `BulkUnarchiveViewModelTests.BU20_…` | D, R | `Archived.Entries` empty | first fails at `ecfe105` | Probe: `IsArchivedOpen` false after `SelectedNode = tRow`; the batch is refused by the closed panel, not by the taken slot, so the slot rule (Phase 20 R2a-1) is not exercised; entries are not loaded because the panel is closed | stale test | Take the slot without selecting a tree node (e.g. a lifecycle write started another way), so the case tests the slot; keep "no batch, 0 bulk writes" |
| 13 | `BulkArchiveViewModelTests.B20_…(xLoaded: True)` | D, R | P2 still placed | first fails at `9438101` | Contract: Phase 19 proposal :612 and R2a-3 — the re-read finds Archived and `ApplyNotLive` removes P2's row; P2 not under F, not cached. Probe: `nodeState` = 1 (the re-read happened), X removed, but **P2 still under F and cached** | **product defect** | Fix the not-live removal for a Project moved into a branch that was then archived (cause not yet located: chain/outermost-node handling). Regression: B20 itself fails at the parent of the fix and passes at the fix |
| 14 | `BulkArchiveViewModelTests.B20_…(xLoaded: False)` | D, R | as #13 | as #13 | Probe: as #13 (X not loaded) | **product defect** | as #13 |
| 15 | `ManageTagsDeleteViewModelTests.TD_VM2_ALateDeletePreviewOfAnOlderSelection_IsDropped` | D, R | preview of `clientA` shown, Confirm enabled | first fails at `dcc657f` | Contract: Phase 22 proposal :344 TD-VM2 "change selection → old preview ignored; Confirm disabled". Probe: while the preview read runs `IsBusy` is true and the `SelectedRow` setter returns early (`if (IsBusy || …)`, added in Phase 21 `7e4ac51`), so the selection stays `CLIENTA`, the preview is applied, `CanConfirm` true. The tag list is not disabled while busy (`ManageTagsWindow.xaml:150`), so the UI can show another row while the old tag stays confirmable | **product defect** | Either accept the selection change during the preview (the existing version check then drops the late preview) or disable the list while busy and re-approve TD-VM2. Regression: TD-VM2 before/after; GUI check that the shown row and the confirm target always agree |
| 16 | `NoteEditorAutoSaveTests.A4_ContinuousTyping_…` | D, R | second save at 1:00, expected 0:47 | first fails at `34670c1` | Phase 18 :376 expects 30 s and 47 s. Probe with the queue run at 47 s: saves at **30 s (r5) and 47 s (r6)** — the editor meets the contract. Two harness problems: (a) the editor captures xUnit's `AsyncTestSyncContext`, not the queue installed in the constructor (probe: ctor `QueuedSynchronizationContext`, test method/editor `AsyncTestSyncContext`); (b) `At(60)` jumps past 47 s, so a callback posted at 47 s runs at 60 s | environment / timing (test harness) | Install the queue context in the test method (or in `Editing()`), and make the clock helper run posted work at each timer due time; no product change. If any case still fails after that, it becomes a product candidate |
| 17 | `NoteEditorAutoSaveTests.A4b_TheMaxWaitMark…` | D, R | 1 call, expected 2 | first fails at `34670c1` | Same mechanism: after `ReleaseHeld()` + `RunAll()` the completion has not been applied (probe on A5: `ran=0`, completion applied ~10 ms later on another thread) | environment / timing | as #16 |
| 18 | `NoteEditorAutoSaveTests.A4d_AfterAWriteThatMatchesTheDraft…` | D, R | `Assert.False` failed after release | first fails at `34670c1` | Same symptom point (state read right after `ReleaseHeld()` + `RunAll()`); inferred from #17/#19, not probed separately | environment / timing | as #16; confirm after the harness fix |
| 19 | `NoteEditorAutoSaveTests.A5_TextAddedDuringAWrite…` | D, R (passed once in `full-Debug-3`) | 1 call, expected 2 | first fails at `34670c1` | Probe: waiting for the completion, then `At(6)` → second save `"AB"` at 6 s — the Phase 18 :380 contract holds. The pass in one full run shows a race, not a fixed product behaviour | environment / timing | as #16 |
| 20 | `NoteEditorAutoSaveTests.A6_ManualSaveDuringAnAutomaticWrite…` | D, R | 1 call, expected 2 | first fails at `34670c1` | Same symptom point as #17; inferred | environment / timing | as #16; confirm after the harness fix |
| 21 | `NoteEditorAutoSaveTests.A14_CloseRepeatedDuringAHeldWrite…` | D, R | 0 prompts, expected 1 | first fails at `34670c1` | Same symptom point as #17; inferred | environment / timing | as #16; confirm after the harness fix |
| 22 | `NoteEditorAutoSaveTests.A14b_SaveThenCloseDuringAWrite…` | D, R | 0 prompts, expected 1 | first fails at `34670c1` | Same symptom point as #17; inferred | environment / timing | as #16; confirm after the harness fix |
| 23 | `BulkArchiveViewModelTests.B16_501Projects_…` | D, R | 60 s body timeout (+ teardown note in some runs) | §3 | §3: passes alone (7/9 runs), fails in every full-suite run; the archive phase S4 dominates and slows as archives accumulate | environment / timing (bound exceeded; product-side cause found, §3.3) | P28-Q4, open (§3.4) |

## 3. B16 measurements (§5.3 of the proposal)

### 3.1 Instruments and their effect

- **Watcher:** a `FileSystemWatcher` on `%TEMP%\WorkHubTests` in a separate PowerShell process, timestamps from a `Stopwatch`.
  The test databases use `journal_mode=delete`, so every write transaction creates and deletes `Data\workhub.db-journal`; each
  create/delete pair is one transaction (start, commit). B16 writes exactly 1 + 501 transactions in S1 and one per archived
  Project in S4 (1002 in a complete run; confirmed by the read-only poller in `alone-Release-poll`/`smoke-Debug`). Watcher buffer
  errors: 0 in every run. Effect on the test: none expected (passive file notifications).
- **Read-only poller** (winsqlite3, read-only, every ~1.4 s): used only in `smoke-Debug` and `alone-Release-poll`. It takes a
  shared lock and caused occasional ~170 ms writer waits, so the primary runs are **without** it.
- **Segments:** S1 = first transaction (Folder F) to the commit of transaction 502; S2+S3 = commit 502 → start of transaction 503
  (area build, selection of F, candidate read and checklist; **not separable** externally — reads leave no file trace); S4 = start of
  503 → last archive commit; S5 + teardown = last archive commit → deletion of the test database (only when the root is deleted).
  The body starts shortly before S1 (constructor-to-S1 0.16–0.86 s includes test-root initialisation), so "S1 start + 60 s" is a
  slightly late estimate of the body deadline. The teardown has its own 30 s bound and is reported separately.

### 3.2 Results (fixture, timeout and assertions unchanged)

| Run | Result (TRX) | S1 s | S2+S3 ms | S4 s | Archived by ~60 s | Archive tx ms, first 50 / last 50 | After S4 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| alone-Debug-1 | Passed 51.6 s | 5.5 | 62 | 45.7 | 500 | 15.7 / 166.2 | 157 ms, root deleted |
| alone-Debug-2 | Passed 55.9 s | 5.9 | 58 | 49.7 | 500 | 9.5 / 173.8 | 52 ms |
| alone-Debug-3 | Passed 55.6 s | 5.5 | 68 | 49.8 | 500 | 9.0 / 171.2 | 56 ms |
| smoke-Debug (poller on) | **Timeout** 69.7 s | 6.0 | 49 | 63.4 | 444 | 18.6 / 168.6 | 39 ms |
| smoke-Debug-nopoll | **Timeout** 63.0 s | 5.7 | 56 | 57.0 | 484 | 20.0 / 174.9 | 34 ms |
| alone-Release-1 | Passed 50.9 s | 6.2 | 48 | 44.3 | 500 | 19.9 / 168.7 | 49 ms |
| alone-Release-2 | Passed 47.7 s | 6.4 | 54 | 41.0 | 500 | 12.6 / 143.9 | 51 ms |
| alone-Release-3 | Passed 48.8 s | 5.4 | 47 | 43.2 | 500 | 10.3 / 134.9 | 44 ms |
| alone-Release-poll (poller on) | Passed 47.0 s | 5.5 | 43 | 41.2 | 500 | 10.5 / 137.9 | 65 ms |
| full-Debug-1 | **Timeout** 90.9 s | 37.5 | 20 | ≥ 52.5 (440 done) | 252 | 44.7 / 170.8 | **root kept** (teardown bound, 30 s) |
| full-Debug-2 | **Timeout** 88.1 s | 25.7 | 12 | 61.8 | 333 | 42.1 / 168.5 | 15 ms |
| full-Debug-3 | **Timeout** 81.5 s | 22.3 | 15 | 58.7 | 371 | 36.2 / 161.2 | 34 ms |
| full-Release-1 | **Timeout** 82.5 s | 30.9 | 12 | 51.0 | 332 | 47.3 / 135.3 | 18 ms |
| full-Release-2 | **Timeout** 72.6 s | 21.0 | 11 | 51.0 | 419 | 37.4 / 153.7 | 13 ms |
| full-Release-3 | **Timeout** 80.6 s | 26.5 | 14 | 53.5 | 367 | 44.8 / 175.4 | 31 ms |

When the body times out, the batch keeps running in the background and finishes (or is stopped by the teardown bound). The "after
S4" of a timed-out run is therefore teardown only; S5 never ran. In `full-Debug-1` the batch did not finish within the 30 s teardown
bound (440 archived), so the root was kept and the teardown error was reported — the same pattern as both Phase 27 runs (kept
roots: 404 and 489 archived).

### 3.3 Reading

- **S4 dominates in every run** (41–50 s alone, 51–62 s in the full suite). S2+S3 is negligible (11–68 ms).
- **Each archive gets slower as archives accumulate:** about 9–20 ms per transaction at the start (36–47 ms under suite load),
  135–175 ms at the end, in every run, with and without the poller. 175 ms matches SQLite's busy-handler sleeps adding up
  (1+2+5+10+15+20+25+25+25+50 = 178 ms): the writer waits for another connection's shared lock.
- **Likely source (code reading, not instrumented):** after every archived Project, `ApplyRemoved` starts
  `Trash.RefreshCount()` and `Archived.RefreshCount()` without awaiting them (`WorkspaceAreaViewModel.cs:2555–2556`).
  `CountArchivedAsync` reads every archived root inside a read transaction (`SqliteWorkspaceStore.cs:836–843`), so it grows with
  the number archived and overlaps the next archive write. This is a property of the product's batch path, not of the fixture; the
  same view model runs in the app.
- **S1 (fixture seeding)** is 5–6 s alone but 21–38 s under full-suite load (disk contention from parallel test classes), which
  alone uses 35–62 % of the 60 s bound.
- Confidence: high that S4 is the dominant and growing segment; **medium** on the cause (timing pattern + code path; the reading
  connection was not identified by instrumentation).

### 3.4 Options for P28-Q4 (open; for Codex)

1. **Performance fix (recommended direction, medium confidence):** do not refresh the Trash/Archived counts per archived Project
   during a bulk batch (one refresh after the batch, as `Archived.OnLifecycleCompleted()` already does), or make the count read
   cheap. Evidence needed in Step 2: the same segment measurements before and after; expected S4 near the early rate
   (≈ 500 × 10–45 ms ≈ 5–23 s), not yet proven.
2. **Fixture change:** seed the 501 Projects faster (S1 under load). Helps the suite-load case; does not touch S4.
3. **Bound change for B16 only:** alone the test passes in 47–56 s (7 of 9 runs) and fails at 57–63 s in 2; under load it needs
   ~75–90 s. Recorded numbers would justify a bound, but S4's growth would remain.
4. **Separate performance category.**

Whatever is chosen, the assertions stay: 500 rows with the limit notice, exactly the shown 500 archived in the displayed order, the
501st untouched, banner "Archived 500 projects."

## 4. Changes proposed for approval (Step 2)

**Stale tests (12)** — update with a citation, never delete:
- #1 scan only the windows the Phase 13A shortcuts cover (cite Phase 19, `README.md:188`).
- #2 update the expected member lists (cite Phases 17, 19, 21).
- #3 add lifecycle cases for `ArchiveProjectInPlaceAsync` and `UnarchiveProjectBoundAsync` (cite Phases 19, 20).
- #4 ordinal expectation `["Extra","clientA"]` (cite `c1e92c2`).
- #5 change the fixture so no query word hits the name (cite Phase 17 R2-3 / Q2).
- #6–#9 compare `ProjectDetails` by value — **or** decide that `ProjectDetails` gets sequence equality (product change; decision for
  Codex under P28-Q2).
- #10–#12 rework BU6i / BU8c / BU20 so they no longer select a tree node while the Archived panel is open (cite `README.md:180`,
  Phase 20 R2a-1); for BU6i / BU8c Codex decides whether the scenario is reachable at all.

**Product defects (3)** — each with a regression shown failing at the parent of the fix and passing at the fix:
- #13–#14 B20: remove the row of a Project moved into a branch that was then archived (Phase 19 B20 contract).
- #15 TD-VM2: a selection change during a delete preview must drop the preview and disable Confirm (Phase 22 TD-VM2), or the
  list is disabled while busy and TD-VM2 is re-approved. GUI check GT28-2 applies.

**Environment / timing (8):**
- #16–#22 K3: fix the test harness (context captured by the editor; clock helper running posted work at due times). No product
  change; GT28-1 only if a product change turns out to be needed.
- #23 B16: per P28-Q4.

## 5. Open questions and missing evidence

1. **K3 (#18, #20–#22):** the mechanism is shown for A4, A4b and A5; for A4d, A6, A14 and A14b it is inferred from the same symptom
   point. They must be re-run after the harness fix; any that still fails is then a product candidate.
2. **B20 cause:** the probe shows the re-read and the missing removal, not the line that skips it. Step 2 must locate it before
   fixing.
3. **TD-VM2 in the GUI:** whether WPF keeps the clicked row highlighted while the view model refuses the change was not checked
   (no GUI run in this step).
4. **B16 cause:** the reading connection behind the ~175 ms waits is inferred from code; a before/after measurement in Step 2
   would confirm it.
5. **BU6i / BU8c:** the approved scenario cannot happen in the UI as written (modal dialog, select-closes-panel rule); Codex to
   decide whether to rewrite or retire the cases (retiring needs approval under P28-Q3).
6. **K2 (#6–#9):** test-side value comparison vs. `ProjectDetails` sequence equality (P28-Q2).

## 6. Not done in this step

No product, test or README change; no fix; no merge, no push of `main`, no tag, no release. Phase 15–23, D10 and P3 untouched.
