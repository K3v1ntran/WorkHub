# WorkHub Phase 27 proposal: show or hide each Workspace toolbar button

Status: **Revision 2 approved; P27-Q1–Q10 decided (§7); implemented on this branch — every verification is pending (§9).**
Baseline: `main` = `fc925ae` (Phase 26 merged by fast-forward); Revision 1 = `5fcf521`; Revision 2 = `ac160d6`.
Branch: `codex/phase-27-toolbar-button-visibility`.
Use the tracked .NET 10 solution; real profiles stay out of scope; no release.

### Revision 1 → Revision 2

| # | Review point | Revision 2 change |
| --- | --- | --- |
| 1 | TB-S5 expected A's snapshot to show B's change after **B's** save | TB-S5 now checks three states separately: the file has both keys; `B.Current` has both (B gets the merged snapshot its save wrote); `A.Current` still has only A's own save and does **not** know `checkAll` — only after A re-reads the settings or completes another save does A's snapshot hold both. §3.5 states the same rule. Only pairs changed against the dialog's opened values are sent (unchanged). |
| 2 | Phase 13A regression plan and the More matrix | New §6.6 lists the `Phase13AUiContractTests` assertions (at `5fcf521`) that change with Q4(a) — the exact `TreeMoreButton` / `TreeToolbar` Visibility bindings and the `ContentMoreButton` / `ContentToolbar` conditions — and the ones that must stay, including the old "whole toolbar off → More with every action" regression. New §3.4.1 matrix (switch on / some hidden / all hidden / switch off) for **both** toolbars; TB-V3 and TG27-C5 rewritten against it; the content toolbar's project-Trash rule kept. Q4 and Q5 stay open. |
| 3 | Separator expectation | §3.4 rule 2: the content toolbar skips empty groups and shows **exactly one separator between each pair of consecutive visible groups**, never at the start or end. TB-V4 and GT27-4: Check group fully hidden with Item and Trash visible → exactly one separator between Item and Trash; only one group left → no separator. The tree toolbar keeps its current design (no separators). |

Also synchronized: §3.5, §4 risks, §6.3–§6.5. §0 (Phase 26 evidence) is unchanged.

## 0. Baseline and acceptance status carried over

Phase 26 source milestone closed at `fc925ae167c429276391feff98b954699049eb92` (fast-forward of
`codex/phase-26-notification-auto-dismiss` onto `0f42125`; commits `91d8380`, `ed6cb2c`, `0b70485`, `7691a3c`, `acd48b0`, `fc925ae`).

| Evidence | SHA | Result |
| --- | --- | --- |
| Phase 26 target group + Phase 25 contracts (`BannerAutoDismissTests`, `ContentBannerAutoDismissTests`, `Phase26ContractTests`, `Phase25ContractTests`) | `acd48b0` | 44/44 passed in Debug and in Release |
| Full suite, Debug and Release | `acd48b0` | each 2,825 passed / 23 failed / 6 skipped. All 23 failures, B16 included, were confirmed on the baseline `9ddbafc`. **The full suite still fails.** O2 did not occur in the Phase 26 runs; its cause (Phase 25 Release run) is still unknown. |
| GUI GT26-1–6, GT26-8, GT26-9, GT26-11, GT26-12, GT26-10 (Repository part), GT26-6b (focus set via UIA) | `acd48b0` (Release) | PASS |
| GUI GT26-7, GT26-6b with the real Tab key, GT26-10 (Owner part) | `fc925ae` (Release) | PASS. GT26-7 counts only the valid run: WorkHub kept the foreground, the script did not change focus, the banner was still shown on returning to Workspace and was recorded hidden at **+5.00 s** after the return. GT26-7 had failed at `acd48b0` (focus landed on Dismiss). |

- The `fc925ae` Release build was built and used for the three GUI cases above (`WorkHub.exe` SHA-256 `5FAAEA90…4275`,
  `WorkHub.dll` `F07CFF52…85BF`). **No automated suite was re-run on `fc925ae`** (that commit changes view code-behind only).
