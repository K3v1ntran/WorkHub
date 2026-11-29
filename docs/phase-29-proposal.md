# WorkHub Phase 29 proposal: roadmap status after Phase 28, and a scope for Phase 29

Status: **proposal, Revision 1 — awaiting review.** Nothing is implemented. Every decision in §7 (P29-Q1…) is open.
Baseline: `main` = `adaf13301217d5a18a33e2a058cfa2f2491e327e` (Phase 28 merged by fast-forward). Branch: `codex/phase-29-roadmap`.
Use the tracked .NET 10 solution; real profiles stay out of scope; no release.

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

### 2.2 Code present, verification still pending (tracked separately; not re-opened here)

The Phase 28 full suites (§0) now run every automated test of these phases green on this machine, at later sources. Their own
acceptance records stay open, mainly for GUI cases never run while Smart App Control blocked the test assembly:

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
| **Drag and drop of a project's content** (folders, links, notes) | Only `RootDropStrip` and the tree set `AllowDrop` (`MainWindow.xaml:1087`, `:1102`); `ContentList` (`:1843`) has no drag or drop handler. Content moves go through **Move to…** (`ProjectContentViewModel.MoveAsync`, `:774`, which opens `ProjectContentMoveViewModel`) |
| Manual ordering of the tree | `WorkspaceNodes.SortOrder` exists since V003 but is unused; order by `WorkspaceNodeOrder` (`WorkspaceRules.cs:182`) |
| Manual ordering of Favorites | no Favorites-only order value (`SqliteOwnerStore.cs:131`) |
| Tags on folders or content | `ProjectTags` references Projects only (V010) |
| Rich text notes | plain text (`ProjectNoteModels.cs:113`) |
| Workspace permanent delete | rule `README.md:187`; delete guards in V007 / V009 / V010 (§4) |
| Password Manager | `WorkHubPaths.VaultFile` never created (`WorkHubPaths.cs:72–76`) |

## 3. Candidates for Phase 29

| # | Candidate | User value | Data risk | Size | Testability |
| --- | --- | --- | --- | --- | --- |
| **D1** | **Content drag and drop within one Project** (move only) | medium–high (the last missing piece of the Phase 25 interaction set; README `:425`) | low–medium: the same store writes as Move to… (`MoveFolderAsync` / `MoveLinkAsync` / `MoveNoteAsync`, `ProjectContentService.cs:121`, `:125`, `:202`) with their existing refusals (`ContentMoveOutcome`: `MovedMeanwhile`, `Cycle`, `DestinationTrashed`, `WrongProject`, …) | medium: view model + view wiring; no store or schema change | high: view-model tests with the existing gated stores; XAML contracts; GUI with real mouse as in Phase 25 |
| D2 | Verification of the pending GUI acceptance of Phases 14–23, D10, P3 | indirect but broad (release readiness; closes the oldest open records; meets part of the permanent-delete conditions) | none (test profiles) | large (many GUI cases, several kits) | high, but GUI-heavy and long |
| D3 | Manual ordering of the tree (C5a) | low–medium | low–medium (writes the existing `SortOrder`) | medium–large: every listing using `WorkspaceNodeOrder` must choose | medium |
| D4 | Tags on folders / content (C6) | medium | medium: schema v11, search, Copy/Move | large | medium |
| D5 | Workspace permanent delete (C4) | medium | **high, irreversible** | large (v11 to lift the guards) | **blocked** (§4) |
| D6 | Rich text (C7), Password Manager (C8), Favorites ordering (C5b) | varies | medium–high | large | low–medium |

## 4. Workspace permanent delete: the four recorded conditions, re-checked

| # | Condition (Phase 28 Revision 2 §4.1) | Evidence now | Status |
| --- | --- | --- | --- |
| 1 | Phase 14 verified (PreDelete targeted tests, full Release, full Debug, GUI a–f) | Automated part: full Debug and Release green at `2fdb071` and `92eee32` (they include the Phase 14 tests), on later sources. GUI a–f not run; no Phase 14 verification record on its own source | **Open** (automated part has evidence) |
| 2 | Phase 15 verified (full Release, GUI G1–G7; S10, 32 MiB) | Full suites green as above; GUI G1–G7, S10 and the 32 MiB measurement not run | **Open** |
| 3 | Reviewed design note + probe plan for the delete guards on `winsqlite3` and the SQLite of Microsoft.Data.Sqlite | Not written | **Open** |
| 4 | PreDelete retention and v11 numbering decided | PreDelete copies never removed automatically (`README.md:566`); v9 / v10 still in no published release (tags `v1.0.0`, `v1.1.0`, `v1.2.0-rc.1`) | **Open** |

Supplementary evidence (table list, dependent rows, nested states, Restore drill from PreDelete) is also still missing.
**Recommendation: not Phase 29.** D2 would move conditions 1 and 2 forward if chosen (P29-Q2).

## 5. Proposed scope: Phase 29 = D1, content drag and drop within one Project

### 5.1 Why
- It completes the README's remaining interaction gap with no schema, migration, settings key or package, reusing reviewed store
  writes and their refusals.
- It follows a proven pattern (Phase 25: session ids, hit-test helpers, result banner, no confirmation, no Undo; Phase 26 banner
  kinds), so behaviour stays consistent between the tree and the content list.
- D2 is the strongest alternative (P29-Q1/Q2); D3–D6 are larger or blocked.

### 5.2 User flow
1. In a project's content list, the user drags a folder, link or note row.
2. **Drop targets** (proposed, P29-Q3):
   - a **folder row** of the same list → move the item into that folder;
   - a **breadcrumb segment** of an ancestor (the project root or a parent folder) → move it up there.
   Not targets: the dragged row itself, a link or note row, a row of another list, the tree, another project.
3. On drop the move is written at once (no dialog, no confirmation, no Undo — P29-Q4), with the container the row was listed in
   as the expected source (the same contract as Move to…).
4. **Moved** → the row leaves the list; a short success message ("Moved “X” to “F”.") that hides after 5 s (Phase 26
   `BannerKind.AutoDismiss`, P29-Q5). **AlreadyThere** → nothing changes. **Refusals** (`MovedMeanwhile`, `Cycle`, `NotFound`,
   `ItemTrashed`, `DestinationTrashed`, `DestinationNotFound`, `WrongProject`, `AncestryUnverified`, `Duplicate` (a folder name clash), `ProjectTrashed`) → the existing Move to…
   texts, persistent, and the existing reconcile of the source (`ReconcileSourceAsync`) where Move to… does it.
5. No drag starts while the content write slot is busy (`IsWriteBusy`), while the project's Trash is open, or for a project in the
   Workspace Trash (read-only). An archived project's content stays writable (Phase 12 / D11), so drag works there.
6. Keyboard users keep **Move to…** (no keyboard drag).

### 5.3 Out of scope
Copy by drag; drag between projects or onto the tree; multi-select drag; reordering within a container (no manual order, D3);
hover-to-open a folder row during a drag (P29-Q6); drag from the Trash view; any schema, migration, settings key, package or
version change; README beyond one line for this feature (P29-Q7); Phase 15–23 / D10 / P3 items; release.

### 5.4 Data and Settings impact
None new: exactly the writes Move to… makes today, one per drop, with the same expected-container check. No settings key.

### 5.5 Regressions to keep
- Move to… (dialog path), Copy / Move to another project, content Trash and Undo, Restore, note editors kept open.
- Phase 25 tree drag and drop and empty-space click; Phase 26 banner rules (Undo / Details never auto-hide); Phase 27 toolbar
  visibility; Phase 28 fixes; the full suites (2,960 / 0 / 6 at `92eee32`).

## 6. Acceptance tests (design level)

### 6.1 View model (gated stores, no sleeps)
- **CD-1** folder row target: dropping a link into a sibling folder calls `MoveLinkAsync(id, expected = current folder, target)`
  once; the row leaves; success text auto-hides (Phase 26 rules).
- **CD-2** breadcrumb target: dropping from a subfolder onto the root crumb moves to the root.
- **CD-3** invalid targets: the item itself, a link / note row, a descendant folder (`Cycle` refused by the store, text shown, no
  row change) — no store call for the first two.
- **CD-4** `MovedMeanwhile`: another window moved the item first → refusal text, source reconciled once, nothing written.
- **CD-5** slot busy / Trash open / project trashed → no drag session and no store call.
- **CD-6** a result arriving after navigation (load version changed) is not applied to the new view; the database change stands.
- **CD-7** `AlreadyThere` → no write, no message change.
- **CD-8** name clash (folder into a folder holding the same name) → `Duplicate`, the existing refusal text.

### 6.2 Contract
- **TG29-C1** `ContentList` and `ContentBreadcrumb` wire the drag / drop handlers; the tree's handlers are unchanged.
- **TG29-C2** no new migration, schema version, settings key or package.

### 6.3 GUI (Windows, test profile, real mouse; fixture through WorkHub's own dialogs)
- **GT29-1** drag a note onto a folder row → moved; message hides after ~5 s.
- **GT29-2** drag from a subfolder onto the root crumb → moved up.
- **GT29-3** drop onto the item itself / onto a link row → nothing happens.
- **GT29-4** another window moves the item while the drag is in progress, then drop → refusal text, list reconciled.

### 6.4 Suites
Full Debug and Release green (one run each at the final SHA, more if a timing case moves); targeted content and drag tests in both
configurations; O2 reported if seen.

## 7. Open decisions (all pending review)

- **P29-Q1 scope:** (a) D1 content drag and drop within one Project (recommended); (b) D2 verification of the Phase 14–23 / D10 /
  P3 GUI backlog; (c) D1 then D2 in one phase (larger); (d) D3 tree manual ordering.
- **P29-Q2 verification backlog:** (a) keep tracking it separately (recommended for Phase 29); (b) schedule D2 as Phase 30, which
  would also address permanent-delete conditions 1–2.
- **P29-Q3 drop targets:** (a) folder rows + ancestor breadcrumb segments (recommended); (b) folder rows only.
- **P29-Q4 confirmation / Undo:** (a) none, as in Phase 25 (recommended); (b) an Undo in the banner (new behaviour for content moves).
- **P29-Q5 message:** (a) success auto-hides after 5 s, refusals stay (recommended, Phase 26 rules); (b) all persistent.
- **P29-Q6 hover-open:** (a) no hover-to-open of folder rows in Phase 29 (recommended); (b) open a hovered folder row after ~0.8 s as
  in the tree.
- **P29-Q7 README:** (a) update the "Not available yet" line and add a short content drag-and-drop paragraph in the same phase
  (recommended); (b) defer.
- **P29-Q8 Workspace permanent delete:** (a) stays deferred; all four conditions open (recommended).

## 8. Not changed by this proposal

No source, test, schema, settings, package or version change. No build, test run, probe, tag or release.
