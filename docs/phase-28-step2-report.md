# WorkHub Phase 28 — Step 2: reviewed fixes, Q4 trial and verification

Status: **implemented and verified on Windows (local, test data only) — stopped for Codex review.** No merge, no push of `main`, no
tag, no release. README, `Directory.Build.props`, TRX, raw logs, databases, profiles and build output are not in any commit.
Inputs: `docs/phase-28-proposal.md` (Revision 2) and `docs/phase-28-baseline-triage.md` (Step 1, `20c1a64`).

## 1. Commits (branch `codex/phase-28-roadmap`, parent `20c1a64`)

| Commit | Content |
| --- | --- |
| `3d065bc` | Stale tests #1–#12, autosave harness #16–#22, TD-VM2 strengthened, TD-VM2b added (tests only) |
| `2548007` | B20 product fix (`WorkspaceAreaViewModel.ApplyNotLive`) |
| `2545fd0` | TD-VM2 product fix (`ManageTagsViewModel.SelectedRow` during the Delete preview read) |
| `2fdb071` | **Q4 trial, separate:** panel counts read once per Bulk Archive batch, with regressions Q4a–Q4e |
| (this report) | Evidence summary |

## 2. Stale tests (12) — `3d065bc`

| # | Test | Change (intent kept) | Source cited in the test |
| --- | --- | --- | --- |
| 1 | `Phase13AUiContractTests.NewShortcuts_DoNotCollideWithExistingBindings` | Accepts exactly the approved per-dialog Ctrl+A ("tick all") of the Bulk Archive **and** Bulk Unarchive checklists (the second surfaced on the first run); any other Ctrl+I/A/T binding still fails; both bindings are asserted to exist | Phase 19 :271 / G3; Phase 20 :227 / GU3; README |
| 2 | `WorkspaceViewModelTests.DeferredActions_AreNotExposed` | Exact expected lists for Archive and Tag/Bulk members of Phases 17, 19, 21; Purge / Link / Note still refused; Delete only `DeleteCommand` | Phases 17, 19, 21 |
| 3 | `FolderLifecycleEnforcementTests.EveryStoreWriteMethod_HasACase` | New cases `ArchiveProjectInPlace` and `UnarchiveProjectBound` (both LiveOnly; run in the Live/Archived/Trashed matrix, 6 new theory rows); count 31 → 33 | Phase 19 R2-2 §4.3; Phase 20 §4.3.2 |
| 4 | `TagRenameStoreTests.R2a_…` | Ordinal expectation `["Extra","clientA"]` | `c1e92c2` |
| 5 | `WorkspaceSearchViewModelTests.V2_V3_InfoTagChips_…` | Project name "Web shop" (no letter A), so no query word hits Name; "Tag: Client A" asserted | Phase 17 R2-3 / Q2 |
| 6–9 | `WorkspaceServiceTests.Project_DetailsRoundTrip_…`, `WorkspaceViewModelTests.EditProject_ShowsSavedDetails_…`, `WorkspaceDialogLifecycleTests.EditProject(True/False)` | New `ProjectDetailsAssert.EqualByValue`: every scalar member, then `Tags` and `ChainFromRoot` contents in order. Product equality unchanged | Phase 17 (collection member) |
| 10 | `BulkUnarchiveViewModelTests.BU6i_…` | A2 is shown and selected before the panel opens, then archived again by the other window (serial 2); the panel stays open in the same visit; the batch runs (`unarchiveBound` 3) and reaches the removed-row path (selection cleared) | README "selecting a tree node" (Phase 12); Phase 20 R2a-1 / R2a-2 |
| 11 | `BulkUnarchiveViewModelTests.BU8c_…` | Same construction with A3 (trashed elsewhere) | as #10 |
| 12 | `BulkUnarchiveViewModelTests.BU20_…` | T is selected before the panel opens; the panel is asserted open in the same visit when the batch checks its guard; refused by the slot alone, `unarchiveBound` 0 | Phase 20 R2a-1 |

No case was removed or skipped.

## 3. Autosave harness (7) — `3d065bc`, no product change