- Evidence (local Windows, test profile `C:\WorkHubTest11\roots\p26-gui-acd48b0`): `C:\WorkHubTest11\evidence\p26-verify-acd48b0\`
  and `C:\WorkHubTest11\evidence\p26-verify-fc925ae\` (GT26-7 rerun: `REPORT-GT26-7-rerun.md`). Only summaries are copied here.
- Phase 15–23, D10 (the Settings toolbar fix) and P3 remain tracked separately; nothing is closed by the Phase 26 merge. (To avoid
  confusion with that D10, the Phase 27 decisions in §7 are named **P27-Q1…**.)

## 1. The request and the earlier questions

**R4 (Phase 25 §1):** let the user show or hide **each button** of the left and right Workspace toolbars.
Phase 25 §5 left two questions for this phase:

- **D10** which toolbars: "left" = the tree toolbar, "right" = the content toolbar; the selection strip too? → P27-Q1.
- **D11** keys `ui.workspace.treeButtons.<id>` / `contentButtons.<id>`, missing = shown so old files keep today's layout; the
  existing `show*Toolbar` switches stay and win when off; saves through `SettingsEdit` with per-key members so Repository and other
  windows' changes are kept → §3, P27-Q6, P27-Q7.

## 2. What the code does today (at `fc925ae`)

### 2.1 Settings model and save path

- `WorkspaceUiSettings` has three whole-toolbar switches, `ShowTreeToolbar` / `ShowSelectionToolbar` / `ShowContentToolbar`,
  missing = shown (`src/WorkHub.Core/Settings/AppSettings.cs:236–254`), JSON `ui.workspace.showTreeToolbar` etc. (camelCase,
  case-insensitive; `JsonSettingsStore.cs:23–32`). `AppSettings.Clone` copies them (`AppSettings.cs:73–78`).
- Settings → Workspace has one checkbox per toolbar plus "Save notes automatically" (`src/WorkHub.App/Views/SettingsWindow.xaml:229–252`).
  The page text promises that a hidden toolbar's actions stay in More (⋯), the right-click menus and the keys.
- Each toolbar's right-click menu shows/hides only that toolbar: `WorkspacePreferencesViewModel` (`SetToolbarAsync` →
  `SettingsService.SaveWorkspaceToolbarAsync`, `SettingsService.cs:131–132`). The visible state is always the **saved** value; a failed
  save is reported in the Workspace banner and changes nothing.
- One save = one `SettingsEdit` (`src/WorkHub.Core/Settings/ISettingsStore.cs`): `Repository`, `Toolbars` (`WorkspaceToolbarChanges`,
  a null member is not written), `Ui` (window placement), `NotesAutoSave`, `AllowReplacingUnreadableFile`.
- `JsonSettingsStore.UpdateCore` (`JsonSettingsStore.cs:137–228`): takes the cross-process lock, **re-reads the file as it is now**,
  writes only the named members (`showTreeToolbar` etc. at `:161–170`; `ui.notes.autosave` at `:184–188`; Repository by deep merge
  that keeps unknown members, `:159–160`, `MergeInto :322–331`), keeps a newer `settingsVersion`, deserializes the merged document
  as the saved snapshot, and replaces the file atomically. An unreadable file is replaced only by the explicit dialog save (a copy is
  kept); quick saves return `FileUnreadable` and write nothing.
- The dialog (`SettingsViewModel`) remembers the values it opened with and sends only what the user changed: `ChangedToolbars`
  (`SettingsViewModel.cs:190–195`), `ChangedNotesAutoSave` (`:212`). Without a Repository edit it saves through
  `SaveUiPreferencesAsync` (no Repository sent, `:334–343`); with one, `SaveRepositoryAsync` validates first and writes Repository,
  toolbars and autosave in one commit.

### 2.2 The two toolbars (and the strip)

**Left = tree toolbar** (`MainWindow.xaml:865–917`, `WrapPanel x:Name="TreeToolbar"`). Every button is always present; commands
disable themselves when they do not apply. Today they have no separators. Proposed groups (for §4.3):

| Id | Button (automation name) | Group / context | Other access today |
| --- | --- | --- | --- |
| `newFolder` | New Folder ("Folder") | Create — always | tree right-click / More (⋯) menu |
| `newProject` | New Project ("Project") | Create — always | menu |
| `rename` | Rename | Edit — Folder or Project selected | menu, **F2** |
| `moveTo` | Move to | Edit — Folder or Project selected | menu, drag and drop (Phase 25) |
| `archiveProject` | Archive project | Project lifecycle — Project selected | menu (no key, A13) |
| `trashProject` | Move project to Trash | Project lifecycle — Project selected | menu, **Del** |
| `archiveFolder` | Archive folder | Folder lifecycle — Folder selected | menu |
| `trashFolder` | Move folder to Trash | Folder lifecycle — non-empty Folder selected | menu, **Del** |
| `removeFolder` | Remove empty folder | Folder lifecycle — empty Folder selected | menu, **Del** |

Every tree command is in `WorkspaceSelectionMenu` (`MainWindow.xaml:80–101`), which is the tree's right-click menu (also on empty
space), the strip's More (⋯) and the tree More (⋯) shown when the tree toolbar is hidden (`:967–973`).

**Right = content toolbar** (`MainWindow.xaml:1559–1624`, `WrapPanel x:Name="ContentToolbar"`, beside the breadcrumb; hidden while the
project Trash is open). Separators already split it into four groups:

| Id | Button (automation name) | Group / context | Other access today |
| --- | --- | --- | --- |
| `up` | Up one level | Navigate/create — inside a content folder | **Backspace**, breadcrumb; content More only (**not** in the list menu) |
| `newFolder` | New content folder | Navigate/create | list menu, content More |
| `newLink` | New link | Navigate/create | list menu, content More |
| `newNote` | New note | Navigate/create | list menu, content More |
| `open` | Open | Item — an item selected | list menu, **Enter**, double-click |
| `edit` | Edit content item | Item | list menu, **F2** |
| `move` | Move content item | Item | list menu |
| `copyToProject` | Copy to another project | Item | list menu |
| `moveToProject` | Move to another project | Item | list menu |
| `moveToTrash` | Move to Trash | Item | list menu, **Del** |
| `check` | Check link | Check — a link selected | list menu |
| `checkAll` | Check all links | Check | list menu |
| `stopChecking` | Stop checking | Check — while checking | list menu |
| `openTrash` | Open Trash ("Trash (n)") | Trash | content More only (**not** in the list menu) |

(Phase 25 §1 listed 13 content buttons; the Trash button was missing from that list.) The content More (⋯) (`:1626–1668`) appears only
when the whole content toolbar is hidden and holds every content action plus "Show content toolbar". Content keys are in
`ContentList_PreviewKeyDown` (`MainWindow.xaml.cs:615–625`).

**Selection strip** (`MainWindow.xaml:1407–1487`): Project actions Edit Project, Move project, Archive project (details), Move project to
Trash (details); Folder actions Rename folder, Move folder, Archive folder (details), Move folder to Trash (details), Remove folder.
Below 480 px two Project buttons already fold away (`NarrowerThanFullToolbar`). Info and More (⋯) always stay. In scope only if P27-Q1(b).

### 2.3 Existing regressions for the Settings toolbar

- `tests/WorkHub.Tests/Settings/WorkspaceToolbarPreferencesTests.cs` — missing = shown; old `showSelectionToolbar=false`; one toolbar
  saved alone keeps unknown workspace members; never overwrites another instance's toolbar; dialog saves only changed toggles; all
  hidden restored from Settings; quick save refuses an unreadable file.
- `tests/WorkHub.Tests/Settings/SettingsDialogUiSaveTests.cs` — toolbar-only save keeps a newer Repository; two toolbars write exactly two
  keys; toolbar + autosave in one commit; one toolbar keeps the others and autosave saved meanwhile; Repository edit valid / invalid;
  edit-then-restore is not an edit; no change sends nothing; explicit save replaces an unreadable file with a copy; Cancel; failed save.
- `tests/WorkHub.Tests/Settings/SettingsSaveCoordinationTests.cs` — unknown members kept; stale `Current` keeps the other process's
  change; overlapping saves serialized; unchanged toggle never overwrites; lock timeout; write failure; unreadable / wrong types.
- `tests/WorkHub.Tests/ViewModels/WorkspaceInfoAndToolbarTests.cs` — default shown; hidden toolbar keeps every command usable; each menu
  command changes only its toolbar; all hidden restorable; preference loaded after start-up applied.
- `tests/WorkHub.Tests/Architecture/Phase13AUiContractTests.cs` — three toolbars follow only their preference; hidden tree/content
  toolbar leaves a compact More with every action; contextual show/hide; one checkbox per toolbar; icon-only controls named.
- Also touching `ui.workspace`: `NotesAutoSaveSettingsTests`, `WindowStateSaverTests`, `WindowStateSettingsTests`.

All of these must keep passing (P27-Q7(a)). The Settings, dialog and view-model regressions stay unchanged; the Phase 13A
structural contracts that pin today's exact More / toolbar bindings are updated as listed in §6.6, keeping their intent. §6 lists the
new cases.

## 3. Proposed design

### 3.1 Settings keys

```json
"ui": { "workspace": {
  "showTreeToolbar": true, "showSelectionToolbar": true, "showContentToolbar": true,
  "treeButtons":    { "archiveFolder": false },
  "contentButtons": { "checkAll": false, "stopChecking": false }
} }
```

- `ui.workspace.treeButtons.<id>` and `ui.workspace.contentButtons.<id>`, ids from §2.2 (camelCase, read case-insensitively).
  **Missing object or missing id = shown.** A new profile writes neither object (P27-Q9(a): every button shown, today's layout).
- Model: `WorkspaceUiSettings.TreeButtons` / `ContentButtons`, each a case-insensitive `Dictionary<string, bool>`; `Normalize` turns a
  null into an empty one; `Clone` copies both. `IsButtonShown(side, id)` = `!dict.TryGetValue(id, out var v) || v`.
- **Ids unknown to this build are kept** in the file and in the dictionary (a newer build's button) and are ignored on screen.
- No `settingsVersion` bump and no migration: the change is additive with "missing = shown" defaults (P27-Q6).
- Wrong value types (for example `"treeButtons": 5` or `"rename": "no"`) follow today's rule: the file counts as unreadable
  (`WrongTypes_CountAsUnreadable_ForBothSaveKinds`), P27-Q10(a).

### 3.2 Relation to the whole-toolbar switches (old profiles)

- The three `show*Toolbar` switches keep their meaning and their keys. **A toolbar is shown only when its switch is on; a button is
  shown only when its toolbar is shown and its own key is not false** (Phase 25 D11: the switch wins when off).
- A profile that saved `showTreeToolbar=false` (or the content one) opens exactly as before: toolbar hidden, compact More shown.
  The per-button keys are not created for it. Turning the toolbar back on shows every button (none is hidden yet).
- Hiding buttons never writes a `show*Toolbar` key, and switching a toolbar off never rewrites per-button keys, so both choices
  survive each other: switching the toolbar on again restores the same partial set.
- Older builds (Phase 13A or later) ignore the new keys when loading (all buttons shown) and keep them when they save, because their
  `Update` merge writes only the members it names. Nothing in this phase changes the full-file `Save(AppSettings)` contract.

### 3.3 Settings UI (Settings → Workspace)

Proposal (P27-Q2(a)): keep the page and the existing checkboxes; under each of "Show the tree toolbar" and "Show the content toolbar"
add an indented, collapsible "Buttons" list with one checkbox per button, in toolbar order and grouped as in §2.2, with the same icon
and the automation name "Show <button> on the tree toolbar" / "… on the content toolbar".

- **Groups and icons (review fix after `180dfcd`):** each list shows the §2.2 groups as headings — tree: Create, Edit, Project
  lifecycle, Folder lifecycle; content: Navigate and create, Item, Check, Trash — with the buttons in toolbar order under them. Each
  checkbox shows the toolbar button's own icon (the catalogue's `Icon` key, the same `Img.*` resource the toolbar uses; none for the
  text-only buttons Copy to another project, Move to another project and Open Trash) before its label.
- While the toolbar checkbox is off, its button checkboxes stay visible but disabled, keeping their values (§3.2).
- Each list has **"Show all buttons"**: it ticks every button of that toolbar in the draft (saved with Save, like every page).
- The page text changes to: "Each toolbar, and each button on it, is shown or hidden on its own. Hidden buttons stay in More (⋯), the
  right-click menus and the keys." Nothing is saved until Save; Cancel discards; Save follows §3.5.
- The selection toolbar keeps its single checkbox (unless P27-Q1(b)).

### 3.4 Behaviour on screen

1. **Hiding one button** collapses it (`Visibility=Collapsed`, no gap). The command itself is untouched: menus, More, keys, drag and
   drop and CanExecute behave as today. Accessible names of the remaining buttons do not change.
2. **Separators (content toolbar; proposed design):** the four groups of §2.2 (Navigate/create, Item, Check, Trash) are laid out in
   order, **skipping every group that has no visible button**; **exactly one separator** is drawn between each pair of consecutive
   visible groups, and **none at the start or end** of the toolbar. With only one visible group there is no separator. Example: Check
   fully hidden, Item and Trash visible → Item | Trash with exactly one separator between them. The separator's visibility is derived
   from the groups (for example one computed flag per gap in the view model), not from fixed positions. The **tree toolbar keeps its
   current design**: no separators.
3. **More (⋯) while buttons are hidden** — P27-Q4(a): the compact More of that toolbar is visible as soon as **one** of its buttons is
   hidden, with the full action menu of that toolbar (tree: `WorkspaceSelectionMenu`; content: the existing content More menu).
   **Placement (review fix after `180dfcd`):** the content More stays where it is today (after the content toolbar in the header row).
   The **tree** has two places and **exactly one is active**: with some (not all) tree buttons hidden, More stands **at the end of the
   tree toolbar**, after the remaining buttons (`TreeToolbarMoreButton`), and the More beside search is hidden; with the toolbar
   collapsed (switch off or every button hidden), only the More **beside search** (`TreeMoreButton`) is shown. Both open the same
   `WorkspaceSelectionMenu` (same commands, enabled states, accessible name "More tree actions" and keyboard path). This matters for
   **Up one level** and **Open Trash**, which are in no other menu (§2.2). Full matrix: §3.4.1.
4. **All buttons of one group hidden** → the group disappears and rule 2 decides the separators; nothing else changes.
5. **All buttons of a toolbar hidden** → P27-Q5(a): shown exactly as if that toolbar were switched off: the toolbar collapses and the
   compact More takes its place. The `show*Toolbar` value is not changed.
6. **Getting buttons back:** Settings → Workspace always lists every button (also when the toolbar is off or empty). In addition,
   P27-Q3(a): the toolbar's right-click menu (and the content More menu) get "Customize buttons…", which opens Settings on the Workspace
   page; P27-Q3(b) would add per-button "Hide this button" / "Show all buttons" quick actions (§3.5 quick save).
7. **Keys** (F2, Del, Enter, Backspace, Ctrl+I, Ctrl+F, Ctrl+Shift+A/T) and **drag and drop** never depend on button visibility.
   Hiding a button never disables a command.
8. **Keyboard focus:** a collapsed button is not a Tab stop; the Tab order of the remaining buttons is unchanged. If the focused
   button is hidden while focus is on it (possible only with the P27-Q3(b) quick action), focus moves to the next visible control of
   the same toolbar, else to More, else to the tree / content list.
9. **Phase 26 banners** are not affected; a failed quick save reports in the Workspace banner as today (a persistent error).

#### 3.4.1 Toolbar / More matrix (proposed options Q4(a) + Q5(a); both still pending)

Applies to **the tree toolbar and the content toolbar alike**, assuming the area that holds them is shown (tree: the Workspace tab's
tree column; content: a Project is selected and its content is shown).

| State | Toolbar | That toolbar's More (⋯) | Tree: where | Saved values |
| --- | --- | --- | --- | --- |
| Switch on, no button hidden | every button shown | hidden | both tree Mores hidden | unchanged |
| Switch on, some buttons hidden | only the remaining buttons shown (separators per rule 2, content only) | **shown** | at the **end of the tree toolbar** only | unchanged |
| Switch on, every button hidden | collapsed | **shown** | **beside search** only | the switch stays **on** |
| Switch off | collapsed | **shown** | **beside search** only | per-button values kept (not rewritten) |

Context rules that stay on top of the matrix:

- **Content toolbar while the project Trash is open:** the content toolbar **and** the content More are both hidden in every row of the
  matrix (today's `IsTrashOpen = False` condition is kept on both).
- **Content area not shown** (no Project selected, a Folder selected): neither the content toolbar nor its More is shown, as today.
- **Tree More** (review fix): at the end of the tree toolbar while the toolbar is drawn with a hidden button, beside search while it is
  collapsed; never both; both open `WorkspaceSelectionMenu`. The selection strip's More (`SelectionMoreButton`) is always visible and
  is not part of this matrix.
- In the view model the matrix becomes computed flags, raised when settings change: `IsTreeToolbarVisible` /
  `IsContentToolbarVisible` (switch && any visible button); `IsContentMoreVisible` (switch off || any hidden button); for the tree,
  `IsTreeToolbarMoreVisible` (toolbar drawn && any hidden button → the More at the end of the toolbar) and `IsTreeMoreVisible`
  (toolbar collapsed → the More beside search). XAML binds to these flags; the switches themselves keep their names (§6.6).
- Under Q4(b) the "some buttons hidden" row would keep More hidden; under Q5(b) the "every button hidden" row would also turn the
  switch off. Both alternatives remain open in §7.

### 3.5 Saving only what the user changed

- New edit member `SettingsEdit.Buttons` (`WorkspaceButtonChanges`): a set of `(side, id) → bool`. Empty means not written. Under the
  lock, on the document as it is now, the store writes **only** `ui.workspace.treeButtons.<id>` / `contentButtons.<id>` for each named
  pair (`Child` creates `treeButtons` / `contentButtons` when missing). Every other member — other ids, unknown ids, `show*Toolbar`,
  `ui.notes.autosave`, `ui.window`, `lastPrimaryTab`, Repository, unknown members anywhere — keeps its on-disk value. A re-shown button
  is written as `true` (not removed), P27-Q6(a).
- `WorkspaceButtonChanges` refuses ids that are not in the catalogue of §2.2 (a programming error, thrown before the lock).
- **Dialog:** `SettingsViewModel` keeps the opened values of every button and sends only the pairs the user changed
  (`ChangedButtons`, like `ChangedToolbars`). It joins the existing commits: UI-only → `SaveUiPreferencesAsync(toolbars, buttons,
  notesAutoSave)`; with a Repository edit → `SaveRepositoryAsync(..., buttons)`, which validates first and writes nothing on an error.
  `ChangesOnlyNotesAutoSave` and the "no change sends nothing" rule must also consider buttons.
- **Quick action** (only with P27-Q3(b)): `SettingsService.SaveWorkspaceButtonAsync(side, id, show)` = one pair, never replaces an
  unreadable file (`FileUnreadable`, nothing written, error in the banner), shown state = saved state (as `SetToolbarAsync`).
- **Snapshots after a save** (as `SettingsService.CommitAsync` does today, `SettingsService.cs:180–216`): the saving instance's
  `Current` becomes the settings **as saved**, i.e. the merged document the store wrote — its own pairs **plus** whatever other
  processes had saved before (`StaleCurrent_AfterAnotherProcessSaves_…` already proves this for Repository). `SettingsService.Changed`
  then refreshes `WorkspacePreferencesViewModel` in that process (marshalled to the UI thread).
- **Another process is not told.** Its `Current` stays the snapshot of its own last load or save, so it does not show a change made
  elsewhere until it re-reads the settings (restart → `LoadOrCreate` + `Initialize`) or completes its next save, which returns the
  merged snapshot. That later save still sends only its own changed pairs, so it never undoes the other process's pairs. Same as
  today's toolbar switches. Example (TB-S5): A hides `rename`; B, loaded before that, hides `checkAll` → the file has both, `B.Current`
  has both, `A.Current` has only `rename` until A re-reads or saves again.
- **The dialog sends only what the user changed** against the values the dialog **opened** with, never against `Current` at save time.

## 4. Risks

- **Lost writes between windows/processes:** mitigated by per-pair edits on the re-read document under the lock (§3.5), covered by
  TB-S5–S8. The dialog must diff against its **opened** values, not against `Current` at save time.
- **Stale snapshot read as "lost":** another process's `Current` does not show our change until it re-reads or saves (§3.5). Tests must
  not expect it to (TB-S5 checks the file, the saver's snapshot and the other snapshot separately).
- **Phase 13A structural contracts:** Q4(a) changes the exact Visibility bindings / conditions those contracts pin (§6.6). Risk of
  either weakening the old "toolbar off → More with every action" regression or leaving the contracts red; §6.6 says which assertions
  change and which stay.
- **Separators:** a fixed separator between fixed positions would leave a double separator or a leading/trailing one when a group
  empties; rule 2 (§3.4) derives each separator from the visible groups (TB-V4, GT27-4).
- **A command with no other entry point:** Up one level and Open Trash are not in the list menu; mitigated by §3.4 rule 3 (More as soon
  as one button is hidden) or, alternatively, by P27-Q8.
- **Old profiles:** must open unchanged (§3.2); TB-M1–M4.
- **Settings page length:** 23 extra checkboxes; mitigated by collapsible lists (P27-Q2).
- **Strict JSON:** a hand-edited wrong type makes the file unreadable as today (P27-Q10).
- **Scope creep:** the selection strip roughly doubles GUI work; kept out unless P27-Q1(b).

## 5. Out of scope (Phase 27)

New commands, new keys, reordering buttons, icon/label changes, the Repository and Owner toolbars, the selection strip (unless
P27-Q1(b)), schema or migration changes, packages, version, the .NET 8 legacy variant, release.

## 6. Acceptance tests (design level; fake data; temp settings files; gates, no sleeps)

### 6.1 Settings model and store (`WorkspaceButtonSettingsTests`, new)

- **TB-D1** new profile (no file): every tree and content button shown; the file written at creation has no `treeButtons` /
  `contentButtons`.
- **TB-D2** file without the objects, with an empty object, or with only unknown ids: every known button shown; unknown ids preserved
  in memory and on the next save.
- **TB-M1** old file `showTreeToolbar=false`: tree toolbar hidden, compact More shown, no per-button key created by loading or by an
  unrelated save (Repository, autosave, window state).
- **TB-M2** old file `showContentToolbar=false` + `contentButtons.check=false`: content toolbar hidden; switching it on shows all but Check.
- **TB-M3** old file `showSelectionToolbar=false`: unchanged meaning (regression of the existing case).
- **TB-M4** a file written by this build opened by the previous build's loader (Phase 26 types): loads, all buttons shown; that
  build's toolbar quick save keeps `treeButtons` / `contentButtons` untouched.
- **TB-S1** hide one tree button: exactly one key written (`ui.workspace.treeButtons.<id>=false`); every other byte-relevant member
  (Repository, `show*Toolbar`, `ui.notes`, `ui.window`, unknown members in `ui.workspace` and in `treeButtons`) unchanged. Same for a
  content button. Theory over every id of both sides.
- **TB-S2** show it again: `true` written; nothing else changes.
- **TB-S3** case-insensitive read (`"CheckAll": false`) and the write updates that member instead of adding a second one.
- **TB-S4** an unknown id in an edit is refused before the lock; nothing written.
- **TB-S5** two instances loaded from the same file. A hides `rename` and saves. Then B, whose `Current` is still the snapshot from
  before A's save, hides `checkAll` and saves. Three states are checked **separately**:
  1. **File:** a fresh load of `settings.json` has `treeButtons.rename = false` **and** `contentButtons.checkAll = false`.
  2. **`B.Current`:** has both (B's save returned the merged snapshot it wrote, §3.5).
  3. **`A.Current`:** still reflects only A's own save — `rename = false` and `checkAll` shown (A has not seen B's save). Then A
     either re-reads the settings (new `LoadOrCreate` + `Initialize`) **or** completes another save (for example hiding `newNote`);
     after that, A's snapshot has `rename = false` **and** `checkAll = false` (and `newNote = false` in the second variant). Both
     variants are run.
  B's save sent only `checkAll`; A's second save sent only `newNote` (only changed pairs are sent).
- **TB-S6** interleaved: A's dialog opens, B hides `newNote` and saves, A changes only `moveTo` and saves → `newNote` stays hidden.
- **TB-S7** A's dialog opens with `open` hidden, B shows it, A saves an unrelated change → `open` stays shown (unchanged pair not sent).
- **TB-S8** B saves Repository / autosave / window state between A's open and save → A's button save keeps them.
- **TB-S9** quick save (P27-Q3(b)) on an unreadable file → `FileUnreadable`, file untouched; explicit dialog save → replaced, copy kept.
- **TB-S10** lock held by another process → timeout, nothing written; write failure → reported, `Current` unchanged.
- **TB-S11** wrong types (`treeButtons: 5`, `"rename": "no"`) → unreadable for both save kinds (P27-Q10(a)).

### 6.2 Dialog (`SettingsDialogUiSaveTests` additions)

- **TB-UI1** buttons only → `SaveUiPreferencesAsync`, no Repository sent, only the changed pairs.
- **TB-UI2** buttons + toolbar switch + autosave → one commit, exactly those keys.
- **TB-UI3** Repository edit + buttons, valid → one commit; invalid → refused, no button key written.
- **TB-UI4** toggled then toggled back → nothing sent for that pair; "no change" → nothing written.
- **TB-UI5** "Show all buttons" with two hidden → exactly those two written `true`.
- **TB-UI6** toolbar switch off → its button checkboxes disabled, values kept; Cancel writes nothing.

### 6.3 View model (`WorkspaceInfoAndToolbarTests` additions)

- **TB-V1** each button's visibility = switch && own key, for both sides (theory over ids).
- **TB-V2** hiding any button keeps its command executable from the menu / More / key path.
- **TB-V3** the §3.4.1 matrix, as a theory over **both** toolbars (tree, content) × the four states, with the area shown:
  | State | `Is<T>ToolbarVisible` | `Is<T>MoreVisible` | Saved values after the check |
  | --- | --- | --- | --- |
  | switch on, none hidden | true (all buttons visible) | false | unchanged |
  | switch on, some hidden (one; and all but one) | true (only the others visible) | true | unchanged |
  | switch on, all hidden | false | true | switch still `true` |
  | switch off (with and without per-button keys) | false | true | per-button keys unchanged |
  For the **tree** the More column is split (review fix): none hidden → both tree Mores hidden; some hidden → only
  `IsTreeToolbarMoreVisible` (end of the toolbar); all hidden or switch off → only `IsTreeMoreVisible` (beside search); never both,
  and together they equal the More column above. The content toolbar keeps its single `IsContentMoreVisible`.
  Plus the content context rules: with the project Trash open, content toolbar **and** content More are hidden in all four states;
  with no Project selected neither is shown. Every row also asserts that each command of that toolbar stays executable (TB-V2).
- **TB-V4** content-toolbar separators (rule 2, §3.4), asserted as the ordered list of visible groups and separators:
  - none hidden → `Navigate/create | Item | Check | Trash` (three separators);
  - **Check fully hidden, Item and Trash visible** → `… Item | Trash`: **exactly one** separator between Item and Trash, none doubled;
  - Navigate/create fully hidden → no separator before Item (none at the start);
  - Trash hidden → no separator after Check (none at the end);
  - **only one group visible** (for example only Item) → **no separator**;
  - tree toolbar → never any separator.
- **TB-V5** `SettingsService.Changed` from another thread updates visibility on the UI context.
- **TB-V6** preferences loaded after the view model was created are applied (as the existing start-up case).

### 6.4 Contract (`Phase27ContractTests`, new)

- **TG27-C1** every button in the two toolbars carries a catalogue id and binds its visibility to that id; no catalogue id is missing
  from XAML and no extra id exists.
- **TG27-C2** every catalogue command is reachable without its button (menu, More or key), Up one level and Open Trash included.
- **TG27-C3** the Settings page has one named checkbox per catalogue id plus "Show all buttons" per toolbar. Review fix: both lists use
  one group template (heading, then the checkboxes with icon and label); the groups follow §2.2 and toolbar order; every catalogue
  icon is exactly the `Img.*` image of that toolbar button (none for text-only buttons) and exists in the icon dictionary.
- **TG27-C4** the store writes `treeButtons` / `contentButtons` only from `SettingsEdit.Buttons`; nothing in Phase 27 calls the full
  `Save(AppSettings)`.
- **TG27-C5** the §3.4.1 matrix in XAML, for both toolbars: `TreeToolbar` binds its Visibility to `IsTreeToolbarVisible` and
  `TreeMoreButton` to `IsTreeMoreVisible` (collapsed); review fix: `TreeToolbarMoreButton` is the last child of `TreeToolbar`, bound to
  `IsTreeToolbarMoreVisible`, with the same `WorkspaceSelectionMenu`, name, tooltip and Click-opens-menu path as `TreeMoreButton`, and
  the two flags are exclusive; `ContentToolbar` and `ContentMoreButton` keep their `IsTrashOpen = False` condition and add
  `IsContentToolbarVisible = True` / `IsContentMoreVisible = True` respectively; no other element (search, tree, LIBRARY, breadcrumb,
  facts, Info, `SelectionMoreButton`) binds to any of these flags; each content separator binds to a per-gap flag (rule 2). Together
  with the updated Phase 13A contracts of §6.6, which keep the three switches, the compact More with every action, and one
  checkbox per toolbar.

### 6.5 GUI (Windows, local; test profile only, isolated launcher, `--data-root`; real input; state read via UIA)

- **GT27-1** new test profile: both toolbars show every button; Settings lists every button ticked.
- **GT27-2** copy of an old-style profile with `showTreeToolbar=false`: tree toolbar hidden, More present; turning it on shows all buttons.
- **GT27-3** hide Rename and Archive folder (tree) and Check all, Stop checking (content) in Settings, Save: those buttons gone, others
  in place; the content Check group keeps Check; F2 still renames; the More menus contain the hidden actions. Review fix (partial
  tree toolbar): exactly **one** "More tree actions" is on screen, as the **last item of the tree toolbar** after Archive project … Remove
  empty folder; the More beside search is not shown; Enter / Space on it and a click open `WorkspaceSelectionMenu` with Rename and
  Archive folder available. The content More appears after the content toolbar.
- **GT27-4** hide every Check-group button (Check link, Check all links, Stop checking), Item and Trash groups still visible: read the
  content toolbar's children via UIA in order — Item buttons, then **exactly one** separator, then Open Trash; no separator at either
  end. Then hide every button except the Item group: **no separator** at all. (Today's separators are `Border` elements, which have no
  UIA peer; the implementation either uses WPF `Separator` controls, exposed as `ControlType.Separator`, or this case reads the gaps
  from a `PrintWindow` image of the WorkHub window only — never a screen-region capture.)
- **GT27-5** hide every tree button: tree toolbar collapses, only the More **beside search** is shown (no More in a toolbar) and
  `showTreeToolbar` stays `true` in `settings.json`; Settings still lists them; "Show all buttons" + Save restores them.
- **GT27-6** hide Up one level and Open Trash: both reachable from the content More; Backspace still goes up.
- **GT27-7** close and reopen WorkHub on the same profile: the choice is kept; `settings.json` diff shows only the changed pairs.
- **GT27-8** two windows on the same test root: window B hides a content button and saves; window A (opened earlier) changes a tree
  button and saves; the file keeps both; window A after restart shows both.
- **GT27-9** with Repository settings edited by window B after A's Settings dialog opened: A's button-only save keeps B's Repository.
- **GT27-10** (P27-Q3) "Customize buttons…" opens Settings → Workspace; with P27-Q3(b), right-click → Hide this button hides only it.

### 6.6 Phase 13A contract regression plan (`tests/WorkHub.Tests/Architecture/Phase13AUiContractTests.cs` at `5fcf521`)

These tests read `MainWindow.xaml` / `SettingsWindow.xaml` as XML. With Q4(a) + Q5(a) some pin today's exact bindings and must be
**updated** in the implementation commit; the rest must pass **unchanged**. No assertion is deleted without a replacement that keeps
its intent.

| Test | Assertion today | Phase 27 (Q4(a) + Q5(a)) |
| --- | --- | --- |
| `ThreeToolbars_EachFollowOnlyTheirOwnPreference_AndNothingElseIsHidden` | `TreeToolbar` Visibility is exactly `{Binding ShowTreeToolbar, Converter={StaticResource BoolToVisibility}}` | **Changes** to `{Binding IsTreeToolbarVisible, …BoolToVisibility}`. |
| same | `ContentToolbar` has the condition `{Binding DataContext.ShowContentToolbar, ElementName=WorkspaceTree}` | **Changes** to `DataContext.IsContentToolbarVisible` = `True`; the `IsTrashOpen = False` condition must still be present. |
| same | no toolbar references another toolbar's switch; search, tree, LIBRARY, breadcrumb, facts, Info, `SelectionMoreButton` follow no switch | **Kept**, extended to the four new flags (a tree flag never appears in the content toolbar and vice versa; the always-visible elements reference none). |
| `HiddenTreeOrContentToolbar_LeavesACompactMore_WithEveryActionOfThatToolbar` | `TreeMoreButton` Visibility is exactly `{Binding ShowTreeToolbar, Converter={StaticResource InverseBoolToVisibility}}` | **Changes** to `{Binding IsTreeMoreVisible, …BoolToVisibility}` — after the review fix this flag means "tree toolbar collapsed" (switch off or every button hidden); the partial case uses `TreeToolbarMoreButton`. The tree command set now skips the inline More (no Command) and the inline More's menu is checked. |
| same | `ContentMoreButton` has the condition `ShowContentToolbar = False` | **Changes** to `IsContentMoreVisible = True`; its `IsTrashOpen = False` condition is **kept**. |
| same | `TreeMoreButton` opens `WorkspaceSelectionMenu`, which contains every `TreeToolbar` command; the content More menu contains every `ContentToolbar` command; `ContentMoreButton` is outside `ContentToolbar`; both have automation names | **Kept unchanged.** This is the regression for the old behaviour: with the whole toolbar off, More is visible and reaches every command. TB-V3 row "switch off" and TG27-C2 assert it at runtime. |
| `BreadcrumbAndContentActions_ShareOneWrappingRow_AndEveryActionStaysAccessible` | `ContentToolbar.Elements(Button)` (direct children) are exactly the 14 named buttons, each with a tooltip | **Kept** if the buttons stay direct children (separators get per-gap visibility flags only). If the implementation wraps groups in panels, the assertion moves to `Descendants(Button)` with the same ordered list — no other change. |
| `OnlyTheActionGroupIsHideable_MoreAndInfoAlwaysStay` | selection toolbars bind `ShowSelectionToolbar`; `SelectionMoreButton` and Info outside them and follow no switch | **Kept unchanged** (selection strip out of scope unless Q1(b)). |
| `ContextualShowAndHide_AffectOnlyTheToolbarOfThatMenu` | every menu header containing "toolbar" maps to the Show/Hide command of that toolbar (parsed from the header) | **Kept unchanged.** The new "Customize buttons…" item (Q3(a)) must not contain the word "toolbar", or this parser would treat it as a switch; Q3(b) items likewise ("Hide this button", "Show all buttons"). |
| `SettingsWorkspacePage_HasOneClearlyNamedCheckboxPerToolbar` | three named switch checkboxes bound to `Show*Toolbar` | **Kept unchanged**; TG27-C3 adds the per-button checkboxes. |
| icon / naming / shortcut contracts (`IconOnlyControls_…`, `EachCommand_UsesOneIcon_…`, `NewShortcuts_DoNotCollide…`) | | **Kept unchanged**; no new key or icon in this phase. |

If Q4(b) is chosen instead, the two More rows keep "More only when the toolbar is collapsed" (switch off **or** all hidden), and the
`TreeMoreButton` binding still changes from the inverse of the switch to `IsTreeMoreVisible`. If Q5(b) is chosen, the "all hidden"
case writes the switch, and TB-V3's "switch still `true`" row changes accordingly.

## 7. Decisions (P27-Q1–Q10 decided)

Decided with the recommended options: **Q1(a)** tree and content toolbars only; **Q2(a)** collapsible "Buttons" lists on the
Workspace page; **Q3(a)** Settings only, plus "Customize buttons…"; **Q4(a)** More as soon as one button is hidden; **Q5(a)** an emptied
toolbar behaves like a switched-off one without changing the switch; **Q6(a)** `treeButtons` / `contentButtons`, missing = shown,
re-show writes `true`, no version bump; **Q7(a)** the switches stay and win when off; **Q8(b)** no new menu entries, Up one level and
Open Trash reached through More; **Q9(a)** every button shown in a new profile; **Q10(a)** wrong types make the file unreadable.
The options as they were proposed:

- **P27-Q1 scope (Phase 25 D10):** (a) tree toolbar (left) and content toolbar (right) only (recommended); (b) also the selection strip's
  Project / Folder buttons.
- **P27-Q2 Settings UI:** (a) collapsible "Buttons" list under each existing toolbar checkbox on the Workspace page (recommended);
  (b) a separate "Toolbars" page; (c) a "Customize toolbar…" dialog per toolbar.
- **P27-Q3 re-enable / quick access:** (a) Settings only, plus "Customize buttons…" in the toolbar's right-click menu and the content
  More (recommended); (b) also per-button "Hide this button" and "Show all buttons" quick actions (needs `ContextMenuService.ShowOnDisabled`
  for disabled buttons and the quick-save tests TB-S9).
- **P27-Q4 More (⋯) with a partial toolbar:** (a) shown as soon as one button of that toolbar is hidden (recommended; keeps Up one level and
  Open Trash reachable); (b) only when the whole toolbar is hidden or empty (requires P27-Q8(a)).
- **P27-Q5 an emptied toolbar:** (a) behaves exactly like a switched-off toolbar without changing the switch (recommended); (b) also turns the
  switch off.
- **P27-Q6 keys:** (a) `ui.workspace.treeButtons.<id>` / `contentButtons.<id>`, missing = shown, re-show writes `true`, no version bump
  (recommended); (b) remove the key on re-show; (c) a list of hidden ids.
- **P27-Q7 the old switches:** (a) keep `show*Toolbar`, the switch wins when off, per-button values kept (recommended, Phase 25 D11);
  (b) replace each switch with "all buttons hidden" (migration needed).
- **P27-Q8 buttons without a menu entry:** (a) add Up one level and Open Trash to the content list's right-click menu; (b) leave as is and rely
  on P27-Q4(a) (recommended for Phase 27); (c) make those two buttons not hideable.
- **P27-Q9 defaults for a new profile:** (a) every button shown (recommended); (b) a reduced default set (name it).
- **P27-Q10 wrong value types:** (a) the file is unreadable as today (recommended, consistent); (b) ignore only the bad member.

## 8. Not changed by this phase

No schema, migration, package or version change; `settingsVersion` stays 2 and the `show*Toolbar` switches keep their keys and
meaning. Phase 26 behaviour, the selection strip, the Repository and Owner areas, the .NET 8 legacy variant. No tag, no release.

## 9. Implementation status (pending verification)

Implemented on `codex/phase-27-toolbar-button-visibility` after `ac160d6`. The solution was compiled once (Debug, 0 warnings,
0 errors) to check the new code and tests build; **no test was run** and WorkHub was not opened. Pending: the Phase 27 test groups
below and the updated Phase 13A contracts in Debug and Release, the full suites, and GUI GT27-1–10 on a test profile (isolated
launcher, `--data-root`), including GT27-4 (separators) and GT27-6 (Up one level / Open Trash through More). Phase 26 evidence (§0,
including the 23 baseline failures in each full suite and O2 with its cause unknown) and the separately tracked Phase 15–23, D10 and
P3 items are unchanged.

**Files.**

- Core: `WorkspaceToolbarButtons.cs` (new: the §2.2 catalogue with ids, labels and groups; `WorkspaceToolbarLayout` — the §3.4.1
  matrix and rule 2 as pure functions; `WorkspaceButtonKey`; `WorkspaceButtonChanges`, which refuses ids outside the catalogue and
  stores the catalogue spelling); `AppSettings.cs` (`WorkspaceUiSettings.TreeButtons` / `ContentButtons`: case-insensitive, null
  when the file has no object and then not written; `IsButtonShown`; `Clone` copies them); `ISettingsStore.cs`
  (`SettingsEdit.Buttons`); `SettingsService.cs` (`buttons` joins `SaveUiPreferencesAsync` / `SaveRepositoryAsync`, one commit).
- Infrastructure: `JsonSettingsStore.cs` writes only the named `treeButtons.<id>` / `contentButtons.<id>` on the re-read document
  under the lock (the case-insensitive document updates a member of another casing instead of adding one).
- Presentation: `ToolbarButtonOption.cs` (new: one draft checkbox, opened value as baseline, `IsEnabled` follows the switch);
  `SettingsViewModel.cs` (`TreeButtons` / `ContentButtons`, `ShowAll…ButtonsCommand`, `ChangedButtons` diffed against the opened
  values, optional `initialPage`); `RepositoryAreaViewModel.OpenWorkspaceSettingsAsync`; `WorkspacePreferencesViewModel.cs` (`Saved`,
  `CustomizeButtonsCommand`, `OpenWorkspaceSettings`); `ToolbarFlags.cs` (new: indexer flags for XAML); `WorkspaceAreaViewModel.cs`
  (`IsTreeToolbarVisible`, `IsTreeMoreVisible`, `IsContentToolbarVisible`, `IsContentMoreVisible`, `TreeButtonVisible[id]`,
  `ContentButtonVisible[id]`, `ContentSeparatorBefore[group]`, refreshed on every save / start-up load).
- App: `MainWindow.xaml` (each toolbar button bound to its flag; toolbars and More bound to the matrix flags; the project-Trash
  condition kept on the content toolbar and its More; named separators bound per gap; "Customize buttons…" in the tree toolbar's
  menu, the content header's menu and the content More); `SettingsWindow.xaml` (two collapsible "Buttons" lists with "Show all
  buttons"); `App.xaml.cs` wires "Customize buttons…" to the Workspace page of Settings.

**Tests written, not run.**

- `Settings/WorkspaceButtonSettingsTests.cs`: catalogue; TB-D1, TB-D2; TB-M1–M4; TB-S1 (theory over all 23 ids, plus first-object
  creation), TB-S2, TB-S3, TB-S4; **TB-S5** as two tests — file / `B.Current` / `A.Current` checked separately, then variant (a) A
  re-reads and variant (b) A completes another save that sends only `newNote`; TB-S8; TB-S9; TB-S10 (lock, write failure); TB-S11;
  `Clone`.
- `Settings/SettingsDialogButtonSaveTests.cs` (all through `SaveCommand` / `CancelCommand`): the lists and names; Workspace initial
  page; TB-UI1–UI6; TB-S6 and TB-S7 (interleaved windows).
- `ViewModels/WorkspaceToolbarButtonLayoutTests.cs`: **TB-V3** matrix theory over both toolbars × six states (none / one / all but one
  / all hidden, switch off with and without per-button keys) incl. TB-V1 per-button flags and "nothing rewritten"; settings not
  wired; TB-V2 (tree commands); **TB-V4** separator theory (Check hidden → exactly one separator between Item and Trash; none at the
  start or end; one group → none) and a partly hidden group; TB-V5 (notifications; off-thread save marshalled); TB-V6; "Customize
  buttons…" wiring.
- `Architecture/Phase27ContractTests.cs`: TG27-C1–C5 (ids in catalogue order; More reaches every command incl. Up one level and Open
  Trash; Settings lists; store writes the objects only from `SettingsEdit.Buttons`; matrix bindings, Trash condition, separators,
  "Customize buttons…" in exactly the approved menus and without the word "toolbar").
- `Architecture/Phase13AUiContractTests.cs`: updated exactly as §6.6 (`TreeToolbar` / `TreeMoreButton` Visibility,
  `ContentToolbar` / `ContentMoreButton` conditions incl. `IsTrashOpen = False`; the cross-toolbar and always-visible checks extended
  to the new flags). The "whole toolbar off → More with every action" assertions are kept unchanged.

**Review fixes after `180dfcd` (written, not run).**

- **Grouped "Buttons" lists with icons (§3.3).** The catalogue gains each button's `Icon` key (the toolbar button's own `Img.*`
  image; null for the three text-only buttons), `TreeGroups`, `GroupsOf` and `GroupTitle`. `ToolbarButtonGroup` (new) holds a group's
  heading and the **same** `ToolbarButtonOption` instances as the flat lists, so accessible names, draft values, "Show all buttons",
  the disabled state while a switch is off, and Save / Cancel are unchanged. `SettingsWindow.xaml` renders `TreeButtonGroups` /
  `ContentButtonGroups` through one group template; `IconResourceConverter` (new, App) turns the key into the image from the existing
  icon dictionary. Regressions: TG27-C3 (template, groups and order, icon equals the toolbar button's image), the dialog test
  `GroupedLists_…`.
- **Tree More at the end of a partial toolbar (§3.4 rule 3, §3.4.1).** `TreeToolbarMoreButton` (new) is the last child of
  `TreeToolbar`, visible only while the toolbar is drawn with a hidden button (`IsTreeToolbarMoreVisible`); `TreeMoreButton` beside
  search is now visible only while the toolbar is collapsed (`IsTreeMoreVisible` = `WorkspaceToolbarLayout.IsCollapsedMoreVisible`).
  Both open `WorkspaceSelectionMenu` through the same Click handler pattern. The content toolbar is unchanged. Regressions: TB-V3 (tree
  rows split, never both, union = the approved matrix), TB-V5 / TB-V6 adjusted, TG27-C2 (both Mores' menu), TG27-C5 (position,
  bindings, exclusivity, same name / tooltip / keyboard path, flag users), Phase 13A `HiddenTreeOrContentToolbar_…` (tree command set
  skips the inline More; its menu checked). GUI plan: GT27-3 (partial: one More, at the end of the tree toolbar) and GT27-5 (all
  hidden: only the More beside search, switch unchanged).

**Deviations from the proposal text (for review).**

1. **Separators stay `Border` elements** (named `ContentSeparatorBeforeItem` / `…Check` / `…Trash`, visibility per gap). They have no
   UIA peer, so GT27-4 takes the proposal's second route: the gaps are read from a `PrintWindow` image of the WorkHub window only.
   Switching to WPF `Separator` controls was not done, to avoid a visual change that could not be checked without running WorkHub.
2. **TB-M4** cannot load a previous build's types in this test project; it runs the unchanged Phase 13A–26 save paths (toolbar switch,
   autosave) against a Phase 27 file and checks the button objects stay byte-for-byte equal. A real older-build check stays a manual item.
3. **TB-S9** (quick save) — Q3(a) adds no per-button quick save, so the case uses a non-dialog `SaveUiPreferencesAsync` call
   (`allowReplacingUnreadableFile: false`) against the dialog save.
4. **TB-V2** covers the tree commands in the view model; content-command reachability is covered structurally (TG27-C2: the content
   More menu holds every content toolbar command) and by GT27-3 / GT27-6.
5. **TB-V3 context rules** (project Trash open, no Project selected) are view rules: TG27-C5 asserts the `IsTrashOpen = False`
   condition on both the content toolbar and its More; the content area itself is collapsed when no Project is selected (unchanged).
6. **"Customize buttons…"** is not added to `WorkspaceSelectionMenu`, because that menu is also the tree's right-click menu and the
   strip's More. With the tree toolbar collapsed, Settings is reached with the Settings button.
7. **"Show all buttons"** is disabled while that toolbar's switch is off (its checkboxes are disabled then too), and when nothing in
   that list is hidden.
8. **Text-only buttons in the Settings lists** (Copy to another project, Move to another project, Open Trash) show no icon, because
   their toolbar buttons have none; the label column stays aligned by the empty 16 px image.
