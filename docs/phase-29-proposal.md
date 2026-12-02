# WorkHub Phase 29 proposal: roadmap status after Phase 28, and a scope for Phase 29

Status: **Revision 2 with amendments R2a and R2b — approved; P29-Q1…Q8 decided as recommended (§7).** Implemented on
`codex/phase-29-roadmap` (§9); **every Phase 29 verification is pending** (no test, GUI case or suite has been run).
Baseline: `main` = `adaf13301217d5a18a33e2a058cfa2f2491e327e` (Phase 28 merged by fast-forward). Branch: `codex/phase-29-roadmap`
(Revision 1 = `8b9b57f`, Revision 2 = `cfd2bef`). Use the tracked .NET 10 solution; real profiles stay out of scope; no release.

### Revision 1 → Revision 2

| Area | Revision 1 (`8b9b57f`) | Revision 2 |
| --- | --- | --- |
| Drag session | "the container the row was listed in" as expected source | §5.3: the data captured at drag start (view instance, Project, kind and id, observed source container, load version, session id); at drop the session, the view's visit and the target are re-validated against the current view; leaving and returning to the same folder is a new visit |
| Slot and WPF effect | "no drag while busy" | §5.4: the conditions are re-checked and the slot is taken synchronously on the UI thread before the first `await`; the Drop handler reports `DragDropEffects.Move` only for an accepted drop holding the slot, otherwise `None`; **Move to…** gets `!IsWriteBusy` (listed for review) and a re-check after its target read |
| Write vs list update | one outcome step | §5.5: a committed Move stands whatever happens to the view; a stale visit's callback changes no list, selection or banner; the list update is its own step whose failure keeps the move and says so (Phase 25 pattern); a failed reconcile after a typed refusal keeps the refusal text |
| Acceptance | CD-1–CD-8, TG29-C1/C2, GT29-1–4 | CD-6 extended (banner); new CD-9–CD-15; TG29-C3/C4; GT29-5/6; §6.5 says which cases prove the view model / wiring and which WPF behaviour only the GUI can confirm |
| Outcomes, risks | short | §5.6 outcome table; §5.8 risks |
| Earlier phases (§2.2, §4) | "every automated test … green" | full suite passed on the Phase 28 code (0 failed, **6 skipped**); the separate acceptance of Phase 14–23, D10 and P3 stays pending |
| Evidence §0, decisions §7 | — | unchanged (P29-Q1–Q8 pending) |

### Revision 2 (`cfd2bef`) → amendment R2a

R2a changes only the slot lifetime and the list update after a drop; everything else in Revision 2 stands.

| Area | Revision 2 | Amendment R2a |
| --- | --- | --- |
| Slot lifetime (§5.2 step 5, §5.4) | released in a `finally` right after the store call, before the list update | still taken synchronously before the first `await`; now **held through the store call and the list update or reconcile that follows it**, released in one `finally` after that step ends — also when the read fails or the source visit is no longer current. Throughout, a second drop gets `None`, **Move to…** stays blocked, no second Move is made |
| List update after `Moved` (§5.5) | "the row leaves the list and the current container is re-read once" | §5.5 step 3: an **in-visit re-read** that does not call `NavigateAsync`, does not increment `_loadVersion`, does not clear the list or the selection when it starts, and returns `Updated`, `Failed` or `Superseded`; the view and visit are checked before the read and again after its `await`, before any change to the list, selection or banner; a late result or failure for a changed visit is discarded |
| Partial result (§5.5, §5.6) | "Moved … The list could not be updated." when the update throws | same persistent text for a failed re-read in a current visit; never "Nothing was changed"; Move never repeated. A failed reconcile after a typed refusal keeps the refusal text, and the slot is released after that reconcile ends |
| Outcomes, risks (§5.6, §5.8) | slot "released after the call" | slot column follows the new release point; new rows for a re-read failed / superseded; new risk: a slow list step keeps the slot |
| Acceptance (§6.1, §6.2, §6.5) | CD-1–CD-15, TG29-C1–C4 | CD-6 split into CD-6a (store write held, as before) and **CD-6b** (Move committed, re-read held, navigation); **new CD-16** (gate after commit); CD-12 kept for the store-held phase; CD-13 / CD-14 synced to the new release point; **new TG29-C5** |
| Evidence §0, GUI §6.3, decisions §7 | — | unchanged: Phase 28 evidence by SHA (2,960 passed / 0 failed / 6 skipped per configuration at `92eee32`; O2 cause still unknown); P29-Q1–Q8 pending |

### Amendment R2a (`1260c02`) → amendment R2b

R2b changes only what the in-visit re-read after a committed `Moved` does when the source visit is still current; the R2a rules
stand (no `NavigateAsync`, the visit's cancellation token, re-check after the `await`, slot held until the outcome is applied or
discarded and released in the `finally`; CD-6b and CD-16 unchanged).

| Area | Amendment R2a | Amendment R2b |
| --- | --- | --- |
| Re-read outcomes (§5.5 step 3) | `Updated`, `Failed` (read threw **or** returned a container problem), `Superseded` | `Failed` split: **`ReadFailed`** — the read threw (transient): list and selection kept except the moved row, persistent "Moved … The list could not be updated."; **`ContainerUnavailable`** — the read returned `ProjectTrashed`, `FolderTrashed`, `ProjectNotFound`, `FolderNotFound` or `WrongProject`: the view takes the same container state as the existing load flow (`LoadAsync`, `ProjectContentViewModel.cs:555–568`), old rows can no longer start a drag or a write, `ProjectTrashed` calls `ObserveProjectTrashed()` |
| Banner for an unavailable container | "Moved … The list could not be updated." | "Moved “X” to “F”." (persistent) beside the existing container message; the Move is never reported as failed |
| Outcomes, risks (§5.6, §5.8) | one row for a failed re-read | separate rows for `ReadFailed` and `ContainerUnavailable` (incl. `ProjectTrashed` with Workspace reconcile); new risk on the old callback after reconcile |
| Acceptance (§6.1, §6.5) | CD-13 one case plus a container-problem variant | CD-13 split: **CD-13a** read failure after commit; **CD-13b** container unavailable after commit (`ProjectTrashed`, `FolderTrashed`, not found) |
| Evidence §0, GUI §6.3, decisions §7 | — | unchanged: Phase 28 evidence by SHA (2,960 passed / 0 failed / 6 skipped per configuration at `92eee32`; O2 cause still unknown); P29-Q1–Q8 pending |

## 0. Phase 28 milestone and evidence carried over

Phase 28 closed at `adaf133` (fast-forward of `codex/phase-28-roadmap` onto `3678590`; commits `49f3e69`, `033317f`, `20c1a64`,
`3d065bc`, `2548007`, `2545fd0`, `2fdb071`, `8eadb56`, `97c5bab`, `92eee32`, `adaf133`). Scope: the Phase 28 proposal and reports,
the stale-test and autosave-harness fixes, B20, TD-VM2, the Q4 count batching, the Delete Apply list lock and the README sync (Q6).
Summary of `docs/phase-28-step2-report.md` (Windows, test data and test profiles only):

| SHA | Evidence | Result |
| --- | --- | --- |
| `2fdb071` | The 23 Phase 27 baseline cases, Debug and Release | all pass |
| `2fdb071` | Full suite, 3 runs per configuration | each run 2,957 passed / 0 failed / 6 skipped |
| `2fdb071` | B16 before/after (Q4), interleaved with `20c1a64` | before: 8/8 timeouts; after: 12/12 pass (alone 9.8–11.1 s, full suite 46.8–57.2 s) |
| `92eee32` | Targeted (Manage tags, Phase 13A/21–24/27/28 contracts), Debug and Release | 115/115 each |
| `92eee32` | Full suite, 1 run per configuration | 2,960 passed / 0 failed / 6 skipped each |
| `92eee32` | GUI GT28-3 (Delete Apply list lock, real mouse and keys) | 8/8 PASS |

Decided in Phase 28: Q4 keeps the count batching (`2fdb071`), the B16 fixture, the 60 s timeout and the assertions. **O2** did not
recur in any Phase 28 run; its cause is still unknown. Phase 15–23, D10 (the Settings toolbar fix) and P3 stay tracked separately.
Known margin: B16 in the full suite needs 46.8–57.2 s of its 60 s, mostly the fixture's seeding under load (Phase 28 report §7).

## 1. Sources

- `README.md` at `adaf133` (synced in Phase 28): `:425` "Not available yet: permanent delete of projects or folders of the Workspace,
  tags on folders or content, rich text, drag and drop of a project's content … and manual ordering (including of Favorites)";
  `:532` the vault file "is not created until Password Manager setup (later phase)"; `:187` the rule that Workspace Projects and
  Folders are never permanently deleted.
- `docs/phase-28-proposal.md` Revision 2: candidates C1–C8, the four recorded conditions for Workspace permanent delete (§4.1) and the
  tree / Favorites ordering split (§3.1–3.2).
