# WorkHub Phase 28 proposal: what is left on the roadmap, and a scope for Phase 28

Status: **proposal, Revision 1 — awaiting review.** Nothing is implemented. Every decision in §7 (P28-Q1…) is open.
Baseline: `main` = `3678590` (Phase 27 merged by fast-forward). Branch: `codex/phase-28-roadmap`.
Use the tracked .NET 10 solution; real profiles stay out of scope; no release.

## 0. Baseline and acceptance status carried over

Phase 27 source milestone closed at `3678590133a8d199e4de0e198d72eb0a0d156820` (fast-forward of
`codex/phase-27-toolbar-button-visibility` onto `fc925ae`; commits `5fcf521`, `ac160d6`, `180dfcd`, `178637c`, `3678590`).

| Evidence (local Windows, test profiles only) | SHA | Result |
| --- | --- | --- |
| Phase 27 target group (`WorkspaceButtonSettingsTests`, `SettingsDialogButtonSaveTests`, `WorkspaceToolbarButtonLayoutTests`, `Phase27ContractTests`, `Phase13AUiContractTests`) | `3678590` | Debug and Release: 118/119 passed, 0 skipped. Both TB-V5 cases passed. The only failure is `Phase13AUiContractTests.NewShortcuts_DoNotCollideWithExistingBindings` (`BulkArchiveWindow.xaml: Ctrl+A is already bound`), the confirmed baseline failure allowed through the gate. |
| Full suite, Debug and Release | `3678590` | each 2,922 passed / 23 failed / 6 skipped. All 23 failing names match the Phase 26 baseline, B16 included. **The full suite still fails.** O2 did not occur in the Phase 27 runs; its cause is still unknown. |
| GUI GT27-1–10 | `3678590` (Release) | 10/10 PASS on Windows with test profiles. |
| TB-M4 (real Phase 26 build `fc925ae` and real Phase 27 build `3678590`, Release, one profile, one build at a time) | both | PASS. Phase 26 loaded the Phase 27 file and saved only `showTreeToolbar = false`; `ui.workspace.treeButtons` and `ui.workspace.contentButtons` kept every key and value; Phase 27 then read the switch and every per-button choice correctly. |

Reports: `C:\WorkHubTest11\evidence\p27-verify-3678590\REPORT.md` and `C:\WorkHubTest11\evidence\p27-tbm4\REPORT.md` (summaries only
are copied here). Phase 15–23, D10 (the Settings toolbar fix) and P3 remain tracked separately; closing the Phase 27 milestone does not
change their status.

## 1. Sources of the roadmap

The repository holds no separate roadmap file (`git log --all -- '*.md'` lists only `README.md`, `CLAUDE.md` and
`docs/phase-24…27`). The open items are therefore taken from:

- `README.md:400` — "Not available yet: permanent delete of projects or folders of the Workspace, tags on folders or content, rich
  text, drag-and-drop and manual ordering (including of Favorites)."
- `README.md:506` and `src/WorkHub.Core/Startup/WorkHubPaths.cs:72–76` — `Security\credentials.whvault` "is not created until
  Password Manager setup (later phase)".
- `README.md:162` — "Workspace Projects and Folders are never permanently deleted, and the Workspace Trash has no Empty Trash or
  automatic cleanup" (a stated product rule, not only a missing feature).
- The four Workspace requests of the Phase 25 proposal (§1, R1–R4) and the out-of-scope lists of Phases 24–27.

## 2. What the code at `3678590` already does

### 2.1 The four Workspace requests (Phase 25 R1–R4) — all implemented and verified; not proposed again

| Request | Phase | Code | Verification |
| --- | --- | --- | --- |
| R1 drag and drop Projects / Folders in the tree | 25 | `WorkspaceAreaViewModel.DragDrop.cs:222` `MoveByDropAsync` / `:225` `MoveByDropCoreAsync`; `MainWindow.xaml:1087` `RootDropStrip`, `:1102` tree `AllowDrop` | Phase 25 evidence (GT25), reported earlier |
| R2 empty-space click clears; right-click creates at top level | 25 | `WorkspaceTreeHitTest.cs:54` `WorkspaceTreeHitTest`, `:61` `Classify` | Phase 25 evidence |
| R3 operation results hide after 5 s | 26 | `BannerAutoDismiss.cs` (`IBannerClock.Schedule`, `BannerAutoDismiss`) | Phase 26 evidence (target group 44/44; GUI incl. GT26-7 at `fc925ae`) |
| R4 show / hide each toolbar button | 27 | `WorkspaceToolbarButtons.cs:18` catalogue, `:106` `WorkspaceToolbarLayout` | §0 |

### 2.2 The README's "Not available yet" list

