# WorkHub Phase 28 proposal: what is left on the roadmap, and a scope for Phase 28

Status: **proposal, Revision 2 — awaiting review.** Nothing is implemented. Every decision in §7 (P28-Q1…Q7) is open.
Baseline: `main` = `3678590` (Phase 27 merged by fast-forward). Branch: `codex/phase-28-roadmap` (Revision 1 = `49f3e69`).
Use the tracked .NET 10 solution; real profiles stay out of scope; no release.

### Revision 1 → Revision 2

| Area | Revision 1 (`49f3e69`) | Revision 2 |
| --- | --- | --- |
| Roadmap sources (§1) | "No written list of conditions" for Workspace permanent delete; only `README.md:162` | Restores the four conditions recorded in the Phase 20 (§3.2) and Phase 22 (§2.4) proposals, and their later status |
| Permanent delete (§4) | Five items of missing evidence as the only list | §4.1 the four recorded conditions, each with its status from the evidence in hand (all **open**); §4.2 the Revision 1 items kept as **supplementary** evidence; still out of Phase 28; P28-Q7 pending |
| C5 manual ordering (§2.2, §3) | One candidate "tree, Favorites", "schema v11, migration" | Split: **C5a tree** (`WorkspaceNodes.SortOrder` exists since V003, no new column or v11 migration; cost is the order change in every listing) and **C5b Favorites** (no Favorites-only order value exists; data and change scope assessed separately) |
| B16 / K5 (§5.2, P28-Q4) | "the 500-row checklist exceeds the test bound" | 60-second timeout over the **whole case**, cause **not determined**; a measurement design (§5.3) separates seeding, checklist load, 500 archive calls, checks and teardown; the decision follows the numbers; the 500-row and "exactly the shown 500" assertions stay |
| C1 structure (§5.2) | Investigate and fix in one step | **Step 1 investigation → review stop → Step 2 fixes.** K1–K5 are labelled hypotheses; Step 1 gives one of four verdicts per failure; Codex approves which tests are updated and which product defects are fixed (K3, K4 in particular) |
| Acceptance (§6) | BT-1–BT-6 | BT-1–BT-8: triage list and review stop (BT-1, BT-2), cited test updates (BT-3), regressions shown failing before and passing after (BT-4), B16 measurements (BT-5), suite gate with named exceptions only (BT-6), stability (BT-7), K3 rules if approved (BT-8) |
| §0 Phase 27 evidence | — | Unchanged |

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
`docs/phase-24…27`). The open items are taken from:

- `README.md:400` — "Not available yet: permanent delete of projects or folders of the Workspace, tags on folders or content, rich
  text, drag-and-drop and manual ordering (including of Favorites)."
- `README.md:506` and `src/WorkHub.Core/Startup/WorkHubPaths.cs:72–76` — `Security\credentials.whvault` "is not created until
  Password Manager setup (later phase)".
- `README.md:162` — "Workspace Projects and Folders are never permanently deleted, and the Workspace Trash has no Empty Trash or
  automatic cleanup" (a stated product rule, not only a missing feature).