- `Editing()` installs the queue context on the test thread right before creating the editor (xUnit had replaced the constructor's
  context with its `AsyncTestSyncContext`); it asserts the editor's context is the queue.
- `At()` uses a new `MonotonicTestClock.AdvanceTo(target, afterEachTimer)`: each timer fires at its own due time and the queue runs
  right then (A4's 47 s write is made at 47 s).
- `ReleaseHeldWrite(editor)` releases the held write and runs the queue until the write's completion is applied
  (`QueuedSynchronizationContext.RunUntil`, an event wait — no `Sleep`).
- Approved times, revisions and Close expectations are unchanged.
- **A4d, A6, A14, A14b run on their own** (the cases Step 1 had inferred): at `2fdb071` **4/4 passed in Debug and 4/4 in Release** (`trx\autosave4-{Debug,Release}.trx`); the class passed 3/3 consecutive runs during development. No autosave product change was needed or made.

## 4. B20 — `2548007`

**Cause.** `ChainFromRoot` runs from the effective root down to the node itself ([X, P2]). In both variants X is cached as a
top-level row, so `ApplyNotLive` removed only X's subtree; P2's stale row under F was outside it and stayed.
**Fix.** After the outermost removal, every chain node still cached elsewhere is removed with the same read-derived removal
(`ApplyRemovedByRead`: read stamps, selection rule, counts). Rules L and C are still checked for the whole chain first; the batch
still continues.

## 5. TD-VM2 — `2545fd0`

While only the Delete preview read is in flight, the `SelectedRow` setter accepts a change. The change resets the delete mode (input
version + 1), so the late preview is dropped and Confirm stays off until a preview of the new row is read. The row stays locked
while an Apply writes (TD-VM2b) and the post-commit locks are unchanged.

## 6. Before / after evidence (Debug, one TRX per run)

| Case | `20c1a64` | `3d065bc` (tests only) | `2548007` (B20 fix) | `2545fd0` (TD-VM2 fix) | `2fdb071` |
| --- | --- | --- | --- | --- | --- |
| B20 (xLoaded: True) | Failed (P2 still placed) | Failed | **Passed** | Passed | Passed |
| B20 (xLoaded: False) | Failed | Failed | **Passed** | Passed | Passed |
| TD-VM2 | Failed (preview of CLIENTA) | Failed (selected CLIENTA, expected INFRA) | Failed | **Passed** | Passed |
| TD-VM2b (control: lock during Apply) | — | Passed | Passed | Passed | Passed |

Q4 regressions: the test file of `2fdb071` was copied (test code only) onto a scratch checkout of `2545fd0`:
Q4a **failed** (5 `countArchived` reads, expected 2), Q4c **failed** (3), Q4d **failed** (5); Q4b and Q4e passed there (Q4b archives
a single Project before the stop, so it covers the end path but cannot tell before from after; Q4e is the single-Archive control).
All five pass at `2fdb071`.

**GUI GT28-2 (Windows, Release, fresh test roots, real mouse input; fixture via WorkHub's own dialogs + tag rows by SQL with WorkHub
closed).** Manage tags, `clientA` selected, Delete everywhere…, a `BEGIN EXCLUSIVE` lock on the test database holds the Delete
preview read, the user clicks `Infra`, the lock is released, then a new preview is taken (never confirmed):

| Check | `2fdb071` | `20c1a64` (control) |
| --- | --- | --- |
| Shown row = Infra while the read is held | PASS | PASS |
| No preview text / Confirm off while held | PASS / PASS | PASS / PASS |
| After the late result: shown row still Infra | PASS | PASS |
| No preview of clientA shown | PASS | **FAIL** — "Delete “clientA” from 2 projects…" shown under the highlighted Infra row |
| Confirm off until a preview of the shown row | PASS | **FAIL** — Confirm enabled for clientA |
| New preview names the shown row (Infra) | PASS ("Delete “Infra” from 2 projects…") | **FAIL** (still clientA) |
| Confirm on for the shown row; nothing deleted | PASS / PASS | PASS / PASS |
| Total | **9 / 0** | 6 / 3 |

The control shows the hazard the Step 1 report inferred (the shown row and the Confirm target disagreed) and that the lock really
held the read. The first `2fdb071` run reported 8/1: its data check printed `System.String[]` (a driver bug, an array not
unwrapped); the database read directly gave `Infra=2, clientA=2`, and the corrected script's rerun is the 9/0 above
(`gui\gt28-2-D.log`, `gui\gt28-2-before.log`).

## 7. Q4 trial and B16 before / after

**Change (`2fdb071`, separate commit).** During a Bulk Archive batch, `ApplyRemoved` / `ApplyRemovedByRead` only record that a Trash /
Archived count read is due; the batch reads the Trash count once and the Archived count once (through the existing
`Archived.OnLifecycleCompleted()`) when it ends — also after a partial write stopped by `LocationNotLive` or an exception. Single
Archive, reconcile outside a batch, per-Project results and the slot are unchanged (Q4e control; full suites below).

**Method (identical before and after).** Same machine, same fixture, timeout and assertions; clean worktrees of `20c1a64` (before)
and `2fdb071` (after), each with `WorkHub.App` and `WorkHub.Tests` built in Debug and Release; external journal-file watcher, no
poller, no code inserted (Step 1 §3.1). Before and after runs were **interleaved** (before-1, after-1, before-2, …). S2+S3 is only
measurable together; S5 is not measurable on its own (no file trace) and is reported with the teardown as "after S4" (S4 end →
test database deleted). The body deadline is estimated as S1 start + 60 s.

| Runs | Result | S1 s | S2+S3 ms | S4 s | Archived by ~60 s | Archive tx ms, first 50 / last 50 | After S4 ms |
| --- | --- | --- | --- | --- | --- | --- | --- |
| before, alone, Debug ×3 | **3 timeouts** (63.3–67.6 s) | 4.8–5.2 | 48–72 | 58.2–62.0 | 458–481 | 13–23 / 167–171 | 44–62 |
| before, alone, Release ×3 | **3 timeouts** (61.9–65.7 s) | 4.8–5.3 | 40–65 | 56.8–60.2 | 466–490 | 17–19 / 153–165 | 41–54 |
| before, full, Debug ×1 | **timeout** 91.8 s | 32.9 | 16 | ≥ 57.3 (481 done) | 292 | 54 / 168 | root kept (teardown bound) |
| before, full, Release ×1 | **timeout** 86.2 s | 24.2 | 25 | 61.5 | 325 | 43 / 132 | 19 |
| **after, alone, Debug ×3** | **3 passed** (9.9–11.1 s) | 4.7–5.2 | 55–63 | **4.9–5.6** | 500 | 9–11 / 9–12 | 40–49 |
| **after, alone, Release ×3** | **3 passed** (9.8–10.5 s) | 4.6–5.1 | 44–57 | **4.7–5.1** | 500 | 9 / 8–9 | 51–59 |
| **after, full, Debug ×3** | **3 passed** (47.9–57.2 s) | 23.8–31.9 | 13–24 | **23.1–26.9** | 500 | 40 / 42–97 | 18–22 |
| **after, full, Release ×3** | **3 passed** (46.8–50.0 s) | 24.4–26.9 | 25–34 | **21.5–23.6** | 500 | 42–47 / 40–45 | 26–30 |

- Archive transactions no longer slow down as archives accumulate (last 50: 8–12 ms alone, 40–97 ms under suite load, against
  132–171 ms before). S4 falls from 56.8–62.0 s to 4.7–5.6 s alone and to 21.5–26.9 s in the full suite. This confirms the Step 1
  reading (count reads overlapping the archive writes) with high confidence.
- **Count correctness:** Q4a–Q4d assert one `countArchived` / `countTrash` read per batch and final counts equal to the store's on
  the completed, exception, LocationNotLive and moved-elsewhere paths; full suites green.
- **Remaining margin:** in the full suite the test now takes 46.8–57.2 s against the 60 s bound; the largest part is S1, the
  fixture's seeding of 501 Projects under parallel load (23.8–31.9 s). B16 passed in all 12 after-runs, but `after-full-Debug-3`
  (57.2 s) shows the margin is thin. Not changed here (fixture and timeout kept, as asked); see §9.
- The host was slower in this session than in Step 1 (before-alone failed 6/6 here vs 2/9 in Step 1), which is why the comparison
  uses only this session's interleaved runs. Step 1's runs (`p28-triage-033317f\b16\`, same observer and fixture, `WorkHub.App` not
  built — irrelevant to B16) are a reference only and are not counted above.
- The Q4 change is a **trial kept as its own commit**: it improved B16 in every run and left the counts correct, so it is offered
  for review as ready; it can be dropped by reverting `2fdb071` alone (its tests go with it).

## 8. Verification

All on `2fdb071`, clean worktree, `WorkHub.App` and `WorkHub.Tests` built in the same configuration first.

| Run | Debug | Release |
| --- | --- | --- |
| The 23 baseline cases (filter) | 23/23 passed | 23/23 passed |
| A4d, A6, A14, A14b alone | 4/4 passed | 4/4 passed |
| Full suite run 1 | 2,957 passed / 0 failed / 6 skipped (total 2,963) | 2,957 / 0 / 6 |
| Full suite run 2 | 2,957 / 0 / 6 | 2,957 / 0 / 6 |
| Full suite run 3 | 2,957 / 0 / 6 | 2,957 / 0 / 6 |

- Total 2,963 = 2,951 + 12 new rows (6 lifecycle theory rows, TD-VM2b, Q4a–Q4e). No test removed or newly skipped.
- Control at `20c1a64` with `WorkHub.App` built: full Debug and Release each 2,922 / **23** / 6 — exactly the Phase 27 baseline
  names (the Step 1 icon-frames artefact does not occur once the app is built).
- **O2** (`UnauthorizedAccessException` in teardown): 0 hits in all eight full-suite TRX files and logs of this step; cause still
  unknown (no new evidence).
- Each run's TRX and log are kept unchanged: `b16\runs\<run>\run.trx` (full and B16 runs), `trx\baseline23-*`, `trx\autosave4-*`,
  `before-after\*.trx`; per-run counts in `trx\full-runs-summary.txt`.

## 9. Pending and not done

- **B16 margin under suite load** (above): a fixture change (faster seeding of the 501 Projects) or another P28-Q4 option is for
  Codex to decide; the fixture and the 60 s bound are unchanged.
- **Q4** stays a reviewable trial in its own commit (`2fdb071`); P28-Q4 is not closed by this report.
- **C2 README sync** (P28-Q6 (a)) is not part of this turn; README untouched.
- **Release builds of the intermediate commits** `3d065bc`, `2548007`, `2545fd0` were not built; their before/after evidence is
  Debug. The final `2fdb071` is verified in both configurations.
- **Manage tags while an Apply writes:** the approved row lock keeps the view model's selection, but the list control is not disabled,
  so a click during a (short) Apply could still highlight another row; not changed (approved lock kept as asked; TD-VM2b covers the
  view model).
- O2 cause unknown. Phase 15–23, D10 and P3 remain tracked separately. No merge, no `main` push, no tag, no release.

Evidence (outside the repository): `C:\WorkHubTest11\evidence\p28-fix\` — `build\`, `before-after\`, `b16\runs\`, `trx\`, `gui\`,
`scripts\`.

## 10. Follow-up after review: list lock during the Delete Apply, README sync

Decided: Q4 kept as `2fdb071` (fixture, 60 s timeout and assertions unchanged). The figures of §8 (2,957 passed / 0 failed /
6 skipped in every full run) belong to **`2fdb071`**; the results below belong to the new head.

| Commit | Content |
| --- | --- |
| `97c5bab` | `ManageTagsViewModel.IsRowSelectionEnabled` (false exactly from the Delete Apply call until it returns or throws); `TagList.IsEnabled` bound to it; regressions TD-VM2b (rewritten), TD-VM2 (one assertion added), TD-VM2c, TD-VM2d; contract TG28-C3 |
| `92eee32` | README sync (Q6 (a)) |

**Regressions (gated, no `Sleep`).**
- **TD-VM2b:** clientA previewed; its Apply is held by the `applyTagDelete` gate; picking Infra is refused; the shown row and the
  Apply target stay clientA; `IsRowSelectionEnabled` is false; the store has exactly one Apply, for clientA. After release: the
  list is enabled again, unlocked once, at the moment the Apply returned (while `IsWriting` was still true and before the
  post-commit list re-read started); the re-read then ran as before.
- **TD-VM2** (control): while the Delete preview READ is held the list stays enabled; the pick is accepted, the late preview is
  dropped and Confirm stays off until a preview of the new row.
- **TD-VM2c:** an Apply that throws unlocks the list, keeps the row, reports "Could not delete the tag. …", `ChangedAny` false.
- **TD-VM2d:** a Rename Apply keeps the list enabled (Rename / Merge unchanged).
- **TG28-C3** (XAML contract): `TagList` binds `IsEnabled` to `IsRowSelectionEnabled` and keeps its `SelectedItem`, `ItemsSource`,
  `SelectionMode` and AutomationId; no `IsHitTestVisible` / `Focusable` override; the code-behind sets neither its selection nor
  its enabled state; the view model sets the lock exactly once and clears it exactly once.

**Verification at `92eee32`** (clean worktree, `WorkHub.App` and `WorkHub.Tests` built per configuration):

| Run | Debug | Release |
| --- | --- | --- |
| Targeted: Manage tags (all classes), Phase 13A / 21 / 22 / 23 / 24 / 27 / 28 contracts | 115 / 115 passed | 115 / 115 passed |
| Full suite (one run each) | 2,960 passed / 0 failed / 6 skipped (total 2,966) | 2,960 / 0 / 6 |

Total 2,966 = 2,963 (`2fdb071`) + TD-VM2c, TD-VM2d, TG28-C3. O2: 0 hits in both full runs; cause still unknown.

**GUI GT28-3 (Windows, Release `92eee32`, fresh test root, real mouse and keys).** clientA previewed ("Delete “clientA” from 2
projects…", Confirm on, list enabled); a `BEGIN EXCLUSIVE` lock on the test database holds the Delete Apply inside its write; Confirm
clicked → list disabled; a real mouse click on the Infra row and the real keys Down, Home, End → the shown row stays clientA and the
list stays disabled; lock released → list enabled again, "Deleted “clientA” from 2 projects.", the database keeps only `Infra=2`.
**8 / 0 PASS** (`p28-ui-lock\gui\gt28-3-uilock.log`). Limits: the keys went to the dialog's focused element (a disabled list cannot
take focus, so the list itself never received them); no pre-change control run of GT28-3 was made. Two first attempts stopped in
the fixture setup ("New Project" not found within 5 s) while a full suite was running on the machine; the passing run was made
after the suites ended, with the same script.

**README (`92eee32`).**
- Workspace → Toolbars: the three switches, then "Buttons of a toolbar" (Settings → Workspace → Buttons for the tree and content
  toolbars, groups and icons, Show all buttons, saved with Save, commands kept in menus / More / keys, separators), both places of
  the tree More, the content More (and hidden while the project's Trash is open), Customize buttons…, `ui.workspace.treeButtons` /
  `contentButtons` (missing = shown, ids ignore case, unknown ids kept, only changed buttons written) and the TB-M4 compatibility
  with the Phase 26 build.
- New "Messages that hide by themselves": the auto-hidden successes, the 5 s rule, the pointer / focus hold and fresh restart, the
  visibility rule, and the messages that stay (errors and refusals, partial results, notices, Undo, Details); Dismiss unchanged.
- "Not available yet": only drag and drop of a project's content is listed; tree drag and drop and the empty-space click were
  already described in Workspace (Phase 25) and are unchanged.

**Still pending:** O2 cause; Phase 15–23, D10 and P3 tracked separately; no merge, `main` push, tag or release.