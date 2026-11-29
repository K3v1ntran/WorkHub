# WorkHub Phase 29 proposal: roadmap status after Phase 28, and a scope for Phase 29

Status: **proposal, Revision 2 — awaiting review.** Nothing is implemented. Every decision in §7 (P29-Q1…Q8) is open.
Baseline: `main` = `adaf13301217d5a18a33e2a058cfa2f2491e327e` (Phase 28 merged by fast-forward). Branch: `codex/phase-29-roadmap`
(Revision 1 = `8b9b57f`). Use the tracked .NET 10 solution; real profiles stay out of scope; no release.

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
5. While a drop's write runs, the content write slot is held: a second drop is refused and **Move to…**, Move to Trash, Undo, Copy
   and Move to another project are disabled, as for every content write today.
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
- **Slot release.** In a `finally` right after the store call returns or throws — before the list update (§5.5) — in every case:
  `Moved`, `AlreadyThere`, a typed refusal, an exception.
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
3. **List update step** (only for `Moved` and a current visit): the row leaves the list and the current container is re-read once
   (the same pattern as the Phase 25 tree drop). If that update throws, the move is kept and the banner says so:
   "Moved “X” to “F”. The list could not be updated." — a partial result, **persistent** under the Phase 26 rules (never auto-hidden).
4. **Typed refusals** show their text (persistent) and run the existing source reconcile (`ReconcileSourceAsync`, `:725`) where
   Move to… does. If that reconcile fails it is logged and the refusal text **stays** (today's behaviour of `ReconcileSourceCoreAsync`).

### 5.6 Outcomes

| Store result | Data | Slot | List (current visit) | Banner (current visit) |
| --- | --- | --- | --- | --- |
| `Moved` | moved | released after the call | row leaves; container re-read | "Moved “X” to “F”." — auto-hides after 5 s (P29-Q5) |
| `Moved`, list update fails | moved | released | as far as it got | "Moved “X” to “F”. The list could not be updated." — persistent |
| `AlreadyThere` | unchanged | released | unchanged | unchanged |
| `MovedMeanwhile`, `NotFound`, `ItemTrashed` | unchanged | released | source reconciled | the existing refusal text — persistent |
| `DestinationTrashed`, `DestinationNotFound`, `WrongProject`, `Cycle`, `AncestryUnverified`, `Duplicate`, `ProjectTrashed` | unchanged | released | unchanged (reconcile where Move to… does) | the existing refusal text — persistent |
| exception | unchanged (store rolled back) | released | unchanged | "Could not move “X”. Nothing was changed." — persistent |
| any result, visit no longer current | as the result says | released | **not touched** | **not touched** |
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
  covered by the slot-release cases (CD-12).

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
- **CD-6** (extended) navigation **after** the write started: the gate holds the Move; the user navigates (another folder; and, as a
  variant, another Project); release → the database shows the move; the new visit's list, selection **and banner** are unchanged;
  the slot is released.
- **CD-7** `AlreadyThere` → no write, no message change.
- **CD-8** name clash (folder into a folder holding the same name) → `Duplicate`, the existing refusal text.
- **CD-9** navigation **before** the drop, same folder: drag starts in F, the user leaves F and returns to F (new load version), then
  drops on a valid-looking folder row → `None`, 0 Move calls, banner and Undo unchanged.
- **CD-10** navigation before the drop, another Project: the session's `View` is no longer shown → `None`, 0 Move calls, the new
  Project's banner and Undo unchanged.
- **CD-11** slot taken between a valid DragOver and the Drop (another content write starts) → `None`, no store call, banner and
  Undo unchanged.
- **CD-12** gate on the first Move: (a) a second drop while held → `None`, store Move count stays 1; (b) `MoveCommand.CanExecute`
  is false, and a direct `MoveCommand.ExecuteAsync()` opens no dialog and writes nothing; (c) after release the slot is free and
  `MoveCommand` can execute again — in three variants of the held call: `Moved`, a typed refusal (`MovedMeanwhile`), an exception.
- **CD-13** `Moved`, then the list update fails: the Move is held commit-first by the gate; while held the database already shows
  the item in the destination; the container re-read is then failed by its gate → data kept at the destination, exactly one Move
  call, slot released, banner "Moved “X” to “F”. The list could not be updated.", which is still shown after the 5 s clock fires
  (persistent).
- **CD-14** typed refusal, then the reconcile fails: `MovedMeanwhile`, the `contentState` re-read failed by its gate → the refusal
  text stays, the failure is logged without names, slot released.
- **CD-15** stale target: a target taken from a previous visit (a row or crumb of the old list) → `None`, no store call.

### 6.2 Contract (read as data)
- **TG29-C1** `ContentList` and `ContentBreadcrumb` wire the drag / drop handlers; the tree's handlers are unchanged.
- **TG29-C2** no new migration, schema version, settings key or package.
- **TG29-C3** `MoveCommand` is constructed with `HasSelection() && !IsWriteBusy`, and `IsWriteBusy` changes raise its
  `CanExecute`.
- **TG29-C4** the content Drop handler sets `e.Effects` from the synchronous view-model decision; there is no `await` in the handler
  before `e.Effects` is set.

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
| View model (CD-1–CD-15) | session and visit rules, slot taking and release, store calls and `expected`, outcome → list / banner, Move to… guard | that WPF delivers the events, cursor and effects as assumed |
| Contract (TG29-C1–C4) | handlers and bindings are wired; no `await` before the effect; command rule | runtime event order |
| GUI (GT29-1–6) | real `DoDragDrop`: drag threshold, cursor / effect shown, drop on rows and crumbs, nested-loop re-entrancy, disabled Move to… in toolbar / More / menu | — (must be run on a test profile; reported pending until run) |

## 7. Open decisions (all pending review)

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
