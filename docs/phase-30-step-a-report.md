# WorkHub Phase 30 step A report: baseline, Phase 14, Phase 15, D10, P3

Status: **step A complete, awaiting Codex review.** Nothing in this report changes a status by itself. Step B has not started.
No product code was changed, and there was no merge, `main` push, tag or release.

**Follow-up at `98ecde6` (§10):** Phase 14 d and f fixed and re-run, Phase 15 G2 and G7 evidence completed. Sections 1–9 below
stay as written at `6f58807`.

- **Verification SHA:** `6f588072c21b7f7fa88c292ef90c99855ee1869d` on `codex/phase-30-roadmap`. It is the test commit: the opt-in P3
  test under P30-Q4 (d).
- **Baseline:** `61b7d324f2b091e200e55f28156dd3c41c450c67` (proposal Revision 2).
- **Acceptance criteria:** `docs/phase-30-proposal.md` Revision 2, with the settled decisions Q1–Q3 (a), Q4 (d) and Q5–Q8 (a).
- **Evidence root (outside the repository):** `C:\WorkHubTest11\evidence\p30-stepA-6f58807\` (written `<E>` below). It holds the
  TRX, logs, scripts, images, databases, the harness and its build output.

## 1. Summary

| Item | Result at `6f58807` | Proposed status |
| --- | --- | --- |
| A0 full Debug | 3,006 total / 2,999 passed / 0 failed / 7 skipped; skipped names = the 6 baseline names + the pre-approved P3 name | **PASS** |
| A0 full Release | 3,006 / 2,999 / 0 / 7; same 7 names | **PASS** |
| A1 Phase 14 automated | expected list 102/102 matched-passed, Debug and Release (targeted runs and both full suites) | **PASS** |
| A1 Phase 14 GUI a–f | a PASS, b PASS, c PASS (by the second-window route, §4.3), d PASS (one observation), e PASS, **f FAIL** (clipped line in the confirmation) | Phase 14 **not verified**: f FAIL |
| A2 Phase 15 automated | 101 matched-passed; 3 entries (6 results) matched only through a variant mapping (S10 ×2, S11 ×1, all passed); 37 extras passed; Debug and Release | **PASS**, subject to approval of the variant mapping (§5.2) |
| A2 32 MiB measurement (Release) | write lock held 483 ms (Copy) / 1,138 ms (Move) | **PASS** (within the "about 2 s" threshold) |
| A2 10,000-row measurement (Release) | write lock held 152 ms (Copy) / 194 ms (Move) | **RECORDED** (record-only) |
| A2 Phase 15 GUI G1–G7 | 7/7 PASS | **PASS** |
| A3 D10 | `settings-ui.txt` 11 methods / 17 results and `settings-group.txt` 100 methods / 138 results, all matched-passed with equal result counts, Debug and Release; 61 extras (Phase 27) passed | **PASS**; D10 **verified at `6f58807`** |
| A4 P3, Microsoft.Data.Sqlite | budget **missed**: the max per query is 3.1–4.3 s (limit 2 s) | **FAIL** |
| A4 P3, winsqlite3 | budget **missed**: the max per query is 3.2–4.7 s | **FAIL** |
| A4 P3, cross-engine comparison | 10/10 queries: equal `(SearchResultKind, Id)` sets and `Truncated` | **PASS** |
| P3 overall | both engines measured; both over budget | **FAIL** |
| Workspace permanent delete, condition 1 | GUI f FAIL | proposed: stays **Open** (§7) |
| Workspace permanent delete, condition 2 | every criterion met, if Codex approves the variant mapping | proposed: **met at `6f58807`** after that approval (§7) |

Under §5.1 a phase is written "verified at `<SHA>`" only when every mandatory criterion holds. In this report that applies to **D10**
only. Phase 15 is one approval short (the variant mapping). Phase 14 has a FAIL, and Phase 17 has a FAIL (P3) and still needs step B.
The historical records in proposal §2.2 stay as they are: Phase 14 full Release 2,040 / 0 / 4; Phase 15 G1–G7 PASS at 64 MiB. So do
conditions 3 and 4.

## 2. Build identity (VT-1)

- **Worktree:** clean, `C:\WorkHubTest11\wt-p30-6f58807`, HEAD `6f58807`, `git status --short` empty. The main checkout and its
  `Directory.Build.props` diff were not touched.
- **Source diff:** `git diff --stat 74266fa 6f58807 -- src/` is empty. The whole diff from `74266fa` touches two files:
  `docs/phase-30-proposal.md` (+396) and `tests/WorkHub.Tests/Workspace/WorkspaceSearchFeasibilityTests.cs` (+131, the P3 test). Kept as
  `<E>\build\src-diff-vs-74266fa.txt` and `full-diff-vs-74266fa.txt`.
- **Builds:** `dotnet build WorkHub.sln` in Debug and in Release from that worktree, both exit 0. Every run used `--no-build`.
- **Host:** Windows 11 Home 10.0.26200; .NET SDK 10.0.401; Intel Core i7-1355U (10 cores / 12 threads); 15.7 GB RAM.
- **Version:** `1.1.0+6f588072…`.

| Binary that ran | SHA-256 |
| --- | --- |
| `src\WorkHub.App\bin\Release\net10.0-windows\WorkHub.exe` (every GUI launch, from `Win32_Process.ExecutablePath`) | `fbaa7a61b8f8936eb1cba80e2f81b579844c11113df15bcb7a77f988552f8efd` (the Debug apphost is byte-identical) |
| `…\Release\…\WorkHub.dll` (GUI) | `cdb2d4225477632701952c855fce016b35ef39be61fd77df8e5a07d287e27466` |
| `…\Release\…\WorkHub.Presentation.dll` / `WorkHub.Infrastructure.dll` / `WorkHub.Core.dll` (GUI; the Release test output has the same files) | `ca844acc…ddda6` / `4281ddd1…84359` / `244e18d6…d77c6` |
| `…\Debug\…\WorkHub.dll` (built, not launched) | `356126ff313e108d75159ff79c8b0d2e141db4f83920efd58227db929c6556ea` |
| `tests\…\bin\Release\net10.0\WorkHub.Tests.dll` | `5d2ac94c82b6cefea2764b10bdedf84859ff6f436b1a83fed69574c1511ec6a5` |
| `tests\…\bin\Debug\net10.0\WorkHub.Tests.dll` | `e0a858c2eff37f8d48c6a451f6262fdd8ca4c0e6442129b1643fb0deb4029446` |

The full list is in `<E>\build\binaries.sha256`. The winsqlite3 harness copied the same Release `WorkHub.Core.dll` and
`WorkHub.Infrastructure.dll`, verified by hash.

## 3. A0: full suites with opt-in off (VT-2)

- **Command:** `dotnet test tests\WorkHub.Tests -c <cfg> --no-build --logger trx` from the worktree.
- **Environment:** `WORKHUB_FEASIBILITY`, `WORKHUB_P3_OUT` and `WORKHUB_MEASURE_OUT` all unset.
- **Order:** Debug, then Release. Nothing else ran at the same time: no GUI and no harness build.
- **Timing:** written in `<E>\a0\a0-timeline.txt`. The expected lists were written at 21:33:45; A0 started at 21:33:56.

| Configuration | Total | Passed | Failed | Skipped | Exit | TRX |
| --- | --- | --- | --- | --- | --- | --- |
| Debug | 3,006 | 2,999 | 0 | 7 | 0 | `<E>\a0\full-Debug.trx` |
| Release | 3,006 | 2,999 | 0 | 7 | 0 | `<E>\a0\full-Release.trx` |

- **Skipped names,** compared one by one; identical in both configurations:
  - the six baseline names of §5.6: `CrossProjectMeasurementTests.Measure_10000Rows_CopyThenMove` and `.Measure_32MiBPayload_CopyThenMove`;
    `WorkspaceSearchFeasibilityTests.ExclusiveLock_HeldThroughTheDeadline_ProductionBudget`, `.Performance_Ascii`,
    `.Performance_JapaneseFullWidth` and `.Performance_Resolve_20LevelsDeep_1000SiblingsPerLevel`;
  - the pre-approved `WorkHub.Tests.Workspace.WorkspaceSearchFeasibilityTests.Performance_P3_JapaneseFullWidth_20TagsPerProject`.
  - No other name was skipped and none is missing.
- **B16:** no timeout in either run, so Q6 needed no re-run. Longest B16 result: 13.0 s in Debug
  (`BulkArchiveViewModelTests.B16_501Projects…`) and 19.5 s in Release, both under the 60 s bound.
- **O2:** did not appear. Its cause stays unknown.

## 4. A1: Phase 14

### 4.1 Automated (expected list, §5.3)

- **Expected list:** `<E>\lists\expected-A1.tsv`, written before A0 and reproduced in Appendix A.1. It has 102 entries: the names of
  the historical full Release TRX of the addendum's final source, for the Phase 14 classes of report §2 and §11.1. That includes the
  15 regressions (8 `ProjectTrashCountOrderingTests` + 7 cancel / boundary cases).
- **Targeted runs:** filter = the 7 classes, `<E>\lists\run-targeted.ps1`. TRX `<E>\a1\a1-Debug.trx` and `a1-Release.trx`.

| Run | Counters | Reconciliation |
| --- | --- | --- |
| a1-Debug | 102 / 102 passed / 0 failed | matched-passed 102; failed 0; skipped 0; missing 0; renamed 0; extra 0 (`<E>\a1\recon-A1-Debug.tsv`) |
| a1-Release | 102 / 102 / 0 | matched-passed 102; others 0 (`recon-A1-Release.tsv`) |
| A0 full Debug / full Release | — | matched-passed 102 / 102 (`recon-A1-fullDebug.tsv`, `recon-A1-fullRelease.tsv`) |

The full Debug and full Release criteria of condition 1 are met by A0 (§3). The historical 2,040 / 0 / 4 record is unchanged.

### 4.2 GUI setup

- **Test root:** a new synthetic root, `C:\WorkHubTest11\roots\p30-a1-gui`. It did not exist before the first launch.
- **Launcher:** the worktree's `tools\dev\Start-WorkHubIsolated.ps1` (Release). For every launch, `Win32_Process` showed exe =
  the worktree Release `WorkHub.exe` and the exact `--data-root`, checked before any input.
- **Seeding:** the first launch created the database (schema v10); the app was then closed. Seeding used the Phase 14 kit's synthetic
  `seed.ps1`, re-based only in root name and clock. It is raw SQL mirroring the store's inserts, Move to Trash, Project Archive and
  Folder Archive. After seeding: integrity `ok`, 0 foreign-key rows, `user_version` 10.
- **Windows:** window 1 was relaunched once (§4.3 c). Window 2 was launched on the **same root** for c, d and e.
- **Input:** real mouse and keyboard through `SendInput` for the case actions in window 1 (clicks, Ctrl+click, Shift+Del, typing). It
  was sent only after a foreground and hit-test check for the verified process. Window 2's setup actions used UIA Invoke.
- **State reading:** UIA text, plus a read-only `winsqlite3` logical snapshot of every table before and after each case.
- **Images:** PrintWindow of WorkHub windows only. Each image was checked before it was kept.
- **Records:** log `<E>\gui14\evidence-gui.txt`; scripts `00-setup.ps1`, `01-case-a.ps1`, `02-case-b.ps1`, `03-case-c.ps1`,
  `04-case-d.ps1` and `05-case-e.ps1`, with `helpers.ps1` and `scenarios.ps1`. The kit's helpers are unchanged except root, exe and
  launcher. The main-window lookup now requires the WPF `Window`: window 2's first lookup returned an IME frame (`CiceroUIWndFrame`)
  and the action found nothing, so nothing was sent.

### 4.3 GUI cases a–f

**a: Shift+Del in the Project Trash list — PASS**

- **Opening the confirmation:** a real click on "Old link", then a real Shift+Del, opened "Delete permanently?". It showed
  "1 entry: 0 folders, 1 link, 0 notes." and the fixed explanation.
- **Cancel:** a real click on Cancel. The database was identical to the snapshot taken before (removed 0, added 0) and there were 0
  PreDelete files.
- **Outside the list:** a real click on the content row "NK", then a real Shift+Del. No dialog opened, the database was identical,
  there were 0 PreDelete files, and NK was still listed.
- **Image:** `a-shiftdel-confirmation.png`.

**b: mouse multi-select, closure, totals, Restore with a single selection, Cancel, one confirmed purge — PASS**

- **Selection:** a real click on "Drafts – …", then a real Ctrl+click on "Old note", selected both. Restore was disabled with two
  selected and Delete permanently was enabled.
- **Confirmation:** showed 5 entries — the folder, 2 notes and the nested folder trashed separately inside it, plus the other note —
  with "inside “…”", indentation and the dependents hint. Totals: "5 entries: 2 folders, 0 links, 3 notes.".
- **Cancel:** the database was identical and there were 0 PreDelete files. The selection was kept.
- **Single selection:** "Old note" alone enabled Restore. Restore was not clicked.
- **Confirmed purge:** both rows re-selected with the mouse, then Confirm. Notice: "Removed from the database: 5 entries (2 folders,
  0 links, 3 notes). Backup made first: workhub_predelete_v10_20261205-125731991.db.".
- **Database after the purge:** 10 rows removed, 0 added — exactly the 2 folders, 3 notes and 5 Trash entries of the closure. Trash
  went from 7 entries to 2. Integrity `ok`, 0 foreign-key rows.
- **PreDelete copy:** one new file, 208,896 bytes, sha256 `10C042B9…491FFB`, integrity `ok`, `user_version` 10. It contains every
  removed row and equals the database just before the purge (logical compare: removed 0, added 0).

**c: archived Project / Project under an archived Folder, no unarchive — PASS, by the second-window route**

- **Direct route not available:** this build offers no direct way to an archived Project's Trash.
  - Rows in the Archived panel offer only Unarchive.
  - Activating the search hit for "Delta Archived Project" shows "This project is archived — it is selected under Archived." and
    opens no content.
- **Route used:** window 1 opens the Trash first, then window 2 (same root) archives. This matches the automated
  `ArchivedProject_IsLabelled_InTheConfirmation`.
- **c1 (Project archived):** window 1 has the Trash of "Beta Tools" open, and window 2 archives Beta Tools through the "Archive
  project" dialog.
  - Window 1's confirmation shows "Project: Beta Tools (archived)".
  - Confirm removes exactly the note and its Trash entry (2 rows).
  - The PreDelete copy equals the database just before the purge: integrity `ok`, sha256 `A6090885…D2A7AC`.
  - Archive state is unchanged by the purge: Status Archived, ArchiveSerial 1 → 1.
- **c2 (Workspace folder archived):** window 1 was relaunched first, because its tree was stale after window 2's restore (see d). It
  had the Trash of Alpha open, and window 2 archived the Workspace folder above Alpha.
  - The confirmation shows "Project: Alpha Portal – … (archived)".
  - Confirm removes 2 rows.
  - The PreDelete copy equals the database just before the purge (sha256 `CE2C8F59…0A754E`).
  - FolderArchivedAt stays set and LifecycleSerial stays 2. Alpha's own Status stays Active and ArchiveSerial stays 0.
- **Images:** `c1-archived-confirmation.png`, `c2-archived-confirmation.png`.
- **For review:** whether the route counts for "c" as written. The label, the purge and "no unarchive" were all observed.

**d: second window trashes the Workspace ancestor while the confirmation is open — PASS (one observation)**

- **Setup:** window 1 has "Delete permanently?" open for "Another old note" in Alpha. Window 2 moves the Workspace folder above Alpha
  to the Trash ("Move Folder to Trash" → Move to Trash).
- **Confirm in window 1:** a real click on Confirm in the still-open dialog.
  - Nothing was deleted: the database was identical to the state right after window 2's commit, the note was still present, and no
    PreDelete copy was made (2 files before, 2 after).
  - The app log records `Project Trash purge (SelectedEntries): Refused (ProjectTrashed), nothing deleted.`.
  - Integrity `ok`.
- **Observation:** window 1 did not show the purge refusal text ("This project is in the Trash. Nothing was deleted."). Its content
  area closed instead, with the Workspace banner "This item's folder is in the Trash." (`d-window1-after-refusal.png`). The data
  outcome and the log are as specified; the visible message is not the purge message.
- **Restore before c:** window 2 then restored the folder from the Workspace Trash (notice "Restored folder “…” to Workspace
  (top level).").
- **Stale window:** window 1's tree still showed the old state afterwards. This build has no automatic cross-window refresh, so window
  1 was closed and relaunched before c2. This is recorded, not judged here.

**e: note-editor draft with a second real window — PASS**

- **Draft:** window 1 opened "NK" in the editor and typed a draft with real keystrokes (`KEYEVENTF_UNICODE`).
- **Window 2:** moved NK to the Trash, then deleted it permanently. Notice: "Removed from the database: 1 entry (0 folders, 0 links,
  1 note). Backup made first: workhub_predelete_v10_20261205-125913218.db.". NK rows in the database: 0.
- **Save in window 1:** shows "This note no longer exists. Your text is unchanged here.". The draft was kept, and Copy draft,
  Save as new note, Close and Save are offered (`e-editor-recovery.png`).
- **Save as new note:** shows "Saved as a new note in Alpha Portal – …. The original note was not changed."; 1 note with the draft at
  Alpha's root. Copy draft was not clicked, because it would overwrite this machine's clipboard.

**f: window-only images (long names, paths, indentation, clipping, Cancel / Confirm reachable) — FAIL**

- **Images:** `a-shiftdel-confirmation.png`, `f-trash-multiselect.png`, `f-confirmation-closure.png`, `c1-…`, `c2-…`,
  `e-editor-recovery.png` and `d-window1-after-refusal.png`.
- **What is fine:** long names end with an ellipsis; indentation shows the closure depth; Cancel and Delete permanently are fully
  visible and reachable.
- **Symptom:** in `f-confirmation-closure.png`, each dependent row's second line ("inside “Drafts – a deliberately long …” from
  …") is **cut off at the dialog's right edge without an ellipsis**. For the depth-2 row the "from …" part is mostly invisible. Only
  "from …" carries a tooltip; the "inside …" text has neither trimming nor a tooltip.
- **Minimal reproduction:** test root with the Phase 14 seed.
  1. In Alpha, trash a folder named over about 60 characters ("Drafts – a deliberately long synthetic folder name to test trimming in
     the confirmation").
  2. Trash a note inside it separately, before the folder.
  3. Select the folder in the Project Trash and choose Delete permanently. The dependent row's second line is cut off.
- **Likely source (not changed):** `PurgeConfirmationWindow.xaml`. The row's second line is a horizontal `StackPanel` with
  `InsideText` (no `TextTrimming`, no `MaxWidth`) and `FromText` (`MaxWidth="400"`), in a 560 px window.
- **Not covered:** clipping of the Trash list itself (`f-trash-multiselect.png`) looks correct — names and "from …" end with an
  ellipsis.

**Final state:** integrity `ok`, 0 foreign-key rows, `user_version` 10. Both windows closed normally; no WorkHub process left on
the root. The app log has 5 purge lines: 4 Purged, 1 Refused (ProjectTrashed).

## 5. A2: Phase 15

### 5.1 Automated (expected list, §5.3)

- **Expected list:** `<E>\lists\expected-A2.tsv`, 104 entries; Appendix A.2. Source: the names of the historical targeted run
  `work\phase15-limit32\runs\targeted-Release.trx`. That run was blocked by Smart App Control, so it recorded names only.
- **Targeted runs:** filter = the 6 classes of that run. TRX `<E>\a2\a2-Debug.trx` and `a2-Release.trx`: 144 / 144 passed in each.

| Configuration | matched-passed | matched-failed | skipped | missing | renamed | variant mapping | extra |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Debug | 101 | 0 | 0 | 0 | 0 | 3 entries → 6 results, all passed | 37, all passed |
| Release | 101 | 0 | 0 | 0 | 0 | 3 entries → 6 results, all passed | 37, all passed |

### 5.2 Variant mapping (for approval)

- **The 3 entries:** `S10_ExactlyAtThePayloadBound_IsReady_AndCommits`,
  `S10_OneByteOverThePayloadBound_IsTooLarge_InThePreviewAndUnderTheLock_AndWritesNothing` and
  `S11_ASourceTreeAndADestinationValidAlone_ButTooDeepOnceGrafted_AreRefused_DepthExceeded`.
- **Why they need a mapping:** the historical list carries them **without** a parameter variant, because the blocked run recorded each
  theory once by method name. The current TRX has each as `(mode: Copy)` and `(mode: Move)`, and all six passed in both
  configurations.
- **Proposal:** map each entry to its two variants. Under the §5.3 rule this needs approval; until then these 3 entries are not
  counted as matched.
- **S10 at the committed bound:**
  - `PayloadBound = 33_554_432` (`CrossProjectStoreTests.cs:297`) equals `CrossProjectLimits.MaxPayloadBytes = 32L * 1024 * 1024`.
  - At-bound is asserted on the fixture's real UTF-8 byte count (33,554,432).
  - +1 is `S10_OneByteOver…`.
  - `S10_ThePayloadBound_Is32MiB_And10000Rows` and `S10_OneByteAddedAfterAReadyPreview_TheCommitIsTooLarge_NotStale` match exactly.
- **Extras (37):**
  - 30 `TrashSchemaTests` results: the targeted filter runs the whole class, while the list holds only its 2 regressions.
  - 7 `CrossProjectStoreTests` results: `S2_MoveFolder…`, `S7_TheRowBound…` ×2, `S11_ExactlyAtTheDepthBound…` ×2, `T3_…` and
    `Targets_…`. They have been in the class since the Phase 15 checkpoint `2b8d3c4`, but are absent from the historical name-only
    TRX.
- **Full Release:** A0 Release (§3) meets condition 2's full Release criterion.

### 5.3 Measurements (Release, `WORKHUB_FEASIBILITY=1`, own TRX)

- **Run:** `<E>\a2\measure-Release.trx`; both tests passed. Numbers come from `WORKHUB_MEASURE_OUT` = `<E>\a2\measure-Release.txt`.

| Case | Rows | Payload | Preview | Commit | **Write lock held** | Alloc. preview / total | Peak WS |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 32 MiB Copy (criterion) | 113 | 32.00 MiB | 121 ms | 483 ms | **483 ms** | 53.5 / 107.1 MiB | 141 MiB |
| 32 MiB Move (criterion) | 113 | 32.00 MiB | 296 ms | 1,139 ms | **1,138 ms** | 53.5 / 107.1 MiB | 141 MiB |
| 10,000 rows Copy (record) | 10,000 | 1.17 MiB | 47 ms | 154 ms | 152 ms | 13.0 / 34.6 MiB | 118 MiB |
| 10,000 rows Move (record) | 10,000 | 1.17 MiB | 42 ms | 195 ms | 194 ms | 13.0 / 34.6 MiB | 119 MiB |

The Phase 15 implementation report sets the threshold: a lock held "for more than about 2 s at the bounds" would lower the bounds. Both 32 MiB cases are within it.

### 5.4 GUI G1–G7 at the current SHA (Q3 (a))

- **Setup:** a new test root, `C:\WorkHubTest11\roots\p30-a2-gui`, seeded with the Phase 15 kit's synthetic `seed.ps1` (re-based root
  and clock). Window 2 was on the same root for G3 and G5. Exe and `--data-root` were checked before input.
- **Records:** log `<E>\gui15\evidence-gui.txt`; scripts `00-setup.ps1`, `01-g1-g2.ps1`, `02-g4.ps1` and `03-g3-g5.ps1`.
- **Driver changes:**
  - The destination-folder rows now carry the full path (`Shelf › Gamma › Incoming`, `Beta Tools (project root)`), so names were
    updated.
  - One attempt failed before any change: PowerShell 5.1 read a non-ASCII `›` in the script, and the dialog it left open was cancelled.
- **Input:** as in the Phase 15 run, dialog choices used UIA; the G4 name edit and the G5 draft used real keystrokes.

| Case | Observed at `6f58807` | Status |
| --- | --- | --- |
| G1 copy folder with nested chain, Trash skipped | "3 folders, 2 links, 2 notes will be copied."; "4 items in the Trash inside it are not included (3 Trash entries)."; notice "Copied “Specs – …” (7 items) to Shelf › Gamma › Incoming."; database: 0 removed, 7 added (3 folders, 2 links, 2 notes); 0 Trash rows copied; integrity `ok` | **PASS** |
| G2 move a link | Alpha "Trash (3)" → "Trash (4)"; the row left the listing; the copy is active in Beta › Inbox; the original is in Trash entry 4 (ItemCount 1); Open destination selects "Build server" (its breadcrumb was read empty by the driver here; read in G4 as "Beta Tools"); Restore brings the original back and leaves the copy unchanged; integrity `ok` | **PASS** |
| G3 destination's ancestor trashed by window 2 | window 1's dialog was Ready and stayed so after window 2 trashed "Shelf"; Confirm shows the banner "The destination project is in the Trash. Nothing was copied."; database identical (0 / 0); the one folder under Incoming is G1's copy; a new dialog no longer offers Gamma; Cancel writes nothing | **PASS** |
| G4 full-width conflict | "A folder named “Specs” already exists there. … nothing is renamed or merged automatically."; "Suggested name: “Specs (2)”"; Confirm disabled; Use suggested name sets "Specs (2)"; after real typing of " reviewed", Confirm read **disabled**, then enabled after about 149 ms; notice "Copied “Specs (2) reviewed” to Beta Tools."; Beta's root folders: Inbox, ＳＰＥＣＳ [SPECS], Specs (2) reviewed | **PASS** |
| G5 draft while window 2 moves the note | real-typed draft kept; Save shows "This note is in the Trash. Your text is unchanged here."; Copy draft, Save as new note, Close and Save are offered; the original and the copy are unchanged; Save as new note creates note 10 at Alpha's root | **PASS** |
| G6 window-only images | `g6-copy-dialog-long-names.png` (archived labels "Archived shelf › Epsilon (archived)", "Delta Archived Project (archived)"; long paths wrap), `g6-move-dialog.png`, `g4-name-conflict.png`, `g5-editor-recovery.png`, `g6-main-window-toolbar.png`; no clipping seen | **PASS** |
| G7 no Undo after Copy / Move | after Copy: Open destination and Dismiss visible, Undo not visible; after Move: Undo not visible | **PASS** |

**Final state:** integrity `ok`, 0 foreign-key rows, `user_version` 10; both windows closed normally. The 64 MiB pre-commit G1–G7
result (report §8.5) stays as history.

## 6. A3: D10 (kit lists, own table)

- **Lists:** `<E>\lists\expected-A3-settings-ui.txt` and `expected-A3-settings-group.txt`, copied unchanged from the kit (snapshot
  `b1965a7e`); Appendix A.3.
- **Matching:** the kit records each method with its number of results, not the variant strings. So each entry is matched by full
  method name **and** result count, and the variants are listed in the reconciliation TSV.
- **Runs:** the class run and the namespace run, Debug and Release. Each was also cross-checked against the A0 full Debug TRX.

| List | Run | Entries | matched-passed | count differs | failed | skipped | missing | renamed | extra |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| settings-ui (11 methods / 17 results) | a3-ui-Debug | 11 | 11 (17 results) | 0 | 0 | 0 | 0 | 0 | 0 |
| settings-ui | a3-ui-Release | 11 | 11 (17 results) | 0 | 0 | 0 | 0 | 0 | 0 |
| settings-group (100 methods / 138 results) | a3-settings-Debug | 100 | 100 (138 results) | 0 | 0 | 0 | 0 | 0 | 61 |
| settings-group | a3-settings-Release | 100 | 100 (138 results) | 0 | 0 | 0 | 0 | 0 | 61 |

- **Theory variants:** the three `SettingsDialogUiSaveTests` theories ran as `(toolbar: Tree)`, `(toolbar: Selection)` and
  `(toolbar: Content)`, matching the kit's note.
- **Extras (61, all passed):** 48 `WorkspaceButtonSettingsTests` and 13 `SettingsDialogButtonSaveTests` results. Both classes were added
  by `180dfcd` "Show or hide each Workspace toolbar button (Phase 27)", after the kit snapshot.
- **Result:** every list entry is matched-passed in both configurations, so D10 is **verified at `6f58807`**.
- **Files:** `<E>\a3\recon-ui-*.tsv` and `recon-settings-*.tsv`.

## 7. A4: P3 on two engines (VT-6)

### 7.1 Fixture and method

- **Fixture:** `Performance_P3_JapaneseFullWidth_20TagsPerProject` (Release, `WORKHUB_FEASIBILITY=1`, own TRX
  `<E>\a4\p3-Release.trx`).
  - It seeds 300 Projects, 500 project folders, 2,000 links and 5,000 notes × 20,000 characters (Japanese / full-width), seeded in 1.3 s.
  - It adds **6,000** `ProjectTags` rows: 20 per Project from a 40-name pool, with odd and even Projects drawing different halves.
  - It runs the 10 queries of §5.4 through the product `SqliteWorkspaceSearchStore` (limit 200), with one warm-up, then 5 timed runs
    each.
  - It exports `p3-mds.json` and `p3-fixture.db` (250,957,824 bytes, sha256 `3DE8D4D5…C4AD74`).
- **winsqlite3 harness** (outside the repository, `<E>\a4\harness`), run on a byte-identical copy of that file
  (`<E>\a4\winsqlite3\fixture-hash.txt`).
  - It runs the **same product code path**: `SqliteWorkspaceSearchStore` with its own `wh_mask` registration, using the worktree's
    Release `WorkHub.Core.dll` and `WorkHub.Infrastructure.dll` (same hashes).
  - The only change is in-process: `NativeLibrary.SetDllImportResolver` redirects the SQLitePCLRaw provider's native import
    `e_sqlite3` to `C:\Windows\System32\winsqlite3.dll`.
  - So this result is the product code on `winsqlite3`, produced by the harness, not by the suite. The proposal anticipated an
    equivalent-SQL host instead. This harness is a stricter variant: the SQL and `wh_mask` are the shipped ones.
  - Before measuring, the harness refuses unless `sqlite_version()` = 3.53.4, `winsqlite3.dll` is loaded, and no native
    `e_sqlite3.dll` is loaded. Its first run stopped on an over-strict check that matched the managed
    `SQLitePCLRaw.provider.e_sqlite3.dll`; the log is kept. The second run measured.

| Engine | `sqlite_version()` | `compile_options` SHA-256 | Native module |
| --- | --- | --- | --- |
| Microsoft.Data.Sqlite 10.0.13 (SQLitePCLRaw `e_sqlite3`) | 3.53.3 | `87DAC4A100214865AA3F55D56B3376558DF3EA2FE6BCF798257AB1928E305B1A` | `…\tests\WorkHub.Tests\bin\Release\net10.0\runtimes\win-x64\native\e_sqlite3.DLL` |
| winsqlite3 | 3.53.4 | `62CA6CADA9BBD8DE4A2EB2C84593AC8E6733158E8470D9CBDC5DDA549B9B1657` | `C:\Windows\System32\winsqlite3.dll` 3.53.4 |

### 7.2 Results (5 runs after one warm-up; budget: max ≤ 2 s per Japanese query)

| Query | Case | MDS median / max (ms) | winsqlite3 max (ms) | Hits | Truncated | Pair sets equal |
| --- | --- | --- | --- | --- | --- | --- |
| `zzzneedle` | no match | 3,392 / 4,347 | 4,691 | 0 | False | yes |
| `会議` | broad | 3,473 / 4,092 | 3,981 | 200 | True | yes |
| `Note 00001 会議` | title + content | 3,352 / 3,670 | 3,964 | 1 | False | yes |
| `Note 0001` | title | 3,174 / 3,992 | 3,805 | 11 | False | yes |
| `Project 0001` | project names | 3,131 / 3,946 | 3,513 | 1 | False | yes |
| `abc` | width-folded | 3,544 / 3,675 | 3,575 | 200 | True | yes |
| `カタカナ` | half-width kana | 3,617 / 4,177 | 3,593 | 200 | True | yes |
| `タグ07` | tag only | 3,021 / 3,092 | 3,457 | 150 | False | yes |
| `議事録` | tag and content | 3,749 / 4,108 | 3,196 | 200 | True | yes |
| `タグ01 タグ03` | two words, two tags of one Project | 3,442 / 3,465 | 3,594 | 150 | False | yes |

- **Comparison:** 0 differences in the `(SearchResultKind, Id)` set or in `Truncated` across 10 queries (`<E>\a4\comparison.tsv`).
- **Budget:** missed by every query on both engines.
- **Verdict:** P3 **FAIL**. Both engines were measured, so neither is PENDING.
- **Raw data:** `<E>\a4\mds\p3-mds.json` and `<E>\a4\winsqlite3\p3-winsqlite3.json` hold every timing and every pair.

### 7.3 Minimal reproduction and a control

- **Reproduction:** `$env:WORKHUB_FEASIBILITY='1'; dotnet test tests\WorkHub.Tests -c Release --no-build --filter
  "FullyQualifiedName=WorkHub.Tests.Workspace.WorkspaceSearchFeasibilityTests.Performance_P3_JapaneseFullWidth_20TagsPerProject"`.
- **Control:** a diagnostic only, not a criterion. The existing tagless test `Performance_JapaneseFullWidth`, same scale, Release, own
  TRX `<E>\a4\diag\control-JapaneseFullWidth-Release.trx`, is **also over 2 s** on this host: the max per query is 3.4–3.8 s, in every
  one of its 7 queries.
- **What that shows:** the 20 tags are not what pushes P3 over the budget. The base search at the feasibility scale exceeds the 2 s
  budget on this machine at `6f58807`.
- **Not established:** the sources read for this report do not hold earlier P2 timings for this host, so whether this is a regression
  or a property of the host is not known. Cause unknown; no fix in this step (Q5 (a)).

## 8. Proposed status of Workspace permanent-delete conditions 1–2 (for Codex approval)

| # | Proposed status | Basis |
| --- | --- | --- |
| 1 (Phase 14) | **Open** | met at `6f58807`: expected list 102/102 in Debug and Release; full Debug and full Release (A0); GUI a, b, e PASS; c PASS by the second-window route (approval of the route requested); d PASS (purge refused, nothing deleted, refusal logged; the visible message is the Workspace banner, not the purge text). **Not met:** GUI **f** FAIL (dependent-row line clipped without ellipsis, §4.3 f). Missing to close: a decision on f (fix and re-run f, or accept), plus acceptance of c's route and d's message |
| 2 (Phase 15) | **met at `6f58807`**, once the variant mapping of §5.2 is approved | G1–G7 PASS at `6f58807`; S10 at 33,554,432 and +1, both modes, Debug and Release; full Release (A0); 32 MiB measurement with lock-hold 483 / 1,138 ms. Until the mapping is approved: Open, with only that approval missing |
| 3, 4 | unchanged (**Open**) | not in step A |

Under the update rule (§4), conditions 1 and 2 stay as they are in `docs/phase-30-proposal.md`. This report does not edit that
document.

## 9. Decisions for review

1. **Phase 15 variant mapping (§5.2):** approve mapping the 3 name-only entries to their `(mode: Copy)` and `(mode: Move)` results.
   That closes condition 2.
2. **Phase 14 f (§4.3 f):** a product fix to `PurgeConfirmationWindow.xaml` (trim or wrap the dependent row's second line), then
   re-run f; or accept the image as it is.
3. **Phase 14 c and d:** accept c via the second-window route (the direct route to an archived Project's Trash no longer exists), and
   accept d's visible message.
4. **P3 FAIL (§7):** investigate the base search timing at the feasibility scale (the tagless control fails too), or re-set the
   budget or host. Phase 17 cannot be "verified" while P3 fails.
5. **Step B:** start only after this report is approved (VT-7).

## 10. Follow-up at `98ecde6`: Phase 14 d and f fixed and re-run; Phase 15 G2 and G7 evidence

Requested after the step A review. Sections 1–9 stay as written: their evidence is tied to `6f58807` and stays in `<E>`. The A0
and D10 results are unchanged. The S10/S11 Copy/Move variant mapping of §5.2 is **approved**. P3 stays **FAIL** on performance
(§7), even though all 10 queries matched on `(Kind, Id)` and `Truncated` across the two engines; P3 was not re-run. Step B has not
started; there was no merge, `main` push, tag or release.

### 10.1 Identity

- **Fix commit (the verification SHA):** `98ecde6db55b083edac450cd269a83bd197276e8` on `codex/phase-30-roadmap`, parent
  `818d9a8`. Product code and tests only; the commit that carries this section changes only this report.
- **Build:** clean worktree `C:\WorkHubTest11\wt-p30-98ecde6` (detached at `98ecde6`, `git status` empty, committed
  `Directory.Build.props` with Version 1.1.0; the local Version diff of the main checkout was not part of it). `dotnet build
  WorkHub.sln` in Debug and Release: 0 warnings, 0 errors.
- **GUI binaries (Release, SHA-256; also in each kit's `evidence-gui.txt`):**
  - `WorkHub.exe` `4E405C15F4DBE92E7D365566D5E86A9BC9F023E317A3114C924C9AD73760B4A8`
  - `WorkHub.dll` `0ABC87CFD80715E06F9509566AFC4DDA692D3430877A4341D827338373DD6FE0`
  - `WorkHub.Presentation.dll` `9BF5D3FE102F32CBF858B3CFE657047AFB1B1BABDFEC747BC865A0F0DA2D7753`
  - `WorkHub.Infrastructure.dll` `389CDDAA858604B73D5B5A8E61A26130706B5CCA55C75068C48C05F808314A75`
  - `WorkHub.Core.dll` `FBC2AEA02D63F9D3B46DDF04A5ED5438B8A1045A8493A7697B5E1C030A9E750E`
- **Evidence root (outside the repository):** `C:\WorkHubTest11\evidence\p30-followup-98ecde6\` (written `<F>` below):
  `tests\` (TRX, logs, the run script, the A1 reconciliation), `gui\p14\` and `gui\p15\` (scripts, `evidence-gui.txt`, images),
  `build\`, and `evidence.sha256`.
- **Test profiles (synthetic only, created new by the kits):** `C:\WorkHubTest11\roots\p30-fu-p14-98ecde6` (Phase 14 seed) and
  `C:\WorkHubTest11\roots\p30-fu-p15-98ecde6` (Phase 15 seed). Every window was started through the worktree's
  `tools\dev\Start-WorkHubIsolated.ps1`. Before any input, the process's executable path and exact `--data-root` were verified (and
  verified again at each step). Images are PrintWindow captures of WorkHub windows only. All windows were closed normally. Final
  state of both profiles: integrity `ok`, 0 foreign-key rows, `user_version` 10.

### 10.2 The fixes

- **d — the purge refusal disappeared with the view.** The Trash view set "This project is in the Trash. Nothing was deleted." as
  its own notice, then asked the Workspace area to reconcile. The reconcile removes the Project and closes the content view, so the
  notice went with it, and only the generic "This item's folder is in the Trash." banner remained.
  - **Fix:** both refusal paths of `ProjectTrashViewModel.PurgeAsync` (refused at preview, and refused at commit) hand the result to
    a new `ProjectContentViewModel.ObserveProjectTrashed(string)`. The Workspace area runs the same reconcile. When the view was
    closed by it, the area shows the result as its persistent banner (`WorkspaceAreaViewModel.ReconcileTrashedProjectAsync`).
  - **Kept:** the reconcile and the closing of the content area. `CurrentReconciliation` now covers the banner step too. The other
    `ObserveProjectTrashed()` callers are unchanged.
- **f — the dependent row's second line ran past the dialog's right edge.**
  - **Fix:** in `PurgeConfirmationWindow.xaml`, "inside “…” from …" is now one wrapping TextBlock (`LocationText`, AutomationId
    `PurgeEntryLocation`), with the whole text as its tooltip. The first line is a WrapPanel, so its parts also stay inside the row.
  - **Kept:** the depth indentation (16 DIP per level), the name's ellipsis with its tooltip, and both buttons.

### 10.3 Automated tests at `98ecde6` (clean worktree, Debug and Release; `<F>\tests\`)

| Group | Debug | Release |
| --- | --- | --- |
| `ProjectTrashPurgeReconcileTests` (new d regression, 4 results) | 4 / 4 passed | 4 / 4 passed |
| Phase 14 A1 classes (same filter as §4.1) | 103 / 103 passed: expected list **102 / 102** matched-passed + 1 extra (the new f contract test) | same |
| Reconcile callers: `FolderLifecycleViewModelTests`, `ProjectContentDragDropTests`, `Phase29ContractTests`, `ProjectTrashViewModelTests`, `ProjectArchiveViewModelTests` | 156 / 156 passed | 156 / 156 passed |

**What the tests prove:**
- **d (view models, real SQLite):** a second `WorkspaceService` plays window 2. In each case the purge is refused, the content view
  is closed, the Project leaves the tree, and the Workspace banner reads "This project is in the Trash. Nothing was deleted."
  after the reconcile has settled. The database is identical to its state before Confirm, and no PreDelete file exists. The cases:
  - window 2 trashes the ancestor folder while the confirmation is open;
  - window 2 trashes the Project itself while the confirmation is open;
  - the folder was trashed before Delete was clicked (refused at preview; no dialog is shown).
- **Control case:** a reconcile without a handed-over result keeps its own banner ("This item's folder is in the Trash.").
- **Without the fix:** the 3 refusal cases fail and the control passes (checked once by reverting the one wiring line locally).
- **f (layout contract):** the XAML has `LocationText` with `TextWrapping="Wrap"`, the same text as tooltip and no `MaxWidth`; no
  horizontal StackPanel is left in the row; the rows' ScrollViewer keeps horizontal scrolling disabled.
- **f (text):** `LocationText` reads "inside “FB” from Project P › FB (in the Trash)".
- **Not proven by these tests:** pixels and real input. Those were confirmed in WPF below.

### 10.4 GUI results at `98ecde6` (Release)

| Case | Evidence | Result |
| --- | --- | --- |
| **d** two windows, same profile | see below | **PASS** |
| **f** deep dependent closure | see below | **PASS** |
| **G2** Move → Open destination, Restore | see below | **PASS** |
| **G7** no Undo after Copy / Move | see below | **PASS** |

**d** (`<F>\gui\p14\02-case-d.ps1`, `evidence-gui.txt`, `d-window1-after-refusal.png`)
- **Setup:** window 1 (pid 25868) opened "Delete permanently?" for "Another old note" in Alpha with real clicks. Window 2 (pid 41268,
  same profile) moved the Workspace folder above Alpha to the Workspace Trash; that commit changed 1 row.
- **Confirm:** a real click on Confirm in window 1's still-open dialog.
- **Message:** 2.5 s after the dialog closed, the reconcile had closed the content area, and the Workspace banner read **"This
  project is in the Trash. Nothing was deleted."** It still read the same 10.9 s after Confirm, with no input in between. The
  content banner and the Trash notice were not shown, and no dialog was open. The image shows the banner, the test data root, and
  the tree without the trashed folder.
- **Database:** identical to the state right after window 2's commit (0 removed, 0 added). "Another old note" is still present.
  Integrity `ok`, 0 foreign-key rows.
- **PreDelete:** 0 files before Confirm, 0 after.
- **App log:** exactly one new purge line, `Project Trash purge (SelectedEntries): Refused (ProjectTrashed), nothing deleted.`

**f** (`<F>\gui\p14\01-case-f.ps1`, `evidence-gui.txt`, `f-confirmation-deep-closure.png`)
- **Fixture:** the same as step A b/f. A real click selected "Drafts – a deliberately long …" and a real Ctrl+click added "Old
  note". The confirmation listed 5 entries: 2 folders, 0 links, 3 notes.
- **Bounds:** the rows area was 611 px wide (right edge 3896, dialog right edge 3951). All 5 location lines stayed inside it:
  - the depth-1 rows wrapped to 5 lines;
  - the depth-2 row, "Deep note inside Specifications" (indented 2 × 20 px from the root rows at this display scale), wrapped to
    about 6 lines and ends "… › Specifications and reference material (synthetic, long name) (in the Trash)".
- **Full text:** UIA reads each line's whole text, and its tooltip (HelpText) carries the same text.
- **Buttons:** Cancel and Delete permanently are enabled, on screen, and inside the dialog.
- **Image:** the window-only image shows the depth-2 row and both buttons. The fifth row ("Old note") is reached with the list's
  vertical scroll bar.
- **Cancel:** the database was unchanged and no PreDelete file was made.
- **Not counted:** two earlier attempts in the same log. One stopped at a helper named like a PowerShell alias, and the other read
  and cancelled that same dialog. Nothing was confirmed in either. The log notes this.

**G2** (`<F>\gui\p15\01-g7-g2.ps1`, `evidence-gui.txt`, `g2-open-destination.png`)
- **Move:** "Build server" moved to Beta Tools › Inbox. Notice: "Moved “Build server” to Beta Tools › Inbox. The original is in the
  Trash of Alpha Portal …". Alpha went from "Trash (3)" to "Trash (4)", and the row left the listing.
- **Open destination:** the breadcrumb elements, read in order through UIA, were **"Beta Tools › Inbox"** (before the click: the
  Alpha name). The selected row was **"Build server"**. The window image shows the path and the selected row.
- **Restore:** "Restored “Build server” to Alpha Portal …". The original (Id 1) is active in Alpha. The copy (Id 7) is unchanged and
  active in Beta › Inbox. Integrity `ok`.

**G7** (same script)
- **Read when:** right after each dialog closed and its notice appeared, before any navigation or Dismiss.
- **After Copy** ("Copied “Specs – …” (7 items) to Shelf › Gamma › Incoming."; 0 rows removed, 7 added): Open destination visible
  **True**, Dismiss visible **True**, Undo visible **False**.
- **After Move:** Open destination visible **True**, Dismiss visible **True**, Undo visible **False**.
- **Dismiss element:** the notice's Dismiss button has the UIA name "Dismiss destination notice". The visible "Dismiss" that was
  read is its content text.

**Phase 15 discrepancies for Codex:** none found. The step A G2 note (breadcrumb read empty) came from the driver: it read the
breadcrumb's list items, and the breadcrumb is an ItemsControl of buttons. Read as elements, it is complete.

### 10.5 Proposed status of conditions 1–2 (for Codex to decide)

| # | Proposed status | Basis |
| --- | --- | --- |
| 1 (Phase 14) | **met at `98ecde6`**, if Codex accepts c's second-window route (§4.3 c) | f now PASS and d shows the purge refusal (§10.4); expected list 102/102 in Debug and Release at `98ecde6`; GUI a, b, c, e PASS at `6f58807` on code paths `98ecde6` does not change, except the confirmation row layout re-run in f. Not re-run at `98ecde6`: the full Debug / Release suites (A0 was at `6f58807`), and GUI a, b, c and e |
| 2 (Phase 15) | **met at `6f58807`**, now that the §5.2 mapping is approved | G1–G7 PASS at `6f58807`. G2 and G7 evidence completed at `98ecde6`; the fix commit does not touch Phase 15 code |
| 3, 4 | unchanged (**Open**) | not in this follow-up |

If Codex wants condition 1 tied to one SHA with full suites, the missing piece is a full Debug and full Release run at `98ecde6`.
That was not run in this follow-up. `docs/phase-30-proposal.md` is not edited here.

## Appendix A. Expected lists (written before A0)

Written at 2026-12-05T21:33:45.5188745+09:00 (A0 started 2026-12-05T21:33:56+09:00). Files and SHA-256 in `<E>\lists\lists.sha256`:

- `expected-A1.tsv` `943791d955925c7cb9d5f479fc00aed15639f61733ea4d9b56db8485f07ce83f`
- `expected-A2-measure.tsv` `e17d66ad91fc54eb58e05f1c5546fc4baf7e55be0c17c1893c49b0371b68aa20`
- `expected-A2.tsv` `ae99050f63b552080ed8af13bd64aee8d53cbc665a8d6910a0c9cedc4757fbbe`
- `expected-A3-settings-group.txt` `68ed410c69c9a8f7ed21ea733b337d951197b17040c139b637429d4d382265d5`
- `expected-A3-settings-ui.txt` `bb697c0ab7cf7170cf36aa38042e8f72b6f86ad65a68627132e293ef85b4e674`
- `trx.ps1` `7271e7de3944c1334659db18ca1a2298d9ce10c651260eb81cfc9fe1d3d0a247`

### A.1 Phase 14 (102 entries; Debug and Release)

Fully qualified name with the parameter variant as the historical TRX shows it (none where absent). Source: historical full Release TRX of the addendum's final source; classes of the Phase 14 report §2 and §11.1.

```text
WorkHub.Tests.Architecture.Phase14UiContractTests.ProjectTrashList_AllowsExtendedSelection_AndOffersBothCommands
WorkHub.Tests.Architecture.Phase14UiContractTests.PurgeConfirmation_CancelIsFocused_AndIsBothTheEnterAndTheEscDefault
WorkHub.Tests.Architecture.Phase14UiContractTests.ShiftDelete_IsHandledOnlyByTheProjectTrashList
WorkHub.Tests.Persistence.PurgeSchemaBehaviorTests.ClearingADependentsMarkerIsAllowedByTheSchema_RestoreRefusesItAsAStoreRule
WorkHub.Tests.Persistence.PurgeSchemaBehaviorTests.P2_TheProjectItselfInTheWorkspaceTrash_V007RefusesEveryContentAndEntryDelete
WorkHub.Tests.Persistence.PurgeSchemaBehaviorTests.P3_OnlyAnAncestorWorkspaceFolderTrashed_TheSchemaAllowsRawDeletes_ProtectionIsTheStoresAlone
WorkHub.Tests.Persistence.PurgeSchemaBehaviorTests.P5_TrashedRowsAndEntriesAreImmutable_NothingCanBeCreatedInsideATrashedFolder
WorkHub.Tests.Persistence.PurgeSchemaBehaviorTests.RestrictIsCheckedPerRow_OneDeleteOverAParentAndChildFolderFails_AndLeavesTheTransactionOpen
WorkHub.Tests.Restore.PreDeleteRestoreTests.B9_RestoringAPreDeleteCopy_BringsThePurgedItemsBack_AndRevertsLaterEdits
WorkHub.Tests.Restore.PreDeleteRestoreTests.PreDeleteNames_RoundTrip_AndOwnCandidatesAreRecognized
WorkHub.Tests.ViewModels.ProjectTrashCountOrderingTests.O1_AHeldReconciliation_ReleasedAfterANewerMoveToTrash_DoesNotOverwriteIt
WorkHub.Tests.ViewModels.ProjectTrashCountOrderingTests.O1_ARestoreThatCommitsAfterBack_IsCounted_TheListingNeverKeepsThePreRestoreCount
WorkHub.Tests.ViewModels.ProjectTrashCountOrderingTests.O1_TheSameRace_InTheUsualOrder_TheReconciliationThenTheWrite_EndsAtTheTrueCount
WorkHub.Tests.ViewModels.ProjectTrashCountOrderingTests.O2_AListingReadBeforeTheCommit_DeliveredAfterTheReconciliation_DoesNotOverwriteTheCount
WorkHub.Tests.ViewModels.ProjectTrashCountOrderingTests.O2_ReverseOrder_TheListingFirst_ThenTheReconciliation_EndsAtTheTrueCount
WorkHub.Tests.ViewModels.ProjectTrashCountOrderingTests.O3_DeactivatedBeforeTheCommit_NoReconciliationRuns_TheDatabaseResultStands
WorkHub.Tests.ViewModels.ProjectTrashCountOrderingTests.O3_DeactivatedWhileTheReconciliationIsHeld_TheOldViewKeepsItsCount_TheNextVisitsShowTheirOwnTruth
WorkHub.Tests.ViewModels.ProjectTrashCountOrderingTests.O3_NavigatingIntoAFolderAndWriting_WhileTheReconciliationIsHeld_KeepsTheNewerCountAndTheSelection
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.APreviewRefusal_ShowsWhy_WithoutADialog
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.ArchivedProject_IsLabelled_InTheConfirmation
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.C21_CancelWhileTheBackupWaitsOnALockedDatabase_TheTimeoutIsShownAsCancelled
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.C21_TheBackupTimesOutOnALockedDatabase_WithoutCancel_TheNoticeSaysTheBackupFailed
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.CancelInTheDialog_NothingIsMadeOrDeleted
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.CancellingAfterPublication_DeletesNothing_AndNamesTheKeptCopy
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.EmptyTrash_ConfirmsTheWholeTrash_ThenTheListIsEmpty
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.OnceDeletingBegan_CancelIsDisabled_ALateCancelIsIgnored_TheCommitIsReported
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.T4_T5_V5_TheConfirmationShowsThePreview_Honestly_ThenTheResultHasNoUndo
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.V1_DeleteNeedsASelection_EmptyTrashNeedsEntries
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.V2_CommittedAfterAnotherProjectWasSelected_TheOldViewChangesNothing
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.V2_CommittedAfterTheUserWentBack_NoNoticeAnywhere_TheTrashCountIsReRead
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.V4_AnOpenEditorOnAPurgedNote_KeepsTheDraft_CopyDraftWorks_SaveAsNewFollowsTheExistingRules
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.V4_APurgedNoteWhoseFolderWasPurgedToo_KeepsTheDraft_SaveAsNewCannotRecreateTheFolder
WorkHub.Tests.ViewModels.ProjectTrashPurgeViewModelTests.V6_C20_AStaleCommit_ShowsWhy_ReloadsTheList_AndNeverReopensTheDialog
WorkHub.Tests.Workspace.ProjectTrashPurgeCrashTests.KilledAtABoundary_TheDatabaseIsEntirelyBefore_APublishedCopyIsValid_TheNextPurgeCompletes(point: "candidate-validated")
WorkHub.Tests.Workspace.ProjectTrashPurgeCrashTests.KilledAtABoundary_TheDatabaseIsEntirelyBefore_APublishedCopyIsValid_TheNextPurgeCompletes(point: "published")
WorkHub.Tests.Workspace.ProjectTrashPurgeCrashTests.KilledAtABoundary_TheDatabaseIsEntirelyBefore_APublishedCopyIsValid_TheNextPurgeCompletes(point: "purge:entries")
WorkHub.Tests.Workspace.ProjectTrashPurgeCrashTests.KilledAtABoundary_TheDatabaseIsEntirelyBefore_APublishedCopyIsValid_TheNextPurgeCompletes(point: "purge:folders:0")
WorkHub.Tests.Workspace.ProjectTrashPurgeCrashTests.KilledAtABoundary_TheDatabaseIsEntirelyBefore_APublishedCopyIsValid_TheNextPurgeCompletes(point: "purge:notes")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A1_SelectedLinkAndNote_ExactlyThoseRowsAndEntriesGo_EverythingElseIsIdentical
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A10_EmptyTrash_OnAnEmptyTrash_IsTrashEmpty
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A11_EmptyTrashConfirmed_ThenEverythingRestoredElsewhere_CommitIsTrashEmpty
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A12_SelectionOrderIsIrrelevant_DifferentRootsWithTheSameClosureDiffer
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A13_EmptyTrashWithIds_IsAProgrammingError
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A2_FolderWithThreeLevels_DeletesChildrenFirst_OneStatementPerDepth_WithTheEntryLast
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A3_DependentsAreIncluded_ListedUnderTheirContainingEntry_AndNotMarkedSelected
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A4_ThreeLevelChain_IsDeletedDeepestFirst
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A5_OnlyADependent_TheContainingEntryKeepsItsRows_AndCanStillBeRestored
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A6_TheMiddleOfAChain_TakesItsDependent_TheOuterEntryKeepsItsOwnRow
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A7_EmptyTrash_RemovesEveryEntryOfThatProjectOnly
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.A8_A9_A10_RequestValidation_PreviewAndCommitAlike_NoPartialPurge
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.ACancellationAfterDeletionBegan_IsIgnored_TheCommitIsReportedAsCommitted(point: "committed")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.ACancellationAfterDeletionBegan_IsIgnored_TheCommitIsReportedAsCommitted(point: "purge:entries")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.ACancellationAfterDeletionBegan_IsIgnored_TheCommitIsReportedAsCommitted(point: "purge:notes")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.ASimulatedCrashDuringTheCopy_LeavesAnOrphanCandidate_TheNextPurgeCleansIt_TheDatabaseIsUnchanged
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.B1_ThePreDeleteCopyIsFullyValidated_Listed_AndHoldsEveryDeletedRowColumnForColumn
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.B10_DailyBackupsAndTheirRetention_NeverTouchPreDeleteCopies
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.B2_AChangeBeforeTheSnapshot_IsStaleInTheSnapshot_NoCopyIsWritten
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.B3_AChangeAfterPublication_TheCommitIsStale_TheValidCopyIsKept
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.B4_AnUnrelatedChangeAfterTheSnapshot_IsNotInTheCopy_RestoringItWouldRevertIt
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.B5_PublishingFailsWithDiskFull_BackupFailed_TheCandidateIsRemoved_NothingDeleted
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.B5_ThePreDeleteLockIsHeld_BackupFailed_NothingDeleted
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C1_EmptyTrash_ANewEntryInTheSameProject_IsStale_AndAFreshPreviewIncludesIt
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C10_TheProjectTrashedElsewhere_ProjectTrashed_CheckedBeforeTheToken
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C11_OnlyAnAncestorWorkspaceFolderTrashedElsewhere_TheStoreRefuses
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C12_P4_ArchivedElsewhere_IsStale_ReconfirmedTheArchivedProjectIsPurged(what: "ancestor")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C12_P4_ArchivedElsewhere_IsStale_ReconfirmedTheArchivedProjectIsPurged(what: "project")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C13_AnAncestorTrashedAndRestoredAgain_SameDisplayedStateAndSet_Proceeds
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C14_T2_ADisplayedNameOrPathChangesElsewhere_IsStale(change: "origin folder moved")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C14_T2_ADisplayedNameOrPathChangesElsewhere_IsStale(change: "origin folder name")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C14_T2_ADisplayedNameOrPathChangesElsewhere_IsStale(change: "project name")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C15_C16_ActiveEditsInTheProject_AndAnyChangeInOtherProjects_DoNotInvalidate
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C17_AnotherWriterHoldsTheDatabase_DatabaseBusy_TheBackupIsKept_TheSameTokenSucceedsLater
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C18_AnOriginChainBeyondTheBound_AncestryUnverified
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C18_AWorkspaceChainBeyondTheBound_AncestryUnverified
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C19_RowsNotMatchingItemCount_TrashDataInconsistent_NothingDeleted
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C2_SelectedEntries_ANewUnrelatedEntry_DoesNotInvalidate
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C21_ALateCancellation_ThenTheDeletionRollsBack_TheTrueFailureIsReported_NeverCancelled
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C21_CancelRequested_ThenPublishingFailsWithDiskFull_Cancelled_TheUnpublishedCandidateIsRemoved
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C21_CancelRequested_ThenThePreDeleteLockIsUnavailable_Cancelled_TheCauseIsLogged
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C21_CancelRequestedWhileTheCopyWaitsForALockedDatabase_TheTimeoutIsReportedAsCancelled_TheCauseIsLogged
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C21_TheCopyWaitsForALockedDatabaseAndTimesOut_WithoutCancellation_BackupFailed
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C3_ADependentPurgedElsewhere_IsStale
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C4_ASelectedIndependentEntryBecomesADependent_IsStale_ReconfirmedItGoesAlone
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C5_C6_NoNewDependentInsideATrashedFolder_RestoreAndRetrashGivesANewId
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C7_OneOfTwoSelectedRestoredElsewhere_EntryNotFound_TheOtherIsIntact
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C8_ASelectedEntryPurgedElsewhere_EntryNotFound
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.C9_EmptyTrash_OneEntryRestoredElsewhere_IsStale
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.Cancelled_AfterPublication_BeforeDeletion_NothingIsDeleted_ThePublishedCopyIsKeptAndNamed(checkpoint: "before-delete")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.Cancelled_AfterPublication_BeforeDeletion_NothingIsDeleted_ThePublishedCopyIsKeptAndNamed(checkpoint: "published")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.Cancelled_BeforeItStarts_NothingIsMadeOrDeleted
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.Cancelled_DuringStaging_TheUnpublishedCandidateIsRemoved_NoCopyIsKept(checkpoint: "candidate-validated")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.Cancelled_DuringStaging_TheUnpublishedCandidateIsRemoved_NoCopyIsKept(checkpoint: "in-snapshot")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.P1_AFailureAfterAnyDeleteStep_RollsEverythingBack_TheBackupIsKept(step: "purge:entries")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.P1_AFailureAfterAnyDeleteStep_RollsEverythingBack_TheBackupIsKept(step: "purge:folders:0")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.P1_AFailureAfterAnyDeleteStep_RollsEverythingBack_TheBackupIsKept(step: "purge:folders:1")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.P1_AFailureAfterAnyDeleteStep_RollsEverythingBack_TheBackupIsKept(step: "purge:folders:2")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.P1_AFailureAfterAnyDeleteStep_RollsEverythingBack_TheBackupIsKept(step: "purge:links")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.P1_AFailureAfterAnyDeleteStep_RollsEverythingBack_TheBackupIsKept(step: "purge:notes")
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.P6_PurgedEntryIdsAreNeverReused
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.P8_AfterPurges_TheSchemaIsStillTheFrozenV9Reference
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.ReadyIsTheOnlySuccessState_RefusalsCarryNoPreview
WorkHub.Tests.Workspace.ProjectTrashPurgeTests.V9_SearchFindsNoPurgedItem_AndStillFindsActiveContent
```

### A.2 Phase 15 (104 entries; Debug and Release)

Source: the historical targeted run `work\phase15-limit32\runs\targeted-Release.trx` (names only; that run was blocked by Smart App Control). Scope as recorded: the Phase 15 classes plus the `Phase13AUiContractTests` and `TrashSchemaTests` regressions.

```text
WorkHub.Tests.Architecture.Phase13AUiContractTests.BreadcrumbAndContentActions_ShareOneWrappingRow_AndEveryActionStaysAccessible
WorkHub.Tests.Architecture.Phase13AUiContractTests.BuiltExecutable_CarriesTheSameIconFrames
WorkHub.Tests.Architecture.Phase13AUiContractTests.ContextualShowAndHide_AffectOnlyTheToolbarOfThatMenu
WorkHub.Tests.Architecture.Phase13AUiContractTests.EachCommand_UsesOneIcon_AcrossToolbarsAndMenus
WorkHub.Tests.Architecture.Phase13AUiContractTests.EveryReferencedIcon_Exists
WorkHub.Tests.Architecture.Phase13AUiContractTests.Header_HidesTheRoutineStatus_AndKeepsTheTestRootIndicator
WorkHub.Tests.Architecture.Phase13AUiContractTests.HiddenTreeOrContentToolbar_LeavesACompactMore_WithEveryActionOfThatToolbar
WorkHub.Tests.Architecture.Phase13AUiContractTests.Ico_HasEveryRequiredFrame_At32BitsPerPixel
WorkHub.Tests.Architecture.Phase13AUiContractTests.IconDictionary_HoldsOnlyVectorDrawings
WorkHub.Tests.Architecture.Phase13AUiContractTests.IconOnlyControls_HaveAccessibleNamesAndTooltips
WorkHub.Tests.Architecture.Phase13AUiContractTests.Library_IsDockedAtTheBottom_BeforeTheTree
WorkHub.Tests.Architecture.Phase13AUiContractTests.NewShortcuts_DoNotCollideWithExistingBindings
WorkHub.Tests.Architecture.Phase13AUiContractTests.NoFontGlyphIcons_RemainInTheApp
WorkHub.Tests.Architecture.Phase13AUiContractTests.OnlyTheActionGroupIsHideable_MoreAndInfoAlwaysStay
WorkHub.Tests.Architecture.Phase13AUiContractTests.Project_UsesTheIconForTheExecutable_AndShipsItForTheWindow
WorkHub.Tests.Architecture.Phase13AUiContractTests.SettingsWorkspacePage_HasOneClearlyNamedCheckboxPerToolbar
WorkHub.Tests.Architecture.Phase13AUiContractTests.SharedButtonStyles_HaveASeparateKeyboardFocusRing_AndPressedAndDisabledStates
WorkHub.Tests.Architecture.Phase13AUiContractTests.StatusCreatedAndUpdated_AreSeparateWrappingUnits_EachKeepingItsLabelWithItsValue
WorkHub.Tests.Architecture.Phase13AUiContractTests.Strip_WrapsInsteadOfTrimmingTheDates
WorkHub.Tests.Architecture.Phase13AUiContractTests.ThreeToolbars_EachFollowOnlyTheirOwnPreference_AndNothingElseIsHidden
WorkHub.Tests.Architecture.Phase13AUiContractTests.TreeExpander_IsADrawnChevron
WorkHub.Tests.Architecture.Phase13AUiContractTests.TreeRows_KeepTheFullWidthRowAndTheExistingIndentation
WorkHub.Tests.Architecture.Phase15UiContractTests.CopyAndMove_SitNextToMoveTo_InTheToolbarTheMoreMenuAndTheContextMenu
WorkHub.Tests.Architecture.Phase15UiContractTests.CrossProjectDialog_CancelIsFocused_AndIsBothTheEnterAndTheEscDefault_ConfirmIsNot
WorkHub.Tests.Architecture.Phase15UiContractTests.CrossProjectDialog_TheDestinationNameBindsImmediately_WithoutADelay
WorkHub.Tests.Architecture.Phase15UiContractTests.NoKeyboardShortcutIsAdded_ForCopyOrMoveToAnotherProject
WorkHub.Tests.Architecture.Phase15UiContractTests.TheDestinationNotice_OffersOpenDestinationAndDismiss_AndNoUndo
WorkHub.Tests.Persistence.TrashSchemaTests.CrossProjectMarkedInsert_IsRejected_ForEveryContentKind
WorkHub.Tests.Persistence.TrashSchemaTests.CrossProjectMarkerUpdate_IsRejected_ForEveryContentKind
WorkHub.Tests.ViewModels.CrossProjectDestinationTests.U5_OpenDestination_OnACopyTrashedMeanwhile_SaysSo_AndOpensNothingElse
WorkHub.Tests.ViewModels.CrossProjectDestinationTests.U5_OpenDestination_RevealsTheCopyWhereItIsNow_EvenAfterItWasMovedElsewhere
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.R2_ARefreshAfterASourceRename_UpdatesTheSourceName_AndKeepsTheDestinationNameTheUserTyped
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.R2_RenamedAfterReadyButBeforeConfirm_TheMoveIsStale_NoCopyAndNoTrashEntry(what: "folder, custom name")
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.R2_RenamedAfterReadyButBeforeConfirm_TheMoveIsStale_NoCopyAndNoTrashEntry(what: "folder, default name")
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.R2_RenamedAfterReadyButBeforeConfirm_TheMoveIsStale_NoCopyAndNoTrashEntry(what: "source project")
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.R2_RenamedInAnotherWindowBeforeThePreviewRead_TheDialogShowsTheNewNames_AndConfirmsThatSnapshot
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.R2_WhileANewPreviewLoads_ConfirmIsDisabled_AndALateOlderResultNeverReplacesItOrItsToken
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U1_WhileTheCommitIsPending_TheCommandsAreDisabled_AndARepeatedInvocationIssuesNoSecondCall
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U2_AMoveCommittedAfterAnotherProjectWasSelected_TheOldViewChangesNothing
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U2_AMoveCommittedAfterTheUserNavigated_ShowsNothing_TheCountIsReRead_TheSelectionStays
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U3_Copy_LeavesTheSourceListingUnchanged
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U3_U4_Move_RemovesTheRow_RaisesTrashCount_ShowsOpenDestination_AndOffersNoUndo
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U4_AnEarlierMoveToTrashUndo_IsWithdrawnWhenTheWriteStarts_AndNoUndoReplacesIt
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U5_OpenDestination_AsksForTheNewRootByKindAndId_AndNavigationClearsTheNotice
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U6_AnOpenEditorOnAMovedNote_KeepsTheDraft_AndNeverWritesTheCopy
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U7_AStaleCommit_ShowsWhy_WritesNothing_AndIsNeverResubmitted
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U7_CancelInTheDialog_WritesNothing_AndShowsNoNotice
WorkHub.Tests.ViewModels.CrossProjectViewModelTests.U7_TheDialog_ShowsCountsSkippedItemsAndPaths_AndAConflictOffersASuggestionThatMustBeConfirmed
WorkHub.Tests.Workspace.CrossProjectStoreTests.R1_ARenameTogetherWithATypedRefusal_ReportsTheTypedRefusalFirst
WorkHub.Tests.Workspace.CrossProjectStoreTests.R1_ThePreviewReportsTheSourcesCurrentNames_AndTheTokenChangesWithThem
WorkHub.Tests.Workspace.CrossProjectStoreTests.R1_TheSourceFolderRenamedAfterAReadyPreview_TheMoveIsStale_NoCopyAndNoEntry(customName: False)
WorkHub.Tests.Workspace.CrossProjectStoreTests.R1_TheSourceFolderRenamedAfterAReadyPreview_TheMoveIsStale_NoCopyAndNoEntry(customName: True)
WorkHub.Tests.Workspace.CrossProjectStoreTests.R1_TheSourceProjectOrALinkRenamedAfterAReadyPreview_IsStale(what: "link")
WorkHub.Tests.Workspace.CrossProjectStoreTests.R1_TheSourceProjectOrALinkRenamedAfterAReadyPreview_IsStale(what: "project")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S1_CopyFolder_CopiesExactlyTheActiveSubtree_WithNewIds_AndLeavesTheSourceUnchanged
WorkHub.Tests.Workspace.CrossProjectStoreTests.S1_CopyLink_WhoseNameExistsAtTheTarget_IsAllowed
WorkHub.Tests.Workspace.CrossProjectStoreTests.S1_CopyNote_KeepsTitleContentAndCreatedAt_AtRevision1
WorkHub.Tests.Workspace.CrossProjectStoreTests.S10_ExactlyAtThePayloadBound_IsReady_AndCommits
WorkHub.Tests.Workspace.CrossProjectStoreTests.S10_OneByteAddedAfterAReadyPreview_TheCommitIsTooLarge_NotStale
WorkHub.Tests.Workspace.CrossProjectStoreTests.S10_OneByteOverThePayloadBound_IsTooLarge_InThePreviewAndUnderTheLock_AndWritesNothing
WorkHub.Tests.Workspace.CrossProjectStoreTests.S10_ThePayloadBound_Is32MiB_And10000Rows
WorkHub.Tests.Workspace.CrossProjectStoreTests.S11_ASourceTreeAndADestinationValidAlone_ButTooDeepOnceGrafted_AreRefused_DepthExceeded
WorkHub.Tests.Workspace.CrossProjectStoreTests.S11_TheDestinationMovedDeeperAfterAReadyPreview_TheCommitIsDepthExceeded_NotStale
WorkHub.Tests.Workspace.CrossProjectStoreTests.S3_AFailureAtAnyStage_RollsBothProjectsAndTheirTrashBack(step: "cross:folders")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S3_AFailureAtAnyStage_RollsBothProjectsAndTheirTrashBack(step: "cross:links")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S3_AFailureAtAnyStage_RollsBothProjectsAndTheirTrashBack(step: "cross:notes")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S3_AFailureAtAnyStage_RollsBothProjectsAndTheirTrashBack(step: "trash:entry")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S3_AFailureAtAnyStage_RollsBothProjectsAndTheirTrashBack(step: "trash:folders")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S3_AFailureAtAnyStage_RollsBothProjectsAndTheirTrashBack(step: "trash:links")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S4_RestoringTheMovedSource_BringsItBack_AndLeavesTheCopyUnchanged
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "InvalidNameControl")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "InvalidNameEmpty")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "InvalidNameLong")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "NameConflictCase")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "NameConflictWide")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "SameProjectFolder")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "SameProjectRoot")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "SourceNotFound")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "SourceProjectTrashed")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "SourceTrashed")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "TargetFolderNotFound")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "TargetFolderTrashed")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "TargetFolderWrongProject")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "TargetProjectNotFound")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "TargetProjectTrashed")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S5_S9_EveryTypedRefusal_InPreviewAndCommit_WritesNothing(case: "TargetUnderTrashedFolder")
WorkHub.Tests.Workspace.CrossProjectStoreTests.S6_AConflictOffersASuggestion_TheConfirmedNameIsValidatedTrimmedAndBound
WorkHub.Tests.Workspace.CrossProjectStoreTests.S8_ArchivedTargets_AreAllowed_AndKeepTheirArchiveState(underArchivedFolder: False)
WorkHub.Tests.Workspace.CrossProjectStoreTests.S8_ArchivedTargets_AreAllowed_AndKeepTheirArchiveState(underArchivedFolder: True)
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "destination ancestor renamed")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "destination folder renamed")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "destination Project archived")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "destination Project renamed")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "new note inside the subtree")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "skipped item restored")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "source descendant reparented (same Ids and counts)")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "source descendant trashed")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "source link target edited")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "source note content edited")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "source note moved within the subtree")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T1_AChangeToWhatIsShownOrCopied_MakesTheConfirmationStale_AndWritesNothing(change: "source root moved")
WorkHub.Tests.Workspace.CrossProjectStoreTests.T2_ATypedRefusalAppearingAfterThePreview_IsReportedBeforeStale
WorkHub.Tests.Workspace.CrossProjectStoreTests.T4_AnotherWriterHoldsTheLock_DatabaseBusy_NothingWritten_ANewConfirmationLaterSucceeds
WorkHub.Tests.Workspace.CrossProjectStoreTests.T5_TheTokenIsDeterministic_AndBindsModeDestinationAndName
```

### A.2m Phase 15 measurements (Release, `WORKHUB_FEASIBILITY=1`)

`Measure_32MiBPayload_CopyThenMove` is a criterion (with lock-hold time); `Measure_10000Rows_CopyThenMove` is record-only.

```text
WorkHub.Tests.Workspace.CrossProjectMeasurementTests.Measure_10000Rows_CopyThenMove
WorkHub.Tests.Workspace.CrossProjectMeasurementTests.Measure_32MiBPayload_CopyThenMove
```

### A.3a D10 settings-ui (11 methods / 17 results; Debug and Release)

Copied unchanged from the kit (snapshot `b1965a7e`). Format: `<result count> <Namespace.Class.Method>`.

```text
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.Cancel_WritesNothing
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.FailedUiSave_ShowsTheError_AndKeepsTheDialogOpen
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.NoChange_SendsNoRepository_AndLeavesEveryValueAsOnDisk
3 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.OneToolbar_KeepsTheOtherToolbarsAndAutosaveAnotherInstanceSavedAfterTheDialogOpened
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.RepositoryEditWithToolbarAndAutosave_InvalidIsRefused_AndNoUiChangeIsWritten
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.RepositoryEditWithToolbarAndAutosave_ValidIsSavedInOneCommit
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.RepositoryEditedThenRestoredToTheOpenedValue_IsNotAnEdit_AndKeepsTheNewerRepository
3 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.ToolbarAndAutosave_AreSavedInOneCommit_AndTheNewerRepositoryIsKept
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.ToolbarOnly_ExplicitSave_StillReplacesAnUnreadableFile_KeepingACopy
3 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.ToolbarOnly_KeepsTheRepositoryAnotherInstanceSavedAfterTheDialogOpened
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.TwoToolbars_SaveExactlyThoseTwoKeys_AndKeepTheNewerRepository
```

### A.3b D10 settings-group (100 methods / 138 results; Debug and Release)

Copied unchanged from the kit (snapshot `b1965a7e`). Format: `<result count> <Namespace.Class.Method>`.

```text
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.ExistingFile_IsNeverFilledWithTheInitialConfiguration_EvenWhenEmpty
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.InitialFile_ContainsOnlyTheApprovedHost_AndNoSecrets
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.InvalidJson_UsesDefaultsInMemoryAndLeavesFileUntouched
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.JsonNull_IsTreatedAsInvalid
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.MissingFile_IsCreatedWithTheApprovedInitialConfiguration
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.PartialFile_FillsMissingAndNullSectionsWithDefaults
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.Save_LeavesNoTemporaryFiles
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.Save_OverUnreadableFile_PreservesTheOldFileFirst
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.SavedValues_SurviveReload
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.UnreadableFile_UsesNeutralDefaultsInMemory_NotTheInitialHosts
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.Version1File_IsUpgradedInMemoryWithoutRewritingTheFile
1 WorkHub.Tests.Settings.JsonSettingsStoreTests.WrongValueType_IsTreatedAsInvalid
1 WorkHub.Tests.Settings.NotesAutoSaveSettingsTests.A1a_ExistingUiNotes_IsKeptWithItsUnknownMember_AndEveryOtherValueIsUnchanged
1 WorkHub.Tests.Settings.NotesAutoSaveSettingsTests.A1b_MissingUiNotes_ReadsOff_AndTheSaveCreatesItWithOnlyAutosave_KeepingEverythingElse
1 WorkHub.Tests.Settings.NotesAutoSaveSettingsTests.SettingsDialog_ARealRepositoryEdit_StillUsesTheRepositorySaveWithItsValidation
1 WorkHub.Tests.Settings.NotesAutoSaveSettingsTests.SettingsDialog_OnlyAutosaveChanged_KeepsRepositoryValuesSavedByAnotherInstanceAfterTheDialogOpened
1 WorkHub.Tests.Settings.NotesAutoSaveSettingsTests.SettingsDialog_WritesTheValueOnlyWhenChanged_AndANewFileDefaultsToOff
1 WorkHub.Tests.Settings.RepositorySettingsTests.CustomTargetOnlyUsage_DoesNotRequireHostOrPrefix
1 WorkHub.Tests.Settings.RepositorySettingsTests.Defaults_HaveNoIssuesWhenNothingIsInUse
1 WorkHub.Tests.Settings.RepositorySettingsTests.DraftEdits_DoNotTouchCurrentOrDisk_UntilSaved
7 WorkHub.Tests.Settings.RepositorySettingsTests.MalformedValues_AreErrors
1 WorkHub.Tests.Settings.RepositorySettingsTests.MissingTortoiseExecutable_HasTheExpectedMessage
1 WorkHub.Tests.Settings.RepositorySettingsTests.MissingValuesForTypesInUse_AreWarningsNotErrors
1 WorkHub.Tests.Settings.RepositorySettingsTests.Save_PersistsAndUpdatesCurrent_AndSurvivesReload
1 WorkHub.Tests.Settings.RepositorySettingsTests.Save_WithErrors_PersistsNothing
1 WorkHub.Tests.Settings.RepositorySettingsTests.Save_WithOnlyWarnings_Succeeds
1 WorkHub.Tests.Settings.RepositorySettingsTests.UnusedTypes_DoNotProduceIssues
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.Cancel_WritesNothing
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.FailedUiSave_ShowsTheError_AndKeepsTheDialogOpen
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.NoChange_SendsNoRepository_AndLeavesEveryValueAsOnDisk
3 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.OneToolbar_KeepsTheOtherToolbarsAndAutosaveAnotherInstanceSavedAfterTheDialogOpened
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.RepositoryEditWithToolbarAndAutosave_InvalidIsRefused_AndNoUiChangeIsWritten
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.RepositoryEditWithToolbarAndAutosave_ValidIsSavedInOneCommit
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.RepositoryEditedThenRestoredToTheOpenedValue_IsNotAnEdit_AndKeepsTheNewerRepository
3 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.ToolbarAndAutosave_AreSavedInOneCommit_AndTheNewerRepositoryIsKept
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.ToolbarOnly_ExplicitSave_StillReplacesAnUnreadableFile_KeepingACopy
3 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.ToolbarOnly_KeepsTheRepositoryAnotherInstanceSavedAfterTheDialogOpened
1 WorkHub.Tests.Settings.SettingsDialogUiSaveTests.TwoToolbars_SaveExactlyThoseTwoKeys_AndKeepTheNewerRepository
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.ChangedRaisedOffTheUiThread_IsMarshalledToTheViewModelsContext
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.DialogWithAChangedToggle_SavesTheDialogValue
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.DialogWithAnUnchangedToggle_DoesNotOverwriteAToolbarValueSavedAfterItOpened
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.LockHeldByAnotherProcess_FailsAfterTheTimeout_AndChangesNothing
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.OverlappingRepositoryAndUiSaves_AreSerialized_AndBothArePersisted
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.PreferenceViewModel_ShowsOnlyTheSavedValue_AndReportsFailures
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.RepositorySave_ReplacesTheTypedValues_AndKeepsUnknownMembersInsideRepository
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.StaleCurrent_AfterAnotherProcessSaves_KeepsTheirChange_AndCurrentIsTheSavedDocument
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.UiSave_KeepsEveryOtherMember_IncludingUnknownOnesInsideTheEditedSection
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.UnreadableFile_IsNeverReplacedByTheQuickToolbarSave
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.UnreadableFile_TheExplicitDialogSave_ReplacesItAndKeepsACopy
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.WriteFailure_IsReported_CurrentIsUnchanged_AndOnlyItsOwnTempFileIsRemoved
1 WorkHub.Tests.Settings.SettingsSaveCoordinationTests.WrongTypes_CountAsUnreadable_ForBothSaveKinds
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A10_LargerThanItsMonitor_IsShrunkToTheWorkAreaAndMovedInside
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A11_MaximizedWithValidBounds_OnTheLeftMonitor_AppliesTheBoundsThenMaximizes
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A11b_MaximizedWithInvalidBounds_GivesDefaults_NotMaximized
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A12_DeviceWorkAreaWithA150PercentTransform_IsConvertedToDips
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A1_InsideThePrimary_IsUsedAsSaved
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A2_AMonitorLeftOfThePrimary_NegativeLeftIsAccepted
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A3_AMonitorAboveThePrimary_NegativeTopIsAccepted
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A4a_ZeroLeftAndTop_AreValid
5 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A4b_AnInvalidLeftOrTop_GivesDefaults
14 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A4c_AnInvalidWidthOrHeight_GivesDefaults
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A4c_TheMinimumSize_IsValid
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A4d_NeverSaved_GivesDefaults
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A5_TheSavedMonitorIsNoLongerConnected_GivesDefaults
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A6_OnlyAHundredDipOfTheStripIsVisible_GivesDefaults
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A7_Exactly120By32DipOfTheStripVisible_IsUsed_EvenWithTheBodyOffScreen
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A8_OnlyTwentyDipOfTheStripHeightIsInside_GivesDefaults
1 WorkHub.Tests.Settings.WindowPlacementPolicyTests.A9_AStripSplitSixtyAndSixtyAcrossTwoMonitors_GivesDefaults_PerMonitorNotSummed
6 WorkHub.Tests.Settings.WindowPlacementPolicyTests.L10_OnlyTheExactValueWorkspace_OpensWorkspace
1 WorkHub.Tests.Settings.WindowStateSaverTests.D12_TheBudgetIsStillValidAtTheLastCheck_TheWriteStarts_AndCompletesPastTheBudget
1 WorkHub.Tests.Settings.WindowStateSaverTests.D12_TheBudgetRunsOutWhileTheWriteIsPrepared_AfterTheLockWasTaken_NoWriteNoReplace_ByteIdentical_OneLog
1 WorkHub.Tests.Settings.WindowStateSaverTests.D12_UtcJumpsBack_AfterTheLockWasTaken_TheLastCheckStillDropsTheSave_ByteIdentical_OneLog
1 WorkHub.Tests.Settings.WindowStateSaverTests.D12_UtcJumpsBack_WhileTheLockWaitUsesUpTheMonotonicBudget_WritingNeverStarts_ByteIdentical_OneLog
1 WorkHub.Tests.Settings.WindowStateSaverTests.D12_UtcJumpsForward_DuringTheLockWaitAndBeforeTheLastCheck_TheSaveIsNotDroppedEarly
1 WorkHub.Tests.Settings.WindowStateSaverTests.L1_ABlockedClose_SavesNothing_ALaterSuccessfulClose_SavesTheLaterBounds
1 WorkHub.Tests.Settings.WindowStateSaverTests.L2_AnotherClosingHandlerCancels_SavesNothing
1 WorkHub.Tests.Settings.WindowStateSaverTests.L3_TriggerA_ThenTriggerBInsideAppLifetimeShutdown_OneSnapshotAndOneUpdate_FromTriggerA
1 WorkHub.Tests.Settings.WindowStateSaverTests.L4_TriggerB_ThenTriggerA_OneSnapshotAndOneUpdate_FromTriggerB
3 WorkHub.Tests.Settings.WindowStateSaverTests.L5_AFailedSave_IsLoggedOnce_TheCloseContinues_NoRetry
1 WorkHub.Tests.Settings.WindowStateSaverTests.L6_TheBudgetRunsOutWhileWaitingForTheLock_DroppedBeforeWriting_ByteIdentical_OneLog_NoRetry
1 WorkHub.Tests.Settings.WindowStateSaverTests.L6b_TheGateIsHeldByAToolbarSave_TheWindowSaveReturnsAtOnce_NoUpdate_OneLog_NoRetry
1 WorkHub.Tests.Settings.WindowStateSaverTests.L6c_TheClockPassesTheDeadlineWhileTheTempFileIsWritten_TheWriteCompletes
1 WorkHub.Tests.Settings.WindowStateSaverTests.NoWindowYet_NothingIsSaved_AndALaterTriggerStillSaves
1 WorkHub.Tests.Settings.WindowStateSaverTests.TheBudgetGivenToTheStore_IsThreeSeconds_StartedAtTheSnapshot_OnTheSaversClock
1 WorkHub.Tests.Settings.WindowStateSettingsTests.L8_ARelaunchedProcessPeeks_TheStateSavedBeforeItsStart
1 WorkHub.Tests.Settings.WindowStateSettingsTests.L9_TwoSavers_TheLastSuccessfulSaveWins
1 WorkHub.Tests.Settings.WindowStateSettingsTests.S1_TheUiSave_ChangesOnlyTheWindowMembersAndTheTab_EverythingElseKeepsItsValue
1 WorkHub.Tests.Settings.WindowStateSettingsTests.S2_TheShellNeverReachedReady_TheTabStaysAsSaved_TheBoundsAreWritten
1 WorkHub.Tests.Settings.WindowStateSettingsTests.S3_AnUnreadableFile_IsRefused_ByteIdentical_NoTempFileLeft
1 WorkHub.Tests.Settings.WindowStateSettingsTests.S4_TheLockIsHeldByAnotherHandle_LockTimeout_ByteIdentical_WithinTheTimeout
1 WorkHub.Tests.Settings.WindowStateSettingsTests.S5_AnotherWindowSavedRepositoryAndToolbar_ThenThisWindowCloses_BothAreKept
1 WorkHub.Tests.Settings.WindowStateSettingsTests.S6_ThePeek_CreatesAndChangesNothing
1 WorkHub.Tests.Settings.WindowStateSettingsTests.S7_AVersion1File_IsUpgradedExactlyAsAToolbarSaveUpgradesIt
1 WorkHub.Tests.Settings.WorkspaceToolbarPreferencesTests.AllHidden_IsRestoredFromTheSettingsDialog
1 WorkHub.Tests.Settings.WorkspaceToolbarPreferencesTests.Dialog_SavesOnlyTheTogglesChangedInIt
1 WorkHub.Tests.Settings.WorkspaceToolbarPreferencesTests.ExistingShowSelectionToolbarFalse_StillHidesOnlyTheSelectionToolbar
1 WorkHub.Tests.Settings.WorkspaceToolbarPreferencesTests.MissingProperties_DefaultToShown_ForAllThreeToolbars
1 WorkHub.Tests.Settings.WorkspaceToolbarPreferencesTests.QuickSave_OfAnyToolbar_RefusesAnUnreadableFile_AndChangesNothing
1 WorkHub.Tests.Settings.WorkspaceToolbarPreferencesTests.SavingOneToolbar_NeverOverwritesAnotherToolbarSavedByAnotherInstance
3 WorkHub.Tests.Settings.WorkspaceToolbarPreferencesTests.SavingOneToolbar_WritesOnlyItsProperty_AndKeepsUnknownWorkspaceMembers
```