- The four Workspace requests of the Phase 25 proposal (§1, R1–R4) and the out-of-scope lists of Phases 24–27.
- **The earlier phase proposals kept outside the repository** (the local Codex documents folder `…\files-pasted-by-the-user-workhub\outputs\`, here called `outputs\`):
  - `WorkHub_Phase20_Proposal.md` §3.2 — the **four conditions for Workspace permanent delete** (first set in Phase 19 §3.2) and the
    list of delete guards a purge would hit; §2.2 — the correction that `WorkspaceNodes.SortOrder` already exists, so manual ordering
    of the tree needs no migration.
  - `WorkHub_Phase22_Proposal.md` §2.4 — the same four conditions re-checked (all open, "Stays deferred (D10)"); §2.2 — manual ordering
    split into the **tree** (no migration, cross-cutting order change) and **Favorites** (needs a new value, v11).
  - The Phase 23 and Phase 24 proposals (§2.4 in each) repeat the four conditions as open. The Phase 14 verification addendum
    (`WorkHub_Phase14_Verification_Addendum.md:3`) is the latest Phase 14 status record: "NOT VERIFIED".

Revision 1 said that no written list of conditions existed. That was wrong: the list exists in those proposals, outside the repository.
§4 now uses it.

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
| Permanent delete of Workspace Projects / Folders | **not implemented** (by rule) | `IWorkspaceStore` has no purge or delete for projects or non-empty folders; its only removal is `RemoveEmptyFolderAsync` (empty folder only). Permanent deletion exists only for a Project's **content** Trash (Phase 14): `ProjectTrashPurge.cs:31`, `ProjectTrashPurgePlanner`, PreDelete copies (`PreDeleteNames`, `WorkHubPaths` `PreDelete`). `README.md:162` states the rule. Conditions: §4. |
| Tags on folders or content | **not implemented** | tags belong to Projects only (schema v10, `ProjectTags`; `README.md:269`). |
| Rich text | **not implemented** | notes are plain text, up to 100,000 UTF-16 units (`ProjectNoteModels.cs:113` `MaxContentLength`). |
| Drag and drop | **partly**: the tree has it (R1); **content** (project folders, links, notes) has none | only `RootDropStrip` and the tree set `AllowDrop` (`MainWindow.xaml:1087`, `:1102`); content uses Move to… / Copy / Move to project. The README line still says "drag-and-drop" without this distinction (§2.4). |
| Manual ordering of the Workspace tree | **not implemented**; the column exists | `WorkspaceNodes.SortOrder INTEGER NOT NULL DEFAULT 0` since V003 (`V003_Workspace.cs:47`), indexed with `IX_WorkspaceNodes_ParentId (ParentId, NodeType, SortOrder)` (`:64–65`). Every insert writes `0` (`SqliteWorkspaceStore.cs:1302–1303`) and nothing orders by it: the tree is sorted by `WorkspaceNodeOrder` — type, then culture-insensitive name, then ordinal name, then Id (`WorkspaceRules.cs:182–200`). |
| Manual ordering of Favorites | **not implemented** | Favorites are `OwnerItems` with `IsFavorite = 1` (V002), listed `ORDER BY g.SortOrder, g.Id, i.SortOrder, i.Id` (`SqliteOwnerStore.cs:131`), i.e. group order then the order inside each group. Move up / down is disabled while Favorites is open (`OwnerAreaViewModel.cs:49–50`, `IsFavoritesOpen` `:70`). |
| Password Manager | **not implemented** | `WorkHubPaths.VaultFile` is defined but never created (`WorkHubPaths.cs:72–76`). |

### 2.3 Implemented but with verification still pending (tracked separately, not re-opened here)

- Phase 14 is recorded "NOT VERIFIED" (`WorkHub_Phase14_Verification_Addendum.md:3`); Phase 15–23 items, D10 (Settings toolbar fix)
  and P3 keep their open checks as recorded elsewhere. This proposal does not change or re-verify them.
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
| C1 | **Baseline failure triage** — classify the 23 failures, then (after review) update stale tests and fix approved product defects, so the full suite becomes a real gate | indirect but broad (every later phase gets a green gate); may fix real defects in note autosave / bulk unarchive / tags | low for test-only changes; medium if a product defect in note autosave is found (writes user text) | medium (tests mostly; product fixes listed one by one and approved first) | high (each test is its own oracle) | none |
| C2 | **README sync** for Phases 25–27 (§2.4) | medium (users read the README as the manual) | none | small (docs) | contract check of wording only | none |
| C3 | Content drag and drop (within one project) | medium-high | low–medium (moves rows; Move to… rules exist) | medium; reuses the Phase 25 session / hit-test pattern | high (as Phase 25) | none |
| C4 | Workspace permanent delete (Projects / Folders from the Workspace Trash) | medium | **high** (irreversible; whole subtrees, tags, notes, revisions) | large (v11 migration to lift the delete guards, new purge planner scope, PreDelete reuse) | needs probes on both SQLite builds, purge tests, restore drill, GUI | **yes**: the four recorded conditions (§4.1), all open |
| C5a | Manual ordering of the **Workspace tree** | low–medium | low–medium (writes the existing `SortOrder`; existing rows are all `0`) | medium–large: **no new column and no v11 migration**, but every listing that uses `WorkspaceNodeOrder` for nodes changes (§3.1) | medium (order rules testable without GUI; drag to reorder is GUI) | none; interacts with R1 drag and drop |
| C5b | Manual ordering of **Favorites** | low | low (launcher order only) | small–medium, depending on where the order is stored (§3.2) | high | none; a new column means v11 and a numbering decision |
| C6 | Tags on folders / content | medium | medium (schema v11; search, Manage tags, Copy/Move between projects) | large | medium | none, but schema bump |
| C7 | Rich text notes | medium | medium–high (note format, autosave, search, copy) | large | low–medium | K3 autosave failures (§5.2) should be understood first |
| C8 | Password Manager | high for some users | **high** (secrets, vault format, key handling) | very large | needs a security design | none; needs its own threat model |

### 3.1 C5a — manual ordering of the tree (assessment only)

- **Data.** `WorkspaceNodes.SortOrder` exists since V003 with an index on `(ParentId, NodeType, SortOrder)` (`V003_Workspace.cs:47`,
  `:64–65`). Revision 1's statement that manual ordering needs a new order column and a v11 migration is **withdrawn for the tree**.
  Every existing row holds `0` (insert at `SqliteWorkspaceStore.cs:1302–1303`), so a design must define the order of equal values
  (for example today's `WorkspaceNodeOrder` as tie-break) and what a first manual move writes for its siblings.
- **Compatibility.** No schema change, so older builds open the same database; they keep sorting by name and ignore `SortOrder`.
  Backups and restore are unaffected in format.
- **Change scope.** `WorkspaceNodeOrder` orders nodes in `WorkspaceService.cs:20` (tree listing), `:146` (folder paths),
  `FolderLifecycleConfirmations.cs:41`, search results (`WorkspaceSearchText.cs:115`) and tagged-project listings
  (`TaggedProjectModels.cs:54`); Bulk Archive candidates follow the tree order (B16 checks "the displayed order"). Each would need a
  decision: manual order or name order. Rename, create, move (Move to…, drag and drop) and restore from the Workspace Trash need a
  placement rule. Project **content** listings also use `WorkspaceNodeOrder` (`ProjectContentService.cs:21–23`) but are not tree nodes
  and are not part of C5a.

### 3.2 C5b — manual ordering of Favorites (assessed separately)

- **Data.** Favorites have no order of their own: they are `OwnerItems` with `IsFavorite = 1`, shown in group order and then in each
  item's `OwnerItems.SortOrder` (`SqliteOwnerStore.cs:131`). `OwnerItems.SortOrder` is the order **inside a group** (renumbered at
  `:233–237`), so reusing it would reorder the groups' own lists. A Favorites-only order across groups needs a new value:
  - a new column (for example a favourite position on `OwnerItems`): v11 migration, schema fingerprint, restore upgrade path and the
    release-numbering decision that is also open for C4 (§4.1 condition 4); or
  - an ordered list of item IDs in settings: no schema change, but the order then lives outside the database and outside backups.
- **Change scope.** `OwnerAreaViewModel` Move up / down while Favorites is open (`:49–50`), `ListFavoritesAsync` (`IOwnerStore.cs:53`), and the Phase 16B
  rule that favouriting changes no other column (`IOwnerStore.cs:48`).
- Not proposed for Phase 28.

## 4. Workspace permanent delete (C4): recorded conditions and evidence

`README.md:162` states the product rule. The Phase 19/20/22 proposals set four conditions for lifting it (§1). The closest
precedent is Phase 14 (content Trash): confirmation with a token over exactly what is shown, a validated **PreDelete** copy of the
whole database before deleting, refusal when anything shown changed, Cancel during the backup, complete rollback on error, no Undo,
restore of a backup as the only way back (`README.md:347–376`).

### 4.1 The four recorded conditions (Phase 20 §3.2, Phase 22 §2.4)

| # | Condition | Evidence in hand | Status |
| --- | --- | --- | --- |
| 1 | **Phase 14 verified** on an authorized machine: PreDelete targeted tests, full Release, full Debug, GUI a–f | Latest record: `WorkHub_Phase14_Verification_Addendum.md:3` "NOT VERIFIED" (final source: full Release 2040/0/4; full Debug and GUI a–f pending). No later Phase 14 run is recorded. The Phase 27 full suites at `3678590` include the Phase 14 tests and none is among the 23 failures (§5.2) — supporting only: a later source, no GUI a–f, and Phase 22 §2.4 already noted that a runnable host does not by itself meet this condition | **Open** |
| 2 | **Phase 15 verified** (full Release, GUI G1–G7; also S10 and the 32 MiB Release measurement per Phase 20 §1) | Recorded as pending in every later proposal through Phase 24 (§1 of each); no newer record | **Open** |
| 3 | **Reviewed design note and probe plan** for the delete guards on **both** SQLite builds — System32 `winsqlite3` and the SQLite bundled with Microsoft.Data.Sqlite | Not written (none in the repository or in `outputs\`). The guards are all still present at `3678590`: `TR_WorkspaceNodes_DeleteOnlyEmptyFolder` (`V007_WorkspaceProjectTrash.cs:94`), `TR_Projects_NoDelete` (`:102`), `TR_ProjectFolders/Links/Notes/TrashEntries_ProjectActive_Delete` (`:130, :151, :172, :193`), `TR_WorkspaceNodes_DeleteOnlyLiveFolder` (`V009_WorkspaceFolderLifecycle.cs:149`), `TR_ProjectTags_Delete` (`V010_ProjectTags.cs:87`) | **Open** |
| 4 | **Decisions on PreDelete retention** (incl. a disk-space warning) **and on v11 numbering** | PreDelete copies are "kept forever" (`PreDeleteNames.cs:7–9`) and "never removed automatically" (`README.md:540–544`). A Workspace purge needs a migration (v11) to lift the guards; v9 and v10 are still in no published release (tags `v1.0.0`, `v1.1.0`, `v1.2.0-rc.1`), so the numbering is open | **Open** |

Also still true (Phase 20 §3.2): the PreDelete planner refuses a Project whose effective state is Trashed
(`ProjectTrashPurgePlanner`), its token and copy check cover one Project's **content** Trash, and each purge adds a full database copy
that is never pruned. A Workspace purge needs the opposite rule and a new token scope.

### 4.2 Supplementary evidence (proposed in Revision 1; in addition to §4.1, not a replacement)

1. Approval to change the stated rule of `README.md:162` (a product decision).
2. A complete list of every table and row that belongs to a Workspace Project or Folder subtree (nodes, project details,
   `ProjectTags`, project folders, links, notes and revisions, project Trash entries, archive / trash markers) with a test that no
   dependent row is left behind.
3. Rules for a trashed folder that contains archived or separately trashed items, and for other windows that show any of them.
4. A restore drill from the PreDelete copy for a deleted subtree (GUI, test profile).

**Recommendation: not Phase 28.** All four recorded conditions are open. Keep C4 out of the proposed scope; P28-Q7 stays pending.

## 5. Proposed scope: Phase 28 = C1 (baseline failure triage) + C2 (README sync)

### 5.1 Why this pair
- It removes the standing weakness of every recent acceptance gate (a failing full suite judged by name lists) before larger schema
  work (C5b, C6) or irreversible features (C4).
- It needs no schema, migration, settings or package change, and no user-visible behaviour change unless an approved product defect
  is fixed.
- C2 is small and closes documentation drift created by Phases 25–27.
- C3 (content drag and drop) is the strongest **user-facing** alternative; see P28-Q1.

### 5.2 C1 — two steps with a review stop between them

**Step 1 — investigation (no fix).**
- Produce a triage list of **all 23** failing tests (Debug and Release). For each: test name, configuration(s), symptom, evidence,
  verdict and proposed handling.
- Verdict, one of four:
  - *stale test*: the expectation predates an approved change; cite the approving phase or README line.
  - *product defect*: describe the wrong behaviour and its user impact; give a reproduction.
  - *environment / timing*: show the evidence (for B16 the measurements of §5.3).
  - *insufficient evidence*: say what is missing and how to get it.
- Step 1 changes no test assertion and no product code. Any measurement or diagnostic helper stays local and out of git; its output
  is attached as evidence.
- Step 1 ends with the triage list committed as a document on the phase branch, pushed, and a **stop for Codex review**.

**Review stop.** Codex decides, per test: which stale tests are updated (and how), which product defects are fixed in Phase 28 —
in particular **K3 note autosave** and **K4 lifecycle / tag rules** — which "insufficient evidence" items get more investigation, the
B16 handling (P28-Q4), and any exception under P28-Q3, by name.

**Step 2 — approved changes only.**
- A stale test is updated with a citation of its source and keeps its intent; it is never deleted.
- Each approved product defect gets a regression that **reproduces the defect before the fix and passes after it**: the regression
  is run at the commit before the fix (fails) and at the fix commit (passes), and both results are reported.
- No test is skipped or quarantined without an approved reason (P28-Q3).
- Goal: full Debug and Release **green**. Any exception must be approved under P28-Q3 and listed by name with its reason.

**First grouping from symptoms — hypotheses for Step 1, not verdicts:**

| Hypothesis | Failures (Debug = Release) | Symptom | What Step 1 must establish |
| --- | --- | --- | --- |
| K1 stale structural expectations (4) | `Phase13AUiContractTests.NewShortcuts_DoNotCollideWithExistingBindings`; `WorkspaceViewModelTests.DeferredActions_AreNotExposed`; `FolderLifecycleEnforcementTests.EveryStoreWriteMethod_HasACase`; `TagRenameStoreTests.R2a_…` | Ctrl+A bound in `BulkArchiveWindow.xaml`; command list grew; store write-method list grew; tag order `["Extra","clientA"]` vs `["clientA","Extra"]` | whether each expectation predates a later approved feature (Bulk Archive Ctrl+A at `README.md:188`; new store methods such as `ArchiveProjectInPlaceAsync`, `ApplyTag*`) — and, for the tag order, whether the order rule itself changed |
| K2 `ProjectDetails` equality (4) | `WorkspaceServiceTests.Project_DetailsRoundTrip_…`; `WorkspaceViewModelTests.EditProject_ShowsSavedDetails_…`; `WorkspaceDialogLifecycleTests.EditProject(succeed: True/False)` | `Assert.Equal` on `ProjectDetails` records "Values differ" with identical printed fields | whether record equality over a later collection member (tags) compares references; the fix site (assertion vs record) is decided at the review stop |
| K3 note autosave timing (7) | `NoteEditorAutoSaveTests` A4, A4b, A4d, A5, A6, A14, A14b | second save at 1:00 instead of 0:47; revision 1 instead of 2; zero prompts instead of one | **possible product defect** (autosave writes user text): whether the fake clock / gate no longer matches the editor, or the max-wait / during-write rules regressed |
| K4 bulk / tag view-model rules (7) | `BulkArchiveViewModelTests.B20_…(xLoaded: False/True)`; `BulkUnarchiveViewModelTests.BU6i_…`, `BU8c_…`, `BU20_…`; `ManageTagsDeleteViewModelTests.TD_VM2_…`; `WorkspaceSearchViewModelTests.V2_V3_InfoTagChips_…` | a moved-into-archived project still listed; a selection not cleared; slot rule not observed; a late preview not dropped; a chip result shows "name" instead of "Tag: …" | per test: stale expectation or lifecycle / tag rule regression |
| K5 B16 (1) | `BulkArchiveViewModelTests.B16_501Projects_TheChecklistShows500WithTheLimitNotice_AndArchivesExactlyTheShown500` (`BulkArchiveViewModelTests.cs:1217`) | **timeout of 60 s; cause not determined.** The bound is `BodyTimeout` (`:33`), applied to the **whole case** through `InContext` (`:60`): seeding 501 Projects, building the area, loading the checklist, 500 archive calls, the checks and `Settle`. Teardown has its own 30 s bound (`TeardownBound`, `:34`, used by `Dispose` `:48–50`); a teardown note seen in some runs is a separate item | where the time goes (§5.3) |

### 5.3 B16 measurement design (described only; not run in this revision)

- **Measured segments**, each timed separately inside one run:
  - S1 seeding: the folder and the 501 Projects created by the fixture;
  - S2 area build and selection of the folder;
  - S3 checklist load: from starting `ArchiveProjectsInFolderCommand` to the dialog callback (candidate read and the 500 rows);
  - S4 the 500 archive calls: from Select all / confirm to the command's completion (total, plus per-call minimum / median / maximum
    if the fake store's call log allows it);
  - S5 checks: the assertions, including the database count, and `Settle`;
  - teardown: `Dispose` duration and whether the teardown bound is hit, **recorded separately** from the 60 s case result.
- **Runs:** Debug and Release; B16 alone (filtered) and inside the full suite; at least three runs each. Record host and configuration.
- **Decision from the numbers** (proposed at the review stop, P28-Q4):
  - S1 dominates → adjust the fixture (seed the rows faster); product code unchanged;
  - S3 or S4 dominates → product performance problem → performance fix, with the same measurements before and after;
  - no segment is unreasonable and the total exceeds 60 s only under full-suite load → change the bound for this test only, with the
    numbers recorded;
  - teardown failures → handled as their own item.
- **Assertions that stay** whatever is chosen: the checklist shows exactly 500 rows with the limit notice; exactly the shown 500 are
  archived, in the displayed order; the 501st is not called and stays unchanged; the banner reads "Archived 500 projects."

### 5.4 C2 — README sync

- Toolbars (`README.md:104–115`): add the per-button lists, groups and icons, the More placement (end of the tree toolbar while some
  buttons are hidden, beside search while the toolbar is collapsed; content More after the content toolbar), "Customize buttons…",
  the `ui.workspace.treeButtons` / `contentButtons` keys, and older-build compatibility (TB-M4).
- Phase 26: which Workspace and content results hide after 5 s, which stay (errors, Undo / Details, partial results), and the
  pointer / focus rules.
- `README.md:400`: say "drag and drop of content" instead of "drag-and-drop" (tree drag and drop exists).

### 5.5 User flow
No new screens. Users see a change only if an approved K3/K4 product defect is fixed (for example note autosave saving at the
documented 30-second mark). README readers get an up-to-date manual.

### 5.6 Out of scope (Phase 28)
C3–C8 (C4, C5a and C5b included); any schema, migration, settings key, package or version change; new commands or keys; Phase 14–23 /
D10 / P3 items; release.

### 5.7 Data and Settings impact
None planned. If an approved K3 fix changes when note autosave writes, it must keep every existing guarantee (`README.md:317–324`:
never overwrite a change made elsewhere, never retry on its own, never replace the text on screen).

### 5.8 Regressions to keep
- All tests passing today (2,922 per configuration) keep passing; Phase 25–27 target groups and contracts unchanged.
- Note editor, autosave and conflict tests that pass today; Bulk Archive / Unarchive and Manage tags contracts that pass today.
- B16's assertions on the 500-row limit and on archiving exactly the shown 500 (§5.3).
- TB-M4 compatibility (no settings change).

## 6. Acceptance tests (design level)

### 6.1 Step 1 and the review stop
- **BT-1** the Step 1 triage list covers all 23 failing names in both configurations; each has one of the four verdicts (stale test /
  product defect / environment or timing / insufficient evidence) with its evidence. K1–K5 appear only as hypothesis labels.
- **BT-2** no test assertion and no product code change is committed before Codex has approved the triage list. The approval names each
  test to update, each product defect to fix (K3 and K4 explicitly), the B16 handling, and any P28-Q3 exception.

### 6.2 Step 2 changes
- **BT-3** every stale-test update cites its source, keeps the original intent and deletes no test (reviewable diff per test).
- **BT-4** every approved product defect has a regression that fails at the commit before the fix and passes at the fix commit; the
  report gives the test name, both SHAs and both results.
- **BT-5** B16: the segment times S1–S5 and teardown (§5.3) are reported for Debug and Release, alone and inside the full suite; the
  chosen handling follows the decision rule; the 500-row, limit-notice and "exactly the shown 500" assertions are unchanged.

### 6.3 Suite gate
- **BT-6** full Debug and full Release: 0 failed, or exactly the exceptions approved under P28-Q3, listed by name with their reasons;
  6 skipped unchanged unless a skip is approved; the same names in both configurations.
- **BT-7** two consecutive full runs per configuration give the same result (no flaky item hidden by one green run).
- **BT-8** if a K3 fix is approved: the autosave timing tests pass with the documented rules (3 s after the last change, at the latest
  30 s while typing, revision handling during a write, one prompt on repeated close).

### 6.4 Contract
- **TG28-C1** README Toolbars section names the per-button lists, both More places, "Customize buttons…" and the two settings keys;
  README mentions the 5-second auto-hide and its exceptions; `README.md` no longer lists tree drag and drop as unavailable.
- **TG28-C2** no test was removed or newly skipped unless it is in the approved P28-Q3 list.

### 6.5 GUI (Windows, test profile; only for approved product defects that change behaviour)
- **GT28-1** (if an approved K3 fix changes product code) note autosave on a test profile: typing continuously saves at about 30 s,
  then about 3 s after the last change; a change made in another window is never overwritten.
- **GT28-2** (if an approved K4 fix changes product code) the affected Bulk Archive / Unarchive or Manage tags flow on a test profile.

## 7. Open decisions (all pending review)

- **P28-Q1 scope:** (a) C1 + C2 with the Step 1 → review → Step 2 structure (recommended); (b) C3 content drag and drop (+ C2);
  (c) C1 + C2 + C3 in one phase (larger).
- **P28-Q2 K1/K2 changes:** (a) update stale tests with a citation of the approving phase (recommended); (b) change product code to
  match the old tests where review prefers the old behaviour (case by case, at the review stop).
- **P28-Q3 items that cannot be fixed in Phase 28:** (a) none — the gate must be green (recommended goal); (b) an approved list,
  each item by name with its reason, compared automatically by the gate; (c) mark them skipped with a reason. Under (b) or (c) every
  exception needs approval and is listed by name.
- **P28-Q4 B16 (K5):** measure first (§5.3), then choose at the review stop: (a) performance fix of the checklist / archive path;
  (b) fixture change (faster seeding); (c) a different bound for this test only, with the numbers recorded; (d) a separate
  "performance" category run outside the default suite. Recommended: decide from the measurements; no option is chosen in advance.
- **P28-Q5 K3 defects:** if Step 1 shows a product defect in note autosave, (a) fix it in Phase 28 after approval, with BT-4, BT-8 and
  GT28-1 (recommended); (b) record it and move it to its own phase.
- **P28-Q6 README:** (a) sync now as C2 (recommended); (b) update the README in each later phase only.
- **P28-Q7 C4 (Workspace permanent delete):** (a) keep the `README.md:162` rule and leave C4 out until the four recorded conditions
  (§4.1) are met and the supplementary evidence (§4.2) exists (recommended); (b) plan an evidence-only phase next (for example the
  condition 3 design note and probe plan).

## 8. Not changed by this proposal

No source, test, schema, settings, package or version change in this revision. No build, test run, probe, tag or release.
