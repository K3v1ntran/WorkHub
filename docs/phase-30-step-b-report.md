# WorkHub Phase 30 step B report: Phase 16–23 on Windows local at `5e77157`

Status: **step B complete, awaiting Codex review.** Nothing in this report changes a status by itself. No product code was
changed, and there was no merge, `main` push, tag or release. Product defects found here are recorded, not fixed (P30-Q5 (a)).

- **Verification SHA:** `5e771575decd71e9e2de5b8ea657033d265b96df` (Phase 14 follow-up, step A §12), in the clean worktree
  `C:\WorkHubTest11\wt-p30-5e77157`. Report branch `codex/phase-30-roadmap` at `d419afa33780b2ac58b1d5a39875c168cd05e63d` before
  the first step B commit and at `4fafa8d1d1a36232c723715189195714d3377a58` before the Alt+F4 supplement (§10.1); `origin/main` at `74266fa04d9e647388e7ad9f54d0f50e93c1b646`. The local `Directory.Build.props` diff of the main checkout
  is not in the worktree and not in this commit.
- **Acceptance criteria:** `docs/phase-30-proposal.md` Revision 2 (§3 table, step B list) and each phase's original acceptance
  document (Phase 16–23 proposals in the local Codex `outputs\` folder; Phase 17–20 kits where they exist).
- **Evidence root (outside the repository):** `C:\WorkHubTest11\evidence\p30-stepB-5e77157\` (written `<B>` below): `lists\` and
  `recon\` (TRX reconciliation), `gui\lib\` (shared driver, lock holder), `gui\p16` … `gui\p23` (one `evidence-gui.txt` per phase,
  the scripts, window-only images). The TRX are the step A runs at the same SHA in `C:\WorkHubTest11\evidence\p30-verify-5e77157\full\`
  (written `<V>`).
- **Test data:** only fake profiles under `C:\WorkHubTest11\roots\p30-b-*`, started through the worktree's
  `tools\dev\Start-WorkHubIsolated.ps1`. Before any input the driver checked the process's executable path and exact `--data-root`
  (Win32_Process) and that a WorkHub window was the foreground window; a click was sent only if the point hit-tests to that process.
  Images are PrintWindow captures of WorkHub windows only.

## 1. Summary

| Phase | Mandatory cases (step B) | Result at `5e77157` | Proposed acceptance |
| --- | --- | --- | --- |
| 16 | W1–W10 (10) | 9 PASS, **W2 `PENDING (host)`** | **not verified**: W2 needs a monitor to the left of the primary |
| 17 | G1–G8, C1 (9) | 8 PASS, **G5 FAIL** | **stays open**: G5 FAIL; **P3 FAIL** on performance (step A §7, not re-run) |
| 18 | N1–N9 (9) | 9 PASS | **verified at `5e77157`** |
| 19 | G1–G9 (9) | 8 PASS, **G3 FAIL** | **not verified**: G3 |
| 20 | GU1–GU10 (10) | 9 PASS, **GU3 FAIL** | **not verified**: GU3 |
| 21 | GT1–GT6 (6) | 6 PASS | **verified at `5e77157`** |
| 22 | GD1–GD6, GD8 Delete (7) | 7 PASS | **verified at `5e77157`** (GD7 `N/A`; GD8 Rename → GP3-R; GD8 Delete Alt+F4 by SendInput in §10.1) |
| 23 | GP1, GP2, GP3-D, GP3-R (4) | 4 PASS | **verified at `5e77157`** (GP1, GP2, GP3-D Alt+F4 by SendInput in §10.1) |

Totals over the 64 mandatory cases: **60 PASS, 3 FAIL** (Phase 17 G5, Phase 19 G3, Phase 20 GU3), **1 `PENDING (host)`** (Phase 16 W2). Not counted: W11 (optional, not run), Phase 17 G9 and Phase 18 D8 (record-only,
recorded), GD7 (conditional, `N/A`, §9.1), GD8 Rename control (`SUPERSEDED → GP3-R`, counted in Phase 23).

Step A conclusions are unchanged: Phase 14 verified at `5e77157`, Phase 15 at `732eb67`, D10 at `6f58807`; Workspace permanent-delete
conditions 3–4 stay open.

## 2. Builds used

| Build | Source | Use | SHA-256 |
| --- | --- | --- | --- |
| Release `5e77157` | clean worktree `C:\WorkHubTest11\wt-p30-5e77157`, `src\WorkHub.App\bin\Release\net10.0-windows\` | every GUI case | `WorkHub.exe` `037EB1DBBC15F4AE3E0D51F16536B02C16DAED430151591ECB8992A0875EDB47`; `WorkHub.dll` `4AF69F5FBF1B5DAE0041608EB34D3D1082EDC083A2B1A24493BBE730FDDE8493` |
| `2adeab7` (schema v8), Release | `git archive` into `C:\WorkHubTest11\scratch-p30b\` | Phase 17 G7: produce the v8 backup | `WorkHub.dll` `98C0888D…5187` |
| `dc7169a` (`dc7169afe71acff431158676ad4dcb6c634b9c14`, schema v9), Release | same | Phase 17 G7 v9 backup; **C1** | `WorkHub.dll` `5A30CFCB…B3AB` |
| `7aecdab` (`7aecdab6158bba1810250b5f9433c167afea1537`), Release, 0 warnings / 0 errors | `scratch-p30b\7aecdab` | Phase 18 N9 comparison | `WorkHub.dll` `B9078083…2ABE` |

Old builds were started only through their own tree's guarded launcher. Their `WorkHub.exe` apphosts all hash `03C27CFE…239A`. Full
hashes are in each phase's `evidence-gui.txt`.

## 3. Automated criteria: TRX reconciliation (same SHA)

Source: full Debug and full Release TRX at `5e77157` (`<V>\full\full-Debug.trx`, `full-Release.trx`). Both have 3,015 total,
3,008 passed, 0 failed and 7 skipped (the 7 opt-in measurement names, P3 included), exit 0. Each phase's expected list
(`<B>\lists\expected-*.txt`, from the phase's report or proposal) was reconciled by full test name against both TRX
(`<B>\recon\recon-*-full{Debug,Release}.tsv`). "Extra" = further passed results in the same test classes, outside the list.

| List | Expected entries | Matched-passed (Debug = Release) | Missing | Extra (passed) |
| --- | --- | --- | --- | --- |
| Phase 16 | 69 | 69 | 0 | 31 |
| Phase 17 | 68 | 67 | **1**: `ProjectTagsEditorViewModelTests.TwoEditors_SavedOneAfterTheOther_TheLastSaveDecidesTheWholeSet` | 36 |
| Phase 18 | 31 (+ 89 settings list) | 31 (+ 89) | 0 | 0 |
| Phase 19 | 215 | 215 | 0 | 5 |
| Phase 20 | 187 | 187 | 0 | 5 |
| Phase 21 (incl. TE7, TE8, TE8b, R1–R4) | 57 | 57 | 0 | 24 |
| Phase 22 | 46 | 45 | **1**: `ManageTagsDeleteViewModelTests.TD_VM14_Control_RenameKeepsItsCloseBehaviour_WindowCloseNotRefusedWhileItsApplyRuns` | 18 |
| Phase 23 | 10 | 10 | 0 | 19 |

The two missing names were replaced by approved later contracts. The replacements passed in both TRX:

- **Phase 17 `TwoEditors…` → Phase 21 R2a** (`7e4ac51`): `TagRenameStoreTests.R2a_ABaselineThatDiffersOnlyInSpelling_RefusesTheWholeSave_ANullBaselineKeepsPhase17Behaviour`.
  The "last save decides the whole set" behaviour (Phase 17 D8 / G6a) is superseded by the tag baseline check. The GUI side is §5 G6a.
- **Phase 22 `TD_VM14` → Phase 23 `TP_R14`** (`c3d9f04`): `ManageTagsDeleteViewModelTests.TP_R14_Control_RenameWrite_WindowCloseRefusedWhileItsApplyRuns_AllowedAfter`.
  This is the Phase 23 proposal's §0 rule: the Rename close behaviour changed, and GD8's Rename control is verified as GP3-R.

Phase 21: TE7 (2 results), TE8, TE8b and R3 (5 contract tests) are matched-passed. R2a is matched-passed as well. R1 and R2 are the
Phase 17 and Phase 19/20 regression lists, matched-passed above. R4 is the two full suites themselves. Phase 22 TD-VM9, TD-VM10 and
TD-VM11 passed in both TRX (§9.1).

## 4. B1 Phase 16 (W1–W10; `<B>\gui\p16\`, root `p30-b-p16`)

| Case | Status | Evidence |
| --- | --- | --- |
| W1 | PASS | Moved and resized to 2100,120 1200×800 on display 2, Workspace tab, closed. The restart had the same bounds and tab. |
| W2 | **PENDING (host)** | Displays: DISPLAY1 primary at X=0, DISPLAY2 at X=2400. No monitor has a negative X, so there is no monitor to the left. |
| W3 | PASS | `left` −20000 in `settings.json` gave defaults, centred on the primary (centre 960.5,510 = work-area centre). On the first start the window opened centred on display 2, which held the cursor; that is the WPF CenterScreen default and is recorded. |
| W4 | PASS | A closed at 60,40 1200×800, then B at 600,150 1300×850. The next start used B's bounds. |
| W5 | PASS | `settings.json.lock` was held by the script. The close finished 2,178 ms after the request, `settings.json` bytes were unchanged, there were no temp files, and the log had exactly one "Window state not saved: settings.json is locked by another WorkHub window." |
| W6 | PASS | Window 2 hid the tree toolbar, then window 1 closed. `showTreeToolbar: false` was kept and window 1's bounds were saved (1024×672 DIP at 125 %). |
| W7 | PASS | B = 700,200 1150×760 was saved. Then the window moved to X and a daily-backup Restore ran with a real click on "Restore and restart". The relaunched window opened with X, the state the relaunching process saved before its start (criterion's alternative). After it closed at C, the next start used C. Integrity ok. |
| W8 | PASS | Three launchers in two groups were marked by toolbar, context menu and More. Favorites listed them in order (window image `w8-favorites-rows.png`), Open launched the folder target inside the test root, and Remove from Favorites kept the launcher in Tools. `UpdatedAt` was unchanged. |
| W9 | PASS (attempt 2) | The confirmation read `Delete "Build server" from the group "Tools"?`, contrasted Remove from Favorites, and had focus on Cancel. After Delete, Favorites disappeared and Tools was selected (`w9-*.png`). Attempt 1 was void because its setup left two favorites. |
| W10 | PASS | Window 2 deleted the Tools, Docs and Ops groups, then window 1 removed the last favorite. Afterwards Owner had no groups, the Repository group SVN ORACLE was shown, and the launcher list was absent (`w10-window1-after.png`). |

Observations, not failures: in W8 the UIA name of the tools folder row reads "ToolsFolder", without a space. In W10 no transient
"no longer" message was seen.

## 5. B2 Phase 17 (G1–G8, C1; G9 record; `<B>\gui\p17\`, `<B>\gui\p17g7\`)

| Case | Status | Evidence |
| --- | --- | --- |
| G1 | PASS | Info shows Infra and Client A. Search `client` finds "Portal G1 / Project · Workspace / Tag: Client A". |
| G2 | PASS | "Already tagged “Infra”." is shown. Info shows Infra, Ops. |
| G3 (incl. G3a, G3b) | PASS | A 41-character tag gives "A tag must be at most 40 characters."; a 21st tag is refused; the DB is unchanged. G3a: `Ops` typed without Enter, then Save, saves it (Info and DB). G3b: an invalid unentered tag keeps the dialog open with the error and a read-only snapshot shows no change. Observation: after a mouse Save the focus is not on the tag box. |
| G4 | PASS | Clicking chip `Client A` puts exactly `Client A` in the search box, with the same results as typing it. |
| G5 | **FAIL** | See below. |
| G6 (incl. G6a) | PASS | G6: window 2 archives the project, then window 1 saves; the existing archived refusal is shown and nothing changes. **G6a against the approved Phase 21 R2a contract:** window 2's Save is refused, Save is disabled, "Current tags: Alpha1, Ops" is shown and the DB is unchanged; Keep my tags + Save gives final Beta2, which is window 2's set. Phase 17's "last save decides" is superseded by R2a (`7e4ac51`), with the same mapping as `TwoEditors… → R2a` in §3. |
| G7 | PASS | Synthetic v8 (from `2adeab7`), v9 (from `dc7169a`) and v10 daily backups were restored in turn. v8 and v9 restarted, upgraded to v10 and showed the project with 0 tags, with PreMigration copies `workhub_v8_before_v10_…` and `workhub_v9_before_v10_…`. The v10 restore brought Delta and Gamma back (Info and DB). |
| G8 | PASS | Enter and comma add, Backspace in the empty box removes the last chip, and the Tab order is recorded. Chips have "Remove tag X" buttons named for UIA. Observation: chip data items are announced by the record's `ToString`. |
| C1 | PASS (kit rule) | `dc7169a` on a copy of the G7 v10 root refused with "The WorkHub database uses schema v10, newer than this build supports (v9). Update WorkHub." Data, Backups and Config were byte-identical (21 files; kit `41-C1-Run.ps1` step 6). The log was append-only (9,092 → 11,004 bytes, prefix identical). The G7 root was unchanged. |
| G9 (record) | recorded | At the minimum width (900 px; content pane about 425 px, under 640) the Info chips wrap 6 per row and none are cut horizontally. At 900×760 the Info overlay has no scroll, so row 4 and Edit… are clipped; at 900×832 everything fits (`g9-narrow-*.png`). A stale banner "This project is archived." was seen. |

**G5 FAIL.**
- **Reproduction:** select a Project with tags, Archive project and confirm; open Archived and select it, or search a tag and open the result.
- **Expected** (Phase 17 §6.2 G5): Edit unavailable; Info and search still show the tags, marked Archived.
- **Actual:** search shows "Project · Archived · Workspace / Tag: Legacy" and Edit is unavailable. Info cannot be opened for the archived Project: there is no InfoToggle in the Archived panel, because `CanOpenInfo` requires `!IsPanelOpen` (`WorkspaceAreaViewModel.cs:392`) and README:100–103 closes Info when Trash or Archived opens (`g5-archived-info.png`).
- **For review:** the expectation conflicts with the Info contract that predates Phase 17.

**C1 deviations from the kit:**
- The old launcher ran with the real `LOCALAPPDATA` value. The kit used a fake one, and the old build still ran only on `--data-root` of the copy.
- No screenshot was taken. The refusal text was read through UIA.

**Phase 17 stays open:** P3 is FAIL on performance (step A §7, not re-run), and G5 is FAIL. The GUI results above are recorded
separately and close no Phase 17 item by themselves.

## 6. B3 Phase 18 (N1–N9; D8 record; `<B>\gui\p18\`)

| Case | Status | Evidence |
| --- | --- | --- |
| N1 | PASS | The setting stays on after restart. `ui.notes.autosave: true`; nothing else changed. |
| N2 | PASS | "Saved automatically HH:mm" appeared 3,075 ms after the last keystroke. Close showed no prompt and reopening showed the text. |
| N3 | PASS | 40 s of continuous typing. The first save came at 30.2 s, the box was read-only in 0 of 294 samples, and the caret was kept. |
| N4 | PASS | `" Meeting "` produced one automatic save. The box kept the spaces and the list showed "Meeting" after it was re-read on close (§4.7). |
| N5 | PASS | Window 1 showed "This note was changed elsewhere since you opened it (now revision 2)…". Copy draft copied title, a blank line and the content; Save as new worked. |
| N6 | PASS | Note in the Trash: "This note is in the Trash…" with both offers. Project in the Trash: "This project is in the Trash…" with Save as new disabled. |
| N7 | PASS | Autosave kept working after the project was archived. |
| N8 | PASS | Exactly one prompt appeared for 2 and for 5 rapid Close clicks. Cancel kept the text. |
| N9 | PASS | With the setting off, behaviour was identical to `7aecdab` on a copy of the root: no status, Save enabled, the same prompt texts, no write. |
| D8 (record) | recorded | Idle save about 3.1 s after the last keystroke (250 ms polling included). Continuous typing: first save at 30.2 s. |

**Phase 18:** every GUI criterion is met and its automated lists are matched-passed in both TRX (§3). Proposed **verified at
`5e77157`**.

## 7. B4 Phase 19 (G1–G9; `<B>\gui\p19\`) and B5 Phase 20 (GU1–GU10; `<B>\gui\p20\`)

| Case | Status | Evidence |
| --- | --- | --- |
| 19 G1 | PASS | The entry points are the folder context menu, strip More and tree More, each with the top-level item. Tree More is shown only while the tree toolbar buttons are hidden (Phase 27), so it was verified under G8. There is no item on content. **Open point:** on a Project the folder item is present but disabled rather than absent. |
| 19 G2 | PASS | Default and narrow widths (`g2-default.png`, `g2-narrow.png`). The count label updates, Cancel is the default and Esc closes. |
| 19 G3 | **FAIL** | See below. |
| 19 G4 | PASS | "Archived 3 projects." The banner, Archived (3) and the list rows "in Batch G" all matched (`g4-archived-list.png`). |
| 19 G5 | PASS | "Restored 3 projects." All three are back in the tree, none is selected, and the earlier selection (Top Two) was kept. **Open point:** "Restoring…" was not observable at GUI speed, so a selection change during it was not exercised. |
| 19 G6 | PASS | "Archived 2 of 3 projects. Not archived: 1 already archived (“P1 Done”)." |
| 19 G7 | PASS | The note editor in window 2 stayed open and saved ("Saved 14:37"). Note editors are modal to their own window. |
| 19 G8 | PASS | With all toolbars hidden, tree More, strip More and the context menu still reach the dialog. |
| 19 G9 | PASS | "Archived 1 of 2 projects. Not archived: 1 moved elsewhere (“P2 Done”)." P2 is shown once under Dest F after expanding it. Observation: the destination had no expander until expanded. |
| 20 GU1 | PASS | Panel button and list context menu "Unarchive projects…". The button is disabled while the batch runs, and Select all does nothing until the rows have loaded. |
| 20 GU2 | PASS | Default and narrow widths (`gu2-*.png`). The count label updates, the status selector works, Cancel is the default and Esc closes. |
| 20 GU3 | **FAIL** | Same defect as Phase 19 G3 (below). |
| 20 GU4 | PASS | "Unarchived 3 projects." The Details MessageBox text was read through UIA. |
| 20 GU5, GU6 (a, b), GU9 | PASS | One batch, Notice "Unarchived 1 of 5 projects. Not unarchived: 1 archived again elsewhere (“M003 Proj”), 2 no longer archived (…), 1 inside an archived folder (1 more)." GU6 (a) folder expanded: appears once right after; (b) collapsed: once when expanded. Window 2's Planning/s1 was kept, M003 stayed archived at serial 2, and selection and banner were unchanged. |
| 20 GU7 | PASS | Note revision went 1 → 2, with the text shown in both windows. |
| 20 GU8 | PASS | Round trip with Phase 19: Maintenance/s1; Unarchive did not change the serial. |
| 20 GU10 | PASS (run 3) | Back at 272 ms in the middle of a 500-project batch. The reopened panel showed no summary from the batch and the count updated to Archived (1). Run 1 was inconclusive (the batch finished before Back); run 2 was void (Select all came before the rows loaded). |

**Phase 19 G3 / Phase 20 GU3 FAIL.**
- **Reproduction:** open Archive projects in folder (or Unarchive projects…) and focus a row (Tab from the list, Shift+Tab from Select all, or a mouse click). Then:
  - press Space: no tick change, count label unchanged;
  - press Ctrl+A in the list: no change.
- **Expected:**
  - Phase 19 §5.7 G3 and `BulkArchiveWindow.xaml:18`: Space toggles the focused row and Ctrl+A ticks every row.
  - Phase 20 GU3 and `BulkUnarchiveWindow.xaml.cs:16`: the same.
- **Actual:** no change.
- **Control:** Space on the focused Select all button clicks it (5 ticked, "Archive 5 projects"), so the key is delivered. A posted WM_KEYDOWN Space also changes nothing.
- **Passing parts:** Tab order; Enter with focus in the list closes without writing; Esc closes; UIA names read correctly.

## 8. B6 Phase 21 (GT1–GT6; `<B>\gui\p21\`, root `p30-b-p21`; GT1 part 2 in `<B>\gui\p22\`)

| Case | Status | Evidence |
| --- | --- | --- |
| GT1 | PASS | Entry points: strip More, Project right-click and tree empty-space right-click. **Disabled while another write runs** (run in `<B>\gui\p22\`, `gt1c.ps1`, root `p30-b-p22`): before any write, the empty-space menu shows `Manage tags[on]`. P2 Archive was then confirmed while a second connection held `BEGIN EXCLUSIVE` (18:00:56–18:01:10), so the archive write waited on the lock. During that write, `Manage tags[off]` appeared in the empty-space menu (every other item off as well) and in P6's context menu. After release P2 was Archived, the banner read "Archived “P2”." and the menu showed `Manage tags[on]` again. Run 1 was void: it opened the modal archive confirmation, so no write was running. |
| GT2 | PASS | Filter "al" leaves only Alpha. Confirm stays disabled until a preview matches the input: changing the input disables it and Enter previews. Narrow width 475 with no clipping (`gt2-*.png`). The Tab order is recorded, Esc closes, and tags are unchanged. |
| GT3 | PASS | Preview "Rename “Alpha” to “Alpha Renamed” in 3 projects. 1 project in the Trash keeps “Alpha”…". The DB is renamed, TP Trashed keeps Alpha, and the A1 editor shows the chip "Alpha Renamed". |
| GT4 | PASS | "Merged “Delta” into “Gamma” in 2 projects (1 already had “Gamma”)." Editor suggestions for `G` show [Gamma] only. |
| GT5 | PASS | Window 1's Confirm after window 2's change showed "The tag changed in another window. Review the new preview." with the new preview "…in 2 projects". The DB was unchanged; the new Confirm renamed B1 and Spare to "Beta New". |
| GT6 | PASS | (a) Owner-only Save after the rename Owned → Owned R: Owner saved, "Owned R" kept. (b) A tag edit after Owned R → Owned T: "The tags of this project were changed in another window. Nothing was saved." with "Current tags: Owned T", Save disabled and the DB unchanged. (c) Removing the added chip, then Keep my tags + Save, wrote back Owned S (the editor's original) and Owner B. (d) After Ed → Ed2, Use current tags shows chips [Ed2]; the Owner-only Save keeps Ed2. |

GT6 attempt notes (void): before the valid run, one attempt stopped because Manage tags did not open in time (no input reached the
editor). In a second, the editor was moved partly onto display 2 and the tag-box click landed in the Name box: "X1" + Enter renamed E1
to "X1E1 Proj" (fake data). The valid (b)–(d) ran on "X1E1 Proj" with the editor kept on the primary display.

## 9. B7 Phase 22 (GD1–GD6, GD8 Delete; GD7 conditional; `<B>\gui\p22\`, root `p30-b-p22`)

Fixture (Phase 22 proposal §4), seeded in the fake root, then saved to `C:\WorkHubTest11\roots\p30-b-p22-fixture` and copied fresh
before each case:

| Project | State | Tags |
| --- | --- | --- |
| P1 | live | clientA, Infra |
| P2 | live | ClientA |
| P3 | archived | clientA |
| P4 | in the Trash directly (GUI) | clientA |
| P5 | in folder F, F in the Trash (GUI) | clientA |
| P6 | live | Infra |

The DB journal mode is `delete`. Manage tags was opened from the selected Project's context menu, because an empty-space right-click
clears the tree selection.

| Case | Status | Evidence |
| --- | --- | --- |
| GD1 | PASS | Rows "clientA / 3 projects / + 2 in the Trash" and "Infra / 2 projects", both with Delete everywhere… enabled. After the delete, clientA (0 changeable, 2 in the Trash) has Rename, Merge and Delete everywhere… disabled. |
| GD2 | PASS | "Delete “clientA” from 3 projects. 2 projects in the Trash keep it. This cannot be undone." The data snapshot was unchanged by the preview. |
| GD3 | PASS | Mouse Confirm gave "Deleted “clientA” from 3 projects. 2 projects in the Trash keep it." The list now reads clientA 0 / + 2 in the Trash. Data matches TD2: P1 keeps Infra (same `CreatedAt`), P2 and P3 have no tags, P4 and P5 keep clientA, and every `UpdatedAt` and P3's Archived serial are unchanged. Details: P1 stays selected; Info showed [clientA, Infra] while the dialog was open and [Infra] after close (run 2, `gd3e.ps1`). |
| GD4 | PASS | After window 1's preview, window 2's editor added clientA to P6 and saved. Window 1's Confirm then gave "The tag changed in another window. Review the new preview." with the fresh preview "…from 4 projects…"; the data equalled the state after window 2's save. The new Confirm gave "Deleted “clientA” from 4 projects…", and P6 kept Infra. |
| GD5 | PASS | Before each case: a fresh preview (3 / 2), real Tab presses until UIA `HasKeyboardFocus` was true on `ManageTagsConfirm` (5 Tabs, focus moving each time = key-delivery control). (a) Real Enter: dialog open, preview still shown, no success text, data identical. (b) Real Esc: dialog closed, data identical. (c) Real Space: "Deleted “clientA” from 3 projects…"; P1–P3 lost it, P4 and P5 kept it, nothing else changed. (d) Infra selected with no preview, so Confirm is disabled: a full Tab cycle from the filter box (Close > P1 > Rename… > Merge into… > Delete everywhere… > Infra > Filter) never focused Confirm; real Space in the filter box left the data identical, with no success text. (a) ran at 15:13 and (b)–(d) on a fresh fixture at 17:58. |
| GD6 | PASS | Window 2's editor on P1 was opened before window 1's delete. TD-E1: an Owner-only Save gives Owner E1 and P1 {Infra}, so the deletion is kept. TD-E2: adding "Extra" then Save shows "Current tags: Infra" with Save disabled, the editor open and the DB unchanged. TD-E3: Keep my tags + Save writes {clientA, Extra, Infra}. |
| GD8 Delete | PASS | A second connection held `BEGIN EXCLUSIVE` from 17:59:49.49 to 18:00:01.65 (12 s, under the 30 s busy timeout), and its once-a-second snapshots stayed at the fixture tags throughout. While held, after Confirm: the title-bar X, then Alt+F4 (`WM_SYSKEYDOWN`/`WM_SYSKEYUP` VK_F4 posted to the dialog), then a real Esc. The Alt+F4 part is superseded by the SendInput run in §10.1 (both attempts by SendInput). After each, the dialog was present and `ManageTagsClose` disabled. After release: "Deleted “clientA” from 3 projects…", data as TD2, and a real Alt+F4 (SendInput) closed the dialog. P1's Info changed from [clientA, Infra] to [Infra]. |
| GD7 | **`N/A`** (conditional) | See §9.1. |
| GD8 Rename control | **`SUPERSEDED → GP3-R`** | Verified under the Phase 23 contract (§10). |

### 9.1 GD7

The `5e77157` build has no test-only switch that makes the post-commit list refresh or details reload fail. The source has no
environment or command-line fault option. The only seams are internal store hooks used by unit tests for write rollback
(`AfterTagChangeDeletes`, `AfterTagDeleteRows`, `SqliteWorkspaceStore.Tags.cs:23,270`); neither is a refresh failure, and neither is
reachable from the GUI. As the proposal says, no production fault switch is added for GUI tests. Refresh failures are covered by
TD-VM9, TD-VM10 and TD-VM11, which passed in both full TRX at `5e77157` (§3).

### 9.2 Attempt notes

These attempts were void and stopped before any data input unless stated:

- **Manage tags timing:** Manage tags or a context menu sometimes did not open in time. The helpers now retry.
- **Click during layout:** a Preview click was sent while the delete panel was still laying out and had no effect.
- **GD3 run 1:** the details part read Info without opening it.
- **GD3 selection repro:** showed that the empty-space right-click clears the selection before any delete, so it is a driver artefact.
- **Window 2 Info timing:** in window 2, Info opened late. In one attempt a click opened "Move “P1” to…"; it was cancelled and nothing moved.
- **Foreground lost:** the GD5 continuation stopped while another application held the foreground. The guard sent nothing, and the run waited until the machine had been idle for 90 s.
- **GT1 supplement run 1:** see §8.
- **Alt+F4 supplement:** one void attempt, see §10.1.

Only the valid runs above are counted.

**Phase 22:**
- Every mandatory GUI case is met.
- The automated list is matched-passed in both TRX, with the one approved replacement `TD_VM14 → TP_R14` (§3).
- GD7 is `N/A` with TD-VM9–11 passed.
- Proposed **verified at `5e77157`**.

## 10. B8 Phase 23 (GP1, GP2, GP3-D, GP3-R; `<B>\gui\p23\`, root `p30-b-p23`)

Each case started from a fresh copy of the Phase 22 fixture, with P1 selected and its Info open ([clientA, Infra]), and Manage tags
opened from P1's context menu. The write was held by a second connection with `BEGIN EXCLUSIVE` (`<B>\gui\lib\hold-lock.ps1`,
12 s, under the 30 s busy timeout), and Confirm was clicked while it was held. Each holder recorded one distinct tag snapshot per case
(data unchanged while held). The Workspace banner shows nothing for tag changes: they report in the dialog, and the banner read
"(not shown)" after GP3-R.

| Case | Held (start → release) | Close paths while held | After release | Status |
| --- | --- | --- | --- | --- |
| GP1 Rename clientA → clientRenamed | 18:02:02.05 → 18:02:14.21 | X, posted Alt+F4, real Esc: dialog present each time, `ManageTagsClose` disabled | "Renamed “clientA” to “clientRenamed” in 3 projects. 2 projects in the Trash keep “clientA”." P1–P3 renamed, P4 and P5 keep clientA. A real Alt+F4 closed the dialog. P1 Info shows [clientRenamed, Infra]. | PASS |
| GP2 Merge clientA into Infra (P1 already has Infra) | 18:02:38.45 → 18:02:50.64 | as GP1 | "Merged “clientA” into “Infra” in 3 projects (1 already had “Infra”). 2 projects in the Trash keep “clientA”." P1's existing Infra row is unchanged (`Infra@2026-12-06T03:03:00.000Z` before and after). P2 and P3 now have Infra. A real Alt+F4 closed the dialog. P1 Info shows [Infra]. | PASS |
| GP3-D (as GD8 Delete) | 18:03:13.39 → 18:03:25.53 | as GP1 | "Deleted “clientA” from 3 projects. 2 projects in the Trash keep it." Data as TD2. A real Alt+F4 closed the dialog. P1 Info shows [Infra]. | PASS |
| GP3-R (Rename control, new contract) Infra → InfraR | 18:03:48.84 → 18:04:00.97 | title-bar X: dialog present, `ManageTagsClose` disabled | "Renamed “Infra” to “InfraR” in 2 projects." X then closed the dialog. P1 Info shows [clientA, InfraR]. | PASS |

The dialog exposes no UIA TitleBar element, so X was clicked at its title-bar position (right − 22, top + 16 px), guarded to the
WorkHub process. GP3-R confirms that this click closes the dialog when closing is allowed, so a "stays open" result while held is the
product's refusal, not a missed click.

The posted Alt+F4 in the "while held" column of GP1, GP2 and GP3-D is superseded by the SendInput run in §10.1; the X, Esc and data
results above stand.

### 10.1 Alt+F4 by SendInput: Delete, Rename, Merge (`<B>\gui\p23-altf4\`, root `p30-b-p23af`)

Run on 2026-12-06 at `5e77157` Release (exe SHA-256 `037EB1DB…EDB47`, dll `4AF69F5F…E8493`, rechecked before the run). Log:
`<B>\gui\p23-altf4\evidence-altf4.txt`; scripts `altf4lib.ps1`, `run.ps1`, `close.ps1` in the same folder. Each operation started from
a fresh copy of the Phase 22 fixture, with P1 selected, its Info open ([clientA, Infra]) and Manage tags opened from P1's menu. The same
holder (`<B>\gui\lib\hold-lock.ps1`) held `BEGIN EXCLUSIVE` for 14 s, under the 30 s busy timeout.

Both Alt+F4 attempts per operation used one helper: a single `SendInput` call with four events (Alt down, F4 down, F4 up, Alt up). It
sent only after these checks: the exe and exact `--data-root` (Win32_Process); the foreground window being exactly the Manage tags
dialog's own handle; and no input since the helper's own last injected input (`GetLastInputInfo`), so the user was idle. Before the
first attempt the script also required, after Confirm, that the lock was still held and `ManageTagsClose` disabled (Apply waiting). No
`PostMessage` or `WM_SYSKEY*` was used. DB state while held is the holder's own snapshot through the holding connection (an app-side
read would block on the lock); DB state after release was read directly.

| Operation (cases) | Held → released | Alt+F4 while held (SendInput) | Alt+F4 after release (SendInput) | DB and Info | Status |
| --- | --- | --- | --- | --- | --- |
| Delete clientA (GD8 Delete, GP3-D) | 20:56:13.44 → 20:56:27.52 | 20:56:15.34, 4/4 inserted, 12.19 s before release. 1 s later: dialog open, `ManageTagsClose` disabled, lock held. | After "Deleted “clientA” from 3 projects. 2 projects in the Trash keep it.": 20:56:29.17, 4/4 inserted, 1.65 s after release. Dialog closed. | Holder snapshot at 20:56:15.47 is unchanged (P1:clientA+Infra, P2:ClientA, P3:clientA, P4, P5 clientA, P6:Infra). After release: P1:Infra, P2:-, P3:-, P4:clientA, P5:clientA, P6:Infra. P1 Info [Infra]. Main window still open. | PASS |
| Rename clientA → clientRenamed (GP1) | 20:56:58.35 → 20:57:12.44 | 20:57:00.21, 4/4 inserted, 12.22 s before release. Dialog open, Close disabled, lock held. | After "Renamed “clientA” to “clientRenamed” in 3 projects. 2 projects in the Trash keep “clientA”.": 20:57:14.07, 4/4 inserted, 1.64 s after release. Dialog closed. | Holder snapshot at 20:57:00.39 unchanged. After release: P1:clientRenamed+Infra, P2, P3 clientRenamed, P4, P5 clientA, P6:Infra. P1 Info [clientRenamed, Infra]. Main window still open. | PASS |
| Merge clientA into Infra, P1 already has Infra (GP2) | 20:57:44.52 → 20:57:58.61 | 20:57:46.38, 4/4 inserted, 12.24 s before release. Dialog open, Close disabled, lock held. | After "Merged “clientA” into “Infra” in 3 projects (1 already had “Infra”). 2 projects in the Trash keep “clientA”.": 20:58:00.22, 4/4 inserted, 1.61 s after release. Dialog closed. | Holder snapshot at 20:57:46.56 unchanged. After release: P1:Infra, P2:Infra, P3:Infra, P4, P5 clientA, P6:Infra. P1's existing Infra row is unchanged (`Infra@2026-12-06T03:03:00.000Z` before and after). P1 Info [Infra]. Main window still open. | PASS |

After the three runs the app closed normally; `PRAGMA integrity_check` returned `ok`.

**Void attempt (not counted):** Delete at 20:53:44. The script's read of the holder's marker file hit a sharing violation while the
holder was writing it. It stopped after the preview, before Confirm and before any Alt+F4. The leftover dialog was closed with UIA
`WindowPattern.Close` (no input), and the app closed normally. Marker reads now retry, and the run was repeated on a fresh copy.

GP3-R keeps its approved result (X refused while held, X closes after success; §10).

**Phase 23:** all four GUI cases PASS; the automated list (TP1–TP8, TP-R14, TP-C1–C3) is matched-passed in both TRX (§3). Proposed
**verified at `5e77157`**.

## 11. Open cases and decisions for review

| Item | Status | Note |
| --- | --- | --- |
| Phase 16 W2 | `PENDING (host)` | Needs a second monitor to the **left** of the primary; this host's second monitor is on the right. Phase 16 stays unverified until W2 runs. |
| Phase 17 G5 | **FAIL** | Info cannot open for an archived Project (§5). Decision for Codex: fix the product, or amend G5 to the Info contract. |
| Phase 17 P3 | **FAIL** (performance) | Kept from step A §7, not re-run. Phase 17 stays open. |
| Phase 19 G3, Phase 20 GU3 | **FAIL** | Space on the focused row and Ctrl+A do nothing in the bulk dialogs (§7). Not fixed. |
| Phase 19 G1 (open point) | recorded | On a Project the folder archive item is shown disabled rather than absent. Needs a ruling on whether "no item on a Project" allows a disabled item. |
| Phase 19 G5 (open point) | recorded | "Restoring…" was not observable at GUI speed, so a selection change during it was not exercised. |
| Mapping: Phase 17 G6a / `TwoEditors…` → Phase 21 R2a | recorded as approved | G6a is verified against R2a (§3, §5). |
| Mapping: Phase 22 `TD_VM14` → Phase 23 `TP_R14`; GD8 Rename → GP3-R | recorded as approved | §3, §9, §10. |
| Phase 22 GD7 | `N/A` | No test-only fault switch; TD-VM9–11 passed (§9.1). |
| W11 (optional) | not run | — |

Proposed acceptance (for Codex to decide):
- **verified at `5e77157`:** Phase 18, Phase 21, Phase 22, Phase 23.
- **not verified:** Phase 16 (W2), Phase 17 (G5; P3), Phase 19 (G3), Phase 20 (GU3).

Step A conclusions are unchanged: Phase 14 at `5e77157`, Phase 15 at `732eb67`, D10 at `6f58807`. Workspace permanent-delete
conditions 3–4 stay open.