- The earlier proposals and reports kept outside the repository (the Phase 14–24 documents in the local Codex `outputs\` folder),
  as cited in Phase 28 Revision 2 §1.

## 2. What the code at `adaf133` does

### 2.1 Implemented and verified

| Item | Code | Verification |
| --- | --- | --- |
| Workspace tree drag and drop, empty-space click (Phase 25) | `WorkspaceAreaViewModel.DragDrop.cs:222` `MoveByDropAsync`; `WorkspaceTreeHitTest.cs` | Phase 25 GUI evidence; suites green in Phase 28 |
| Operation messages hide after 5 s (Phase 26) | `BannerAutoDismiss`; `ProjectContentViewModel.ShowBanner(…, BannerKind.AutoDismiss)` `:270`, `:967` | Phase 26 evidence |
| Per-button toolbar visibility (Phase 27) | `WorkspaceToolbarButtons.cs` | Phase 27 GT27-1–10, TB-M4 |
| Phase 28 fixes (B20, TD-VM2, Q4, list lock) | `WorkspaceAreaViewModel.ApplyNotLive`, `RefreshPanelCounts`; `ManageTagsViewModel.IsRowSelectionEnabled` | §0 |

### 2.2 Code present, separate acceptance still pending (tracked separately; not re-opened here)

The full suite passed on the Phase 28 code (`2fdb071`, `92eee32`: 0 failed, **6 skipped** in each configuration), so the automated
tests of these phases that run in it pass at a later source. That is not their own acceptance: each phase's acceptance record —
mainly GUI cases never run while Smart App Control blocked the test assembly — stays **pending**:

| Phase | What stays pending (per its own report / proposal) |
| --- | --- |
| 14 (Project-Trash permanent delete + PreDelete, `e3cd895`) | recorded "NOT VERIFIED"; GUI a–f |
| 15 (Copy / Move between Projects, `2b8d3c4`) | GUI G1–G7, S10, the 32 MiB Release measurement |
| 16 (window state, Owner Favorites) | GUI W1–W11 |
| 17 (Project tags) incl. **P3** (search timing with tags) | P3 and the Phase 17 GUI cases |
| 18 (note autosave) | GUI N1–N9 |
| 19 / 20 (Bulk Archive / Unarchive) | GUI G1–G9 / the Phase 20 GUI cases |
| 21 / 22 / 23 (tag rename-merge / delete / close-refresh) | GT1–GT6 / GD1–GD8 / GP1–GP3 |
| D10 (Settings toolbar fix, `0fe1158`) | its kit stopped before build |

### 2.3 Not implemented

| Item | Evidence at `adaf133` |
| --- | --- |
| **Drag and drop of a project's content** (folders, links, notes) | Only `RootDropStrip` and the tree set `AllowDrop` (`MainWindow.xaml:1087`, `:1102`); `ContentList` (`:1843`) has no drag or drop handler. Content moves go through **Move to…** (`ProjectContentViewModel.MoveAsync`, `:774`, which opens `ProjectContentMoveViewModel`; the dialog makes the store call) |
| Manual ordering of the tree | `WorkspaceNodes.SortOrder` exists since V003 but is unused; order by `WorkspaceNodeOrder` (`WorkspaceRules.cs:182`) |
| Manual ordering of Favorites | no Favorites-only order value (`SqliteOwnerStore.cs:131`) |
| Tags on folders or content | `ProjectTags` references Projects only (V010) |
| Rich text notes | plain text (`ProjectNoteModels.cs:113`) |
| Workspace permanent delete | rule `README.md:187`; delete guards in V007 / V009 / V010 (§4) |
| Password Manager | `WorkHubPaths.VaultFile` never created (`WorkHubPaths.cs:72–76`) |

## 3. Candidates for Phase 29

| # | Candidate | User value | Data risk | Size | Testability |
| --- | --- | --- | --- | --- | --- |
| **D1** | **Content drag and drop within one Project** (move only) | medium–high (the last missing piece of the Phase 25 interaction set; README `:425`) | low–medium: the same store writes as Move to… (`MoveFolderAsync` / `MoveLinkAsync` / `MoveNoteAsync`, `ProjectContentService.cs:121`, `:125`, `:202`) with their existing refusals (`ContentMoveOutcome`) | medium: view model + view wiring + one Move to… guard; no store or schema change | high: view-model tests with the existing gated stores; XAML / code-behind contracts; GUI with real mouse as in Phase 25 |
| D2 | Verification of the pending acceptance of Phases 14–23, D10, P3 | indirect but broad (release readiness; closes the oldest open records; meets part of the permanent-delete conditions) | none (test profiles) | large (many GUI cases, several kits) | high, but GUI-heavy and long |
| D3 | Manual ordering of the tree (C5a) | low–medium | low–medium (writes the existing `SortOrder`) | medium–large: every listing using `WorkspaceNodeOrder` must choose | medium |
| D4 | Tags on folders / content (C6) | medium | medium: schema v11, search, Copy/Move | large | medium |
| D5 | Workspace permanent delete (C4) | medium | **high, irreversible** | large (v11 to lift the guards) | **blocked** (§4) |
| D6 | Rich text (C7), Password Manager (C8), Favorites ordering (C5b) | varies | medium–high | large | low–medium |

## 4. Workspace permanent delete: the four recorded conditions, re-checked

| # | Condition (Phase 28 Revision 2 §4.1) | Evidence now | Status |
| --- | --- | --- | --- |
| 1 | Phase 14 verified (PreDelete targeted tests, full Release, full Debug, GUI a–f) | The full suite passed on the Phase 28 code in Debug and Release (0 failed, 6 skipped) and contains the Phase 14 tests — a later source, not Phase 14's own record. GUI a–f not run | **Open** |
| 2 | Phase 15 verified (full Release, GUI G1–G7; S10, 32 MiB) | Full suite as above; GUI G1–G7, S10 and the 32 MiB measurement not run | **Open** |
| 3 | Reviewed design note + probe plan for the delete guards on `winsqlite3` and the SQLite of Microsoft.Data.Sqlite | Not written | **Open** |
| 4 | PreDelete retention and v11 numbering decided | PreDelete copies never removed automatically (`README.md:566`); v9 / v10 still in no published release (tags `v1.0.0`, `v1.1.0`, `v1.2.0-rc.1`) | **Open** |

Supplementary evidence (table list, dependent rows, nested states, Restore drill from PreDelete) is also still missing.
**Recommendation: not Phase 29.** D2 would move conditions 1 and 2 forward if chosen (P29-Q2).

## 5. Proposed scope: Phase 29 = D1, content drag and drop within one Project

### 5.1 Why
- It completes the README's remaining interaction gap with no schema, migration, settings key or package, reusing reviewed store
  writes and their refusals.
- It follows a proven pattern (Phase 25 tree drop: session, re-validation, result banner, no confirmation, no Undo, "moved but the
  tree could not be updated"; Phase 26 banner kinds), so the tree and the content list behave alike.
- D2 is the strongest alternative (P29-Q1/Q2); D3–D6 are larger or blocked.

### 5.2 User flow
1. In a project's content list the user drags a folder, link or note row.
2. **Drop targets** (P29-Q3): a **folder row** of the same list (move into it), or a **breadcrumb segment of an ancestor** (the
   project root or a parent folder; move up there). Not targets: the dragged row, a link or note row, the current container's own
   crumb, anything outside this content view (the tree, another project, another window).
3. The pointer shows Move only over a valid target; elsewhere it shows "no drop".
4. On drop the move is written at once (no dialog, no confirmation, no Undo — P29-Q4); the outcome is shown per §5.6.
5. While a drop's write and the list update or reconcile after it run (R2a), the content write slot is held: a second drop is
   refused and **Move to…**, Move to Trash, Undo, Copy and Move to another project are disabled, as for every content write today.
6. No drag starts while the slot is busy, while the project's Trash is open, or for a project in the Workspace Trash (read-only).
   An archived project's content stays writable (Phase 12 / D11), so drag works there.
7. Keyboard users keep **Move to…** (no keyboard drag).

### 5.3 The drag session (bound to the source visit)

**Captured at drag start** (a `ContentDragSession`, owned by the `ProjectContentViewModel`, one at a time):

| Field | Meaning |
| --- | --- |
| `View` | the `ProjectContentViewModel` instance (reference identity; a new instance is created per selected Project, `WorkspaceAreaViewModel.cs:660`) |
| `ProjectNodeId` | the Project shown |
| `Kind`, `ItemId` | the dragged row's `ContentRef` (data, never the recycled `ListViewItem` container) |
| `SourceContainerId` | the container the row was listed in (`CurrentFolderId` of that load; null = root) — sent as `expected` to the store |
| `LoadVersion` | `_loadVersion` of that load |
| `SessionId` | a new number per drag; ending or cancelling the drag retires it |

A drag starts only if the view is ready, not deactivated, the Trash is closed, the slot is free and the row belongs to the current
load.

**Re-validated at DragOver and again at Drop**, against the view as it is now:
- the session is the current one (`SessionId`), and `View` is the content view the area shows now (another Project → stale);
- the view is still in the same visit: not deactivated, Trash closed, and `_loadVersion == LoadVersion`. Every navigation
  increments `_loadVersion` (`NavigateAsync`, `ProjectContentViewModel.cs:513–515`; also deactivation `:500` and opening the Trash),
  **including leaving a folder and returning to the
  same folder**, so that is a new visit and the session is stale;
- the dragged item is still a row of the current `Items`, and the target is a folder row of the current `Items` (not the item, not
  a descendant known to the view) or an ancestor crumb of the current `Breadcrumb` — resolved from the data under the pointer at
  drop time, never from an element captured earlier.

A stale session or an invalid target: `DragDropEffects.None`, no store call, the banner and any Undo unchanged.

### 5.4 Slot and WPF effect at Drop

- **Synchronous decision.** The view's Drop handler calls a synchronous view-model method (e.g. `TryBeginDrop(session, target)`) on
  the UI thread. It re-validates §5.3, checks `!IsWriteBusy`, and — only if all hold — **takes the slot** (`IsWriteBusy = true`)
  before returning. No `await` happens before that point. The handler sets `e.Effects = DragDropEffects.Move` only when the method
  accepted the drop (slot taken); otherwise `DragDropEffects.None`.
- **Slot taken between DragOver and Drop** (for example a Move to Trash started by a key press during the drag): the drop is
  refused with `None`, no store call, the banner and the current Undo unchanged.
- **Write start.** The accepted drop then starts its write (tracked as `CurrentDropOperation`): the existing write rule applies —
  the current Undo is withdrawn when the write starts (`BeginWrite`, `ProjectContentViewModel.cs:816–821`), as for Move to Trash.
- **Slot held through the list step (R2a).** The slot stays taken for the store call **and** for the step that follows it: the
  in-visit re-read after `Moved` (§5.5 step 3) or the source reconcile after a typed refusal (§5.5 step 4). It is released
  (`EndWrite`) in one `finally` that encloses both, after that step has ended and its result has been applied (or discarded), in
  every case: `Moved` with the re-read `Updated`, `Failed` or `Superseded`; `AlreadyThere`; a typed refusal with or without a
  reconcile, and whether the reconcile succeeds or fails; an exception from the store; a source visit that is no longer current
  when the store call returns (no list step runs; released right away).
- **While the slot is held** — store call and list step alike — a second drop is refused at `TryBeginDrop` with `None` and no store
  call; **Move to…** cannot execute and a direct invocation opens no dialog (below); no second Move is ever made for the drop.
- **Move to… today** (`MoveCommand = new AsyncRelayCommand(MoveAsync, HasSelection, …)`, `:130`) does not look at the slot, unlike
  Move to Trash, Undo, Copy and Move to another project (`:138–144`, `… && !IsWriteBusy`). Its dialog makes its own store call.
  **Proposed changes for review:**
  1. `MoveCommand` can execute only when `HasSelection() && !IsWriteBusy` (same rule as the other content writes), and is
     re-evaluated when `IsWriteBusy` changes;
  2. `MoveAsync` returns at once when `IsWriteBusy` is set at entry (a direct invocation while a drop holds the slot), and checks again
     after its target read (`ListFolderMoveTargetsAsync`) before opening the dialog;
  3. nothing else: with the slot free the dialog opens and writes exactly as today (it does not take the slot; while it is open the
     window is modal, so no drag can start).

### 5.5 Write result separate from the list update

1. **Write step.** One store call per accepted drop with `expected = SourceContainerId`. Its result is final: a committed `Moved`
   stands whatever the user does next (navigating, another Project); nothing undoes or repeats it.
2. **Visit check.** If the source visit is no longer current (the token check used by Move to Trash, `IsEligible`,
   `ProjectContentViewModel.cs:812–813`, plus the `View` identity), the callback applies **nothing**: no list change, no selection
   change, no banner — the new visit is untouched; the next load shows the moved item where it is.
3. **List update step — in-visit re-read (R2a, outcomes split in R2b)** (only for `Moved` and a current visit), e.g.
   `RefreshAfterDropAsync(session, token)` returning `Updated`, `ReadFailed`, `ContainerUnavailable` or `Superseded`:
   - **Not a navigation.** It does not call `NavigateAsync`, does not increment `_loadVersion`, and at its start does not clear
     `Items`, `SelectedItem`, the breadcrumb, `LoadError` or `ContainerMessage`, and does not set `IsLoading`. It reads the current
     container once (`ListAsync(ProjectNodeId, CurrentFolderId, …)`) with the visit's cancellation token (`_loadCts`), which any
     navigation cancels.
   - **Visit check before and after.** Before the read and again after its `await` — before any change to the list, the selection
     or the banner — it checks that `View` is still the content view the area shows and that the token is still eligible
     (`IsEligible`: not deactivated, Trash closed, same `_loadVersion`, same container). If either check fails the result is
     `Superseded`: the read's result **or its late failure** (including the cancellation) is discarded, nothing in the view is
     touched, nothing is logged as a list failure. The committed Move stays in the database.
   - **`Updated`** (current visit, the read returned a listing): `Items` is updated in place to match the listing — the moved row
     leaves, rows still listed keep their instance, so the selection stays if its row stays and is cleared otherwise — then the banner
     "Moved “X” to “F”." is shown (auto-hides, P29-Q5).
   - **`ReadFailed`** (R2b; current visit, the read **threw** — a transient failure such as a busy database): the list and the
     selection stay as they were, except that the moved row leaves if still shown (and the selection is cleared if it was that row);
     the failure is logged without names; the banner is "Moved “X” to “F”. The list could not be updated." — **persistent** under
     the Phase 26 rules (never auto-hidden). The remaining rows stay usable as before; the next navigation or Retry reads the
     container again.
   - **`ContainerUnavailable`** (R2b; current visit, the read **returned** a typed container problem instead of a listing:
     `ProjectTrashed`, `FolderTrashed`, `ProjectNotFound`, `FolderNotFound`, `WrongProject`). The view takes the state the existing
     load flow gives that container (`LoadAsync`, `ProjectContentViewModel.cs:555–568`), applied in place, still without a
     navigation:
     - **Shown state:** `SelectedItem = null`, `Items` cleared, `_isLoaded = false` (so `IsReady` and `IsEmpty` are false),
       `ContainerMessage` set with the existing texts — `ProjectTrashed` → `WorkspaceService.ProjectInTrash`, `FolderTrashed` →
       "This folder is in the Trash.", `ProjectNotFound` → "This project no longer exists.", `FolderNotFound` / `WrongProject` →
       "This folder no longer exists."; `IsFolderMissing` raised (so Up leaves a missing folder as today, `:621`). The breadcrumb,
       `_loadVersion`, `LoadError` and `IsLoading` are not touched.
     - **Old rows blocked:** with `Items` empty and `IsReady` false, `HasSelection()` (`:625`) is false, so Move to…, Move to Trash,
       Copy and Move to another project cannot execute and their entry checks (`:834`, `:1021`) refuse a direct call; a drag cannot
       start (§5.3: the view must be ready and the row must belong to the current `Items`); a row object still referenced elsewhere
       (a context menu, a pending check) finds no row and is discarded (`AcceptingRow`). The commands are re-evaluated
       (`RaiseCommands`).
     - **Banner:** "Moved “X” to “F”." — **persistent** this time, shown beside the container message, because the view can no
       longer show the result. It never says the Move failed and never says "Nothing was changed".
     - **`ProjectTrashed`:** after the state and banner are applied, the step calls `ObserveProjectTrashed()` (`:403`) as its **last**
       action, so the Workspace area reconciles the Project by Id as it does today (`WorkspaceAreaViewModel.cs:663`,
       `ReconcileNodeAsync`), which may deactivate this view and show another selection. Nothing in the old callback touches the view
       after that call; if the reconcile has already ended the source visit, the callback writes no banner, selection or data into
       the new visit (any later write is guarded by the R2a visit check, and the area's new view is a different instance).
     - The committed Move stays in the database in every case.
   - In no outcome is "Nothing was changed" used after `Moved`, and the Move is never called again.
   - The slot is released only after this step returns and its outcome has been applied or discarded (§5.4).
4. **Typed refusals** show their text (persistent) and run the existing source reconcile (`ReconcileSourceAsync`, `:725`) where
   Move to… does. If that reconcile fails it is logged and the refusal text **stays** (today's behaviour of `ReconcileSourceCoreAsync`);
   the slot is released after the reconcile has ended, successful or not (§5.4).

### 5.6 Outcomes

Slot (R2a): held from `TryBeginDrop` until the step named in the column has ended and its outcome is applied or discarded.

| Store result | Data | Slot released | List (current visit) | Banner (current visit) |
| --- | --- | --- | --- | --- |
| `Moved`, re-read `Updated` | moved | after the re-read is applied | updated in place from the re-read (row leaves) | "Moved “X” to “F”." — auto-hides after 5 s (P29-Q5) |
| `Moved`, re-read `ReadFailed` (read threw) | moved | after the failure is handled | list and selection kept, except the moved row leaves (selection cleared if it was that row) | "Moved “X” to “F”. The list could not be updated." — persistent; never "Nothing was changed"; no second Move |
| `Moved`, re-read `ContainerUnavailable`: `FolderTrashed`, `ProjectNotFound`, `FolderNotFound`, `WrongProject` | moved | after the container state is applied | cleared, not ready (no drag or write from old rows); the existing container message | "Moved “X” to “F”." — persistent; no failure text; no second Move |
| `Moved`, re-read `ContainerUnavailable`: `ProjectTrashed` | moved | after the state is applied and `ObserveProjectTrashed()` has been called | as above, `WorkspaceService.ProjectInTrash`; the Workspace area reconciles the Project | "Moved “X” to “F”." — persistent, in the source view only; if the reconcile ends the visit, nothing is written into the new one |
| `Moved`, re-read `Superseded` (visit changed during the read) | moved | after the late result or failure is discarded | **not touched** (the new visit's list) | **not touched** |
| `AlreadyThere` | unchanged | after the call | unchanged | unchanged |
| `MovedMeanwhile`, `NotFound`, `ItemTrashed` | unchanged | after the reconcile ends (also when it fails) | source reconciled (unchanged if the reconcile fails) | the existing refusal text — persistent, kept if the reconcile fails |
| `DestinationTrashed`, `DestinationNotFound`, `WrongProject`, `Cycle`, `AncestryUnverified`, `Duplicate`, `ProjectTrashed` | unchanged | after the reconcile ends where Move to… runs one, otherwise after the call | unchanged (reconcile where Move to… does) | the existing refusal text — persistent |
| exception from the store | unchanged (store rolled back) | after the call | unchanged | "Could not move “X”. Nothing was changed." — persistent (store exception only) |
| any result, visit no longer current when the call returns | as the result says | after the call (no list step) | **not touched** | **not touched** |
| drop refused before the call (stale session, invalid target, slot busy) | unchanged | not taken | unchanged | unchanged (Undo kept) |

### 5.7 Out of scope
Copy by drag; drag between projects or onto the tree; multi-select drag; reordering within a container (no manual order, D3);
hover-to-open a folder row during a drag (P29-Q6); drag from the Trash view; any schema, migration, settings key, package or
version change; README beyond the feature's own lines (P29-Q7); Phase 15–23 / D10 / P3 items; release.

### 5.8 Data, Settings and risks
- **Data / Settings:** exactly the writes Move to… makes today, one per accepted drop, with the same expected-container check. No
  settings key.
- **Re-entrancy:** WPF's `DoDragDrop` runs a nested message loop; loads, reconciles and other windows' effects can complete during a
  drag. Mitigation: §5.3 re-validation at drop, data-based targets, synchronous slot.
- **Row recycling** (`VirtualizationMode="Recycling"`, `MainWindow.xaml:1843–1845`): a row container can show another item after a
  scroll. Mitigation: the session holds the `ContentRef`, the target is resolved from the data under the pointer.
- **Gesture conflicts:** double-click opens, single click selects; a drag starts only past the system drag distance.
- **Move to… guard:** the `CanExecute` change could leave the command disabled if `IsWriteBusy` were not cleared on every path;
  covered by the slot-release cases (CD-12–CD-14, CD-16, CD-6b) and the single enclosing `finally` (TG29-C5).
- **Slot held through the list step (R2a):** a slow re-read or reconcile keeps every content write (and **Move to…**) blocked
  longer than the store call alone, including — after a navigation — in the new visit until the old read returns. Mitigation: the
  re-read uses the visit's cancellation token, which the navigation cancels; its result is then discarded (`Superseded`) and the
  slot released in the `finally`. A store that ignores cancellation holds the slot until it returns (CD-6b proves the release, not
  the timing). Accepted in exchange for no second write being possible before the view reflects the first.
- **Container gone after the Move (R2b):** applying the container state in place leaves a visit with no rows but the same
  `_loadVersion`. Risk: a path that still holds an old row writes from it. Mitigation: `IsReady` false blocks every content write
  and drag start; row-bound callbacks find no row (`AcceptingRow`); covered by CD-13b.
- **Old callback after the Project-trashed reconcile (R2b):** `ObserveProjectTrashed()` starts the Workspace reconcile, which may
  deactivate the view while the drop operation is still finishing. Mitigation: the call is the step's last view action; the slot
  release in the `finally` touches only the old instance; the new view is a different instance (CD-13b checks the new selection
  and banner are untouched).
- **Re-read is not a navigation:** reusing `NavigateAsync` would increment `_loadVersion`, clear the list, selection, Undo and
  destination notice, and turn the drop's own visit stale. The in-visit re-read avoids that (TG29-C5).

### 5.9 Regressions to keep
- Move to… (dialog path), Copy / Move to another project, content Trash and Undo, Restore, note editors kept open.
- Phase 25 tree drag and drop and empty-space click; Phase 26 banner rules (Undo / Details never auto-hide); Phase 27 toolbar
  visibility; Phase 28 fixes; the full suites (2,960 / 0 / 6 at `92eee32`).

## 6. Acceptance tests (design level)

### 6.1 View model (gated stores, no sleeps)
- **CD-1** folder row target: dropping a link into a sibling folder calls `MoveLinkAsync(id, expected = source container, target)`
  once; the row leaves; the success text auto-hides (Phase 26 rules); the slot is released.
- **CD-2** breadcrumb target: from a subfolder onto the root crumb → moved to the root.
- **CD-3** invalid targets: the item itself, a link / note row, the current container's crumb → `None`, no store call; a
  descendant folder → `Cycle` refused by the store, text shown, no row change.
- **CD-4** `MovedMeanwhile`: another window moved the item first → refusal text, source reconciled once, nothing written.
- **CD-5** slot busy / Trash open / project trashed at drag start → no session, no store call.
- **CD-6a** (CD-6 of Revision 2, kept) navigation **while the store write is held**: the gate holds the Move; the user navigates
  (another folder; and, as a variant, another Project); release → the database shows the move; the new visit's list, selection
  **and banner** are unchanged; the slot is released.
- **CD-6b** (R2a) navigation **after the Move committed, while the re-read is held**: the Move commits (ungated); the in-visit
  re-read is held by its gate. While held, the user navigates to another folder; the test awaits the new load (`CurrentLoad`) and
  records the new visit's `Items`, `SelectedItem` and banner. The old gate is then released — variant (i) with a listing, variant
  (ii) with an exception. Each variant: the new visit's list, selection and banner equal the recorded values; the database shows the
  item in the destination; the store Move count is exactly 1; the slot is released after the old re-read returned
  (`IsWriteBusy` true before the release, false once the drop operation completes). Gates and awaited tasks only, no `Sleep`.
- **CD-7** `AlreadyThere` → no write, no message change.
- **CD-8** name clash (folder into a folder holding the same name) → `Duplicate`, the existing refusal text.
- **CD-9** navigation **before** the drop, same folder: drag starts in F, the user leaves F and returns to F (new load version), then
  drops on a valid-looking folder row → `None`, 0 Move calls, banner and Undo unchanged.
- **CD-10** navigation before the drop, another Project: the session's `View` is no longer shown → `None`, 0 Move calls, the new
  Project's banner and Undo unchanged.
- **CD-11** slot taken between a valid DragOver and the Drop (another content write starts) → `None`, no store call, banner and
  Undo unchanged.
- **CD-12** gate on the first Move **while the store call is held** (kept for that phase): (a) a second drop while held → `None`,
  store Move count stays 1; (b) `MoveCommand.CanExecute` is false, and a direct `MoveCommand.ExecuteAsync()` opens no dialog and
  writes nothing; (c) after release, once the step that follows has ended (R2a: the ungated re-read for `Moved`, the ungated
  reconcile for `MovedMeanwhile`, nothing for an exception), the slot is free and `MoveCommand` can execute again — in three
  variants of the held call: `Moved`, a typed refusal (`MovedMeanwhile`), an exception. The period after the store call is CD-16.
- **CD-13** (R2a, split in R2b) `Moved`, then the re-read does not produce a listing. Common set-up for every variant: the Move is
  held commit-first by its gate; while held the database already shows the item in the destination; the Move is released and the
  container re-read is held by its gate — **the slot is still busy** — and the database is checked again (item in the destination)
  before the re-read gate is released. Gates and awaited tasks only, no `Sleep`.
  - **CD-13a — read failure after commit** (`ReadFailed`): the re-read gate is released with an exception → the rows other than the
    moved one are still listed and the selection is unchanged (variant: the selection was the moved row → cleared); banner "Moved
    “X” to “F”. The list could not be updated." (never "Nothing was changed"), still shown after the 5 s clock fires (persistent);
    data at the destination; exactly one Move call; the slot is released only after the banner is set (recorded from
    `PropertyChanged`: `IsWriteBusy` still true when the banner changes, false once the drop operation completes); afterwards the
    remaining rows can still be selected and `MoveCommand` can execute.
  - **CD-13b — container unavailable after commit** (`ContainerUnavailable`): the re-read gate is released with a typed result, in
    variants (i) `FolderTrashed`, (ii) `FolderNotFound` (no longer exists; `ProjectNotFound` as a further variant), (iii)
    `ProjectTrashed`. Each: `Items` empty, `SelectedItem` null, `IsReady` false, `ContainerMessage` is the existing text for that
    problem, `_loadVersion` unchanged; banner "Moved “X” to “F”." persistent, no failure or "Nothing was changed" text; an old row
    object can no longer start a drag (the §5.3 drag-start check refuses it, no session) and no write executes from it (`MoveCommand`, `MoveToTrashCommand`,
    `CopyToProjectCommand`, `MoveToProjectCommand` cannot execute; a direct call writes nothing); data at the destination; exactly
    one Move call; the slot is released. Variant (iii) also: the area's `ProjectTrashedObserved` hook fires once, after the state is
    applied, and the Workspace area reconciles the Project (the area test asserts its reconcile ran); if that deactivates the view,
    the newly shown view's selection and banner are unchanged by the old drop operation.
- **CD-14** (synced to R2a) typed refusal, then the reconcile fails: `MovedMeanwhile`, the `contentState` re-read held by its gate —
  **the slot is still busy** while held — then failed → the refusal text stays, the failure is logged without names, the slot is
  released only after the reconcile has ended.
- **CD-15** stale target: a target taken from a previous visit (a row or crumb of the old list) → `None`, no store call.
- **CD-16** (R2a) gate **after commit**: the Move commits (ungated); the in-visit re-read is held by its gate. While held: the
  database shows the item in the destination; `IsWriteBusy` is true; a second drop on a valid target → `None`, no store call;
  `MoveCommand.CanExecute` is false and a direct `MoveCommand.ExecuteAsync()` opens no dialog; the store Move count is still 1; the
  re-read has not incremented `_loadVersion` and has not cleared `Items` or `SelectedItem`. The gate is then released in two
  variants: (i) a listing → list updated in place, success banner (auto-hide); (ii) an exception → persistent "Moved “X” to “F”. The
  list could not be updated.", no "Nothing was changed". Both: Move count 1; `IsWriteBusy` still true when the list / banner change
  is observed (`PropertyChanged`), false only once the drop operation completes; afterwards `MoveCommand` can execute.

### 6.2 Contract (read as data)
- **TG29-C1** `ContentList` and `ContentBreadcrumb` wire the drag / drop handlers; the tree's handlers are unchanged.
- **TG29-C2** no new migration, schema version, settings key or package.
- **TG29-C3** `MoveCommand` is constructed with `HasSelection() && !IsWriteBusy`, and `IsWriteBusy` changes raise its
  `CanExecute`.
- **TG29-C4** the content Drop handler sets `e.Effects` from the synchronous view-model decision; there is no `await` in the handler
  before `e.Effects` is set.
- **TG29-C5** (R2a) the drop's write path and its in-visit re-read contain no `NavigateAsync` call and no `_loadVersion` change;
  the slot release (`EndWrite`) is in one `finally` that encloses the store call, the re-read and the reconcile.

### 6.3 GUI (Windows, test profile, real mouse; fixture through WorkHub's own dialogs)
- **GT29-1** drag a note onto a folder row → moved; the message hides after about 5 s.
- **GT29-2** drag from a subfolder onto the root crumb → moved up.
- **GT29-3** drop onto the item itself / onto a link row → "no drop" cursor, nothing happens.
- **GT29-4** another window moves the item during the drag, then drop → refusal text, list reconciled.
- **GT29-5** a database lock holds the drop's write: a second drag is refused and **Move to…** is disabled in the toolbar, More and
  the right-click menu; after release both work again.
- **GT29-6** during a drag, leave the folder (Up) and come back (open it again), then drop → nothing is moved.

### 6.4 Suites
Full Debug and Release green (one run each at the final SHA, more if a timing case moves); targeted content and drag tests in both
configurations; O2 reported if seen.

### 6.5 What each level proves
| Level | Proves | Does not prove |
| --- | --- | --- |
| View model (CD-1–CD-16, CD-6a/6b, CD-13a/13b) | session and visit rules, slot taking and release (held through the list step), store calls and `expected`, in-visit re-read and late-result discard, read failure vs unavailable container after a committed Move, Project-trashed reconcile, outcome → list / banner, Move to… guard | that WPF delivers the events, cursor and effects as assumed |
| Contract (TG29-C1–C5) | handlers and bindings are wired; no `await` before the effect; command rule; re-read is not a navigation; one enclosing `finally` | runtime event order |
| GUI (GT29-1–6) | real `DoDragDrop`: drag threshold, cursor / effect shown, drop on rows and crumbs, nested-loop re-entrancy, disabled Move to… in toolbar / More / menu | — (must be run on a test profile; reported pending until run) |

## 7. Decisions (approved as recommended)

Decided at the implementation request: **P29-Q1 (a)** D1 content drag and drop within one Project; **Q2 (a)** the verification
backlog stays tracked separately; **Q3 (a)** folder rows + ancestor breadcrumb segments (root included); **Q4 (a)** no confirmation,
no Undo for a drop; **Q5 (a)** only the full success banner auto-hides (Phase 26); **Q6 (a)** no hover-open; **Q7 (a)** README
updated in this phase; **Q8 (a)** Workspace permanent delete stays deferred. The options as they were proposed:

- **P29-Q1 scope:** (a) D1 content drag and drop within one Project (recommended); (b) D2 verification of the Phase 14–23 / D10 /
  P3 acceptance backlog; (c) D1 then D2 in one phase (larger); (d) D3 tree manual ordering.
- **P29-Q2 verification backlog:** (a) keep tracking it separately (recommended for Phase 29); (b) schedule D2 as Phase 30, which
  would also address permanent-delete conditions 1–2.
- **P29-Q3 drop targets:** (a) folder rows + ancestor breadcrumb segments (recommended); (b) folder rows only.
- **P29-Q4 confirmation / Undo:** (a) none, as in Phase 25 (recommended); (b) an Undo in the banner (new behaviour for content moves).
- **P29-Q5 message:** (a) success auto-hides after 5 s, refusals and partial results stay (recommended, Phase 26 rules); (b) all
  persistent.
- **P29-Q6 hover-open:** (a) no hover-to-open of folder rows in Phase 29 (recommended); (b) open a hovered folder row after ~0.8 s as
  in the tree.
- **P29-Q7 README:** (a) update the "Not available yet" line and add a short content drag-and-drop paragraph in the same phase
  (recommended); (b) defer.
- **P29-Q8 Workspace permanent delete:** (a) stays deferred; all four conditions open (recommended).

## 8. Not changed by this proposal

No source, test, schema, settings, package or version change. No build, test run, probe, tag or release.

## 9. Implementation (Phase 29) — verification pending

Implemented from `2aa087b` on `codex/phase-29-roadmap`. No schema, migration, settings key, package or version change.

| Part | Where |
| --- | --- |
| Drag session, re-validation, synchronous slot at Drop, store call, in-visit re-read (`Updated` / `ReadFailed` / `ContainerUnavailable` / `Superseded`), refusal + reconcile, one `finally` | `src/WorkHub.Presentation/ViewModels/ProjectContentViewModel.DragDrop.cs` (`ContentDragSession`, `BeginDrag`, `CanDrop`, `Drop`, `DropCoreAsync`, `RefreshAfterDropAsync`) |
| Move to… guard (`HasSelection() && !IsWriteBusy`, re-raised with the slot; checks at entry and after the target read); shared container message (`ContainerProblemText`) | `ProjectContentViewModel.cs` |
| Wiring: `ContentList` (drag start past the system distance, DragEnter/DragOver/Drop) and `ContentBreadcrumb` (DragEnter/DragOver/Drop); the target is the row or crumb data under the pointer | `MainWindow.xaml`, `MainWindow.xaml.cs` (`Content_DragOver`, `Content_Drop`) |
| README: Project content "Drag and drop (Phase 29)" paragraph; "Not available yet" line | `README.md` |
| Tests written, **not run**: CD-1–CD-16 incl. CD-5a/b/c, CD-6a (folder and Project variants), CD-6b, CD-12 (+ CD-12d), CD-13a, CD-13b (`FolderTrashed`, `FolderNotFound`, `ProjectNotFound`, **`WrongProject`** as its own (ii) variant, `ProjectTrashed`, plus the Workspace-area reconcile case); TG29-C1–C5 | `tests/WorkHub.Tests/ViewModels/ProjectContentDragDropTests.cs`, `tests/WorkHub.Tests/Architecture/Phase29ContractTests.cs`; gated store gains `HoldCommitted`, `ScriptNextList`, `ScriptNextMove`, move / reconcile counters and the "moveTargets" key (`TestSupport/GatedProjectContentStore.cs`) |

**Differences from the text above (for review):**
1. **CD-7** scripts the store's `AlreadyThere`: a drop cannot target the item's own container (the view refuses it, and the store
   reports `MovedMeanwhile` before `AlreadyThere`), so the outcome is not reachable through the view.
2. **`MovedMeanwhile` banner** for a drop is "This item was moved meanwhile. Nothing was moved." — the store's text ends with the
   Move dialog's "close this window to see where it is now", which has no window here. Every other refusal shows the store's text.
3. **`ContainerUnavailable`** also cancels running link checks (`CancelChecks`) before clearing the rows, in addition to
   `AcceptingRow` finding no row.
4. **`Updated`** updates the rows in place only; the breadcrumb and the Trash count are not re-applied from the re-read (neither
   changes by a move within the current Project's listing).
5. **CD-12d** (added): a drop that takes the slot while Move to… reads its targets → Move to… opens no dialog.
6. **TG29-C2**'s "no settings key" is checked as "the drag-and-drop code reads no setting"; no settings file changed.

**Pending (not run in this turn):** CD / TG29 cases in Debug and Release; targeted content and drag tests; the full suites (Phase 28
baseline: 2,960 / 0 / 6 at `92eee32`); GUI GT29-1–6 on a Windows test profile with a real mouse. Phase 28 evidence stays as recorded by
SHA in §0; **O2**'s cause is still unknown; Phase 14–23, D10 and P3 stay tracked separately; Workspace permanent delete stays deferred.