| Item | State in code | Evidence |
| --- | --- | --- |
| Permanent delete of Workspace Projects / Folders | **not implemented** (by rule) | `IWorkspaceStore` has no purge or delete for projects or non-empty folders; its only removal is `RemoveEmptyFolderAsync` (empty folder only). Permanent deletion exists only for a Project's **content** Trash (Phase 14): `ProjectTrashPurge.cs:31`, `ProjectTrashPurgePlanner`, PreDelete copies (`PreDeleteNames`, `WorkHubPaths` `PreDelete`). `README.md:162` states the rule. |
| Tags on folders or content | **not implemented** | tags belong to Projects only (schema v10, `ProjectTags`; `README.md:269`). |
| Rich text | **not implemented** | notes are plain text, up to 100,000 UTF-16 units (`ProjectNoteModels.cs:113` `MaxContentLength`). |
| Drag and drop | **partly**: the tree has it (R1); **content** (project folders, links, notes) has none | only `RootDropStrip` and the tree set `AllowDrop` (`MainWindow.xaml:1087`, `:1102`); content uses Move to… / Copy / Move to project. The README line still says "drag-and-drop" without this distinction (§2.4). |
| Manual ordering (including Favorites) | **not implemented** | the tree is sorted by `WorkspaceNodeOrder` (`WorkspaceRules.cs:182`); Owner Favorites (Phase 16B) are listed in group then item order (`OwnerService.cs:113–115`), with no user order. |
| Password Manager | **not implemented** | `WorkHubPaths.VaultFile` is defined but never created (`WorkHubPaths.cs:72–76`). |

### 2.3 Implemented but with verification still pending (tracked separately, not re-opened here)

- Phase 15–23 items, D10 (Settings toolbar fix) and P3: their open checks stay as recorded elsewhere. This proposal does not change
  or re-verify them.
- **The full suite has failed since before Phase 24** with the same baseline set (23 in each configuration at `3678590`, §0). Every
  phase since then has had to compare failure names by hand and treat a failing suite as "baseline". That is a standing gap in the
  acceptance gate rather than a pending item of one phase.

### 2.4 Documentation drift found while comparing

- `README.md:104–115` (Toolbars) still describes only one checkbox per toolbar; Phase 27's per-button lists, the More placement and
  "Customize buttons…" are not described.
- No README section mentions Phase 26's auto-hiding of reviewed results after 5 s (and which messages stay).
- `README.md:400` lists "drag-and-drop" as not available although tree drag and drop exists since Phase 25 (it is only missing for
  content).

## 3. Candidates for Phase 28

| # | Candidate | User value | Data risk | Size of change | Testability | Depends on pending items |
| --- | --- | --- | --- | --- | --- | --- |
| C1 | **Baseline failure triage** — classify the 23 failures, fix stale tests, fix real defects they expose, make the full suite a real gate | indirect but broad (every later phase gets a green gate); may fix real defects in note autosave / bulk unarchive | low for test-only changes; medium if a product defect in note autosave is found (writes user text) | medium (tests mostly; product fixes listed one by one) | high (each test is its own oracle) | none |
| C2 | **README sync** for Phases 25–27 (§2.4) | medium (users read the README as the manual) | none | small (docs) | contract check of wording only | none |
| C3 | Content drag and drop (within one project) | medium-high | low–medium (moves rows; Move to… rules exist) | medium; reuses the Phase 25 session / hit-test pattern | high (as Phase 25) | none |
| C4 | Workspace permanent delete (Projects / Folders from the Workspace Trash) | medium | **high** (irreversible; whole subtrees, tags, notes, revisions) | large | needs new purge planner tests, restore drill, GUI | Phase 14 machinery and its verification status; README rule change (§4) |
| C5 | Manual ordering (tree, Favorites) | medium | medium (new order column; interacts with sorting, search reveal, drag and drop) | large (schema v11, migration, backups) | medium | none, but schema bump |
| C6 | Tags on folders / content | medium | medium (schema v11; search, Manage tags, Copy/Move between projects) | large | medium | none, but schema bump |
| C7 | Rich text notes | medium | medium–high (note format, autosave, search, copy) | large | low–medium | K3 autosave failures (§5.2) should be understood first |
| C8 | Password Manager | high for some users | **high** (secrets, vault format, key handling) | very large | needs a security design | none; needs its own threat model |

## 4. Workspace permanent delete (C4): conditions and missing evidence

No written list of conditions for Workspace permanent delete exists in the repository (§1); the only recorded statement is the rule
in `README.md:162`. The closest precedent is Phase 14 (content Trash): confirmation with a token over exactly what is shown, a
validated **PreDelete** copy of the whole database before deleting, refusal when anything shown changed, Cancel during the backup,
complete rollback on error, no Undo, restore of a backup as the only way back (`README.md:347–376`). Before C4 can be proposed, the
following evidence is missing:

1. Approval to change the stated rule of `README.md:162` (a product decision, not an implementation detail).
2. A current verification record of the Phase 14 purge path (PreDelete copy, token confirmation, rollback) on the present schema v10;
   this proposal does not have it in hand.
3. A complete list of every table and row that belongs to a Workspace Project or Folder subtree (nodes, project details, `ProjectTags`,
   project folders, links, notes and revisions, project Trash entries, archive / trash markers) with a test that no orphan remains.
4. Rules for a trashed folder that contains archived or separately trashed items, and for other windows that show any of them.
5. A restore drill from the PreDelete copy for a deleted subtree (GUI, test profile).

Recommendation: **not Phase 28**. Keep C4 behind an explicit product decision and a short evidence phase.

## 5. Proposed scope: Phase 28 = C1 (baseline failure triage) + C2 (README sync)

### 5.1 Why this pair
- It removes the standing weakness of every recent acceptance gate (a failing full suite judged by name lists) before larger schema
  work (C5, C6) or irreversible features (C4).
- It needs no schema, migration, settings or package change, and no user-visible behaviour change unless a real defect is found.
- C2 is small and closes documentation drift created by Phases 25–27.
- C3 (content drag and drop) is the strongest **user-facing** alternative; see P28-Q1.

### 5.2 C1 — the 23 baseline failures (first classification from symptoms; to be confirmed by investigation)

| Class | Failures (Debug = Release) | Symptom | Working hypothesis |
| --- | --- | --- | --- |
| K1 stale structural expectations (4) | `Phase13AUiContractTests.NewShortcuts_DoNotCollideWithExistingBindings`; `WorkspaceViewModelTests.DeferredActions_AreNotExposed`; `FolderLifecycleEnforcementTests.EveryStoreWriteMethod_HasACase`; `TagRenameStoreTests.R2a_…` | Ctrl+A bound in `BulkArchiveWindow.xaml`; command list grew; store write-method list grew; tag order `["Extra","clientA"]` vs `["clientA","Extra"]` | the expectation predates later approved features (Bulk Archive Ctrl+A is documented at `README.md:188`; new store methods such as `ArchiveProjectInPlaceAsync`, `ApplyTag*`); tests to be updated **only** with a citation of the approving phase |
| K2 `ProjectDetails` equality (4) | `WorkspaceServiceTests.Project_DetailsRoundTrip_…`; `WorkspaceViewModelTests.EditProject_ShowsSavedDetails_…`; `WorkspaceDialogLifecycleTests.EditProject(succeed: True/False)` | `Assert.Equal` on `ProjectDetails` records "Values differ" with identical printed fields | record equality over a collection member added later (tags) compares references; fix the assertion (value comparison), not the record, unless review prefers structural equality |
| K3 note autosave timing (7) | `NoteEditorAutoSaveTests` A4, A4b, A4d, A5, A6, A14, A14b | second save at 1:00 instead of 0:47; revision 1 instead of 2; zero prompts instead of one | **must be investigated as a possible product defect** (autosave writes user text): either the fake clock / gate in the tests no longer matches the editor, or the max-wait / during-write rules regressed |
| K4 bulk / tag view-model rules (7) | `BulkArchiveViewModelTests.B20_…(xLoaded: False/True)`; `BulkUnarchiveViewModelTests.BU6i_…`, `BU8c_…`, `BU20_…`; `ManageTagsDeleteViewModelTests.TD_VM2_…`; `WorkspaceSearchViewModelTests.V2_V3_InfoTagChips_…` | a moved-into-archived project still listed; a selection not cleared; slot rule not observed; a late preview not dropped; a chip result shows "name" instead of "Tag: …" | mix of stale expectations and real rule regressions; each needs its own verdict |
| K5 performance bound (1) | `BulkArchiveViewModelTests.B16_501Projects_…` | 60 s body timeout (sometimes with the teardown note) | the 500-row checklist exceeds the test bound on this host; decide between a performance fix, a longer bound, or a separate performance category (P28-Q4) |

Rules for C1:
1. **Investigate before changing.** Each failure gets a written verdict: *stale test* (cite the approving phase / README line),
   *product defect* (describe the wrong behaviour and the user impact), or *environment / timing* (show the evidence).
2. **A stale test is updated, never deleted**, and keeps its intent; a product defect is fixed in product code with its own regression,
   listed separately in the review.
3. No test is marked skipped or quarantined without an approved reason (P28-Q3).
4. Goal: full Debug and Release **green**; if review accepts remaining items, they are listed by name with the reason and the gate
   compares against that list automatically (P28-Q3).

### 5.3 C2 — README sync

- Toolbars (`README.md:104–115`): add the per-button lists, groups and icons, the More placement (end of the tree toolbar while some
  buttons are hidden, beside search while the toolbar is collapsed; content More after the content toolbar), "Customize buttons…",
  the `ui.workspace.treeButtons` / `contentButtons` keys, and older-build compatibility (TB-M4).
- Phase 26: which Workspace and content results hide after 5 s, which stay (errors, Undo / Details, partial results), and the
  pointer / focus rules.
- `README.md:400`: say "drag and drop of content" instead of "drag-and-drop" (tree drag and drop exists).

### 5.4 User flow
No new screens. Users see a change only if a K3/K4 product defect is fixed (for example note autosave saving at the documented
30-second mark). README readers get an up-to-date manual.

### 5.5 Out of scope (Phase 28)
C3–C8; any schema, migration, settings key, package or version change; new commands or keys; Phase 15–23 / D10 / P3 items; release.

### 5.6 Data and Settings impact
None planned. If a K3 fix changes when note autosave writes, it must keep every existing guarantee (`README.md:317–324`: never
overwrite a change made elsewhere, never retry on its own, never replace the text on screen).

### 5.7 Regressions to keep
- All tests passing today (2,922 per configuration) keep passing; Phase 25–27 target groups and contracts unchanged.
- Note editor, autosave and conflict tests that pass today; Bulk Archive / Unarchive and Manage tags contracts that pass today.
- TB-M4 compatibility (no settings change).

## 6. Acceptance tests (design level)

### 6.1 Triage record (`docs` table in the implementation commit)
- **BT-1** each of the 23 failures has a verdict (stale / defect / environment) with evidence (approving phase or README line, or a
  reproduction).
- **BT-2** every stale-test update cites its source and keeps the original intent (reviewable diff per test).
- **BT-3** every product defect has a new or corrected regression that fails before the fix and passes after it (shown in the review
  by running it against the parent commit).

### 6.2 Suite gate
- **BT-4** full Debug and full Release: 0 failed, or exactly the approved remaining list (P28-Q3), 6 skipped unchanged unless a skip is
  approved; the same names in both configurations.
- **BT-5** two consecutive full runs per configuration give the same result (no flaky item hidden by one green run).
- **BT-6** K3: the autosave timing tests pass with the documented rules (3 s after the last change, at the latest 30 s while typing,
  revision handling during a write, one prompt on repeated close).

### 6.3 Contract
- **TG28-C1** README Toolbars section names the per-button lists, both More places, "Customize buttons…" and the two settings keys;
  README mentions the 5-second auto-hide and its exceptions; `README.md` no longer lists tree drag and drop as unavailable.
- **TG28-C2** no test was removed or newly skipped without being in the approved list.

### 6.4 GUI (Windows, test profile; only for product defects that change behaviour)
- **GT28-1** (if K3 changes product code) note autosave on a test profile: typing continuously saves at about 30 s, then about 3 s
  after the last change; a change made in another window is never overwritten.
- **GT28-2** (if K4 changes product code) the affected Bulk Archive / Unarchive or Manage tags flow on a test profile.

## 7. Open decisions (all pending review)

- **P28-Q1 scope:** (a) C1 + C2 (recommended); (b) C3 content drag and drop (+ C2); (c) C1 + C2 + C3 in one phase (larger).
- **P28-Q2 K1/K2 changes:** (a) update stale tests with a citation of the approving phase (recommended); (b) change product code to
  match the old tests where review prefers the old behaviour (case by case).
- **P28-Q3 items that cannot be fixed in Phase 28:** (a) none — the gate must be green (recommended goal); (b) an approved, named
  remaining list compared automatically by the gate; (c) mark them skipped with a reason.
- **P28-Q4 B16 (K5):** (a) performance fix of the 500-row checklist; (b) a longer bound for this test only; (c) a separate
  "performance" category run outside the default suite.
- **P28-Q5 K3 defects:** if the investigation shows a product defect in note autosave, (a) fix it in Phase 28 with GT28-1 (recommended);
  (b) record it and move it to its own phase.
- **P28-Q6 README:** (a) sync now as C2 (recommended); (b) update the README in each later phase only.
- **P28-Q7 C4 (Workspace permanent delete):** (a) keep the `README.md:162` rule and leave C4 out until a product decision and the
  evidence of §4 (recommended); (b) plan an evidence-only phase next.

## 8. Not changed by this proposal

No source, test, schema, settings, package or version change in this revision. No test run, no tag, no release.
