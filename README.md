# WorkHub

Lightweight Windows desktop utility (C# / WPF / SQLite) that gives an internal development
team quick access to repositories, releases, internal tools, project locations, links and notes.

Local-first, low resource use, no background services.

## Structure

| Project | Layer | Depends on |
| --- | --- | --- |
| `src/WorkHub.Core` | Domain model + application use cases (no UI, SQLite or file formats) | – |
| `src/WorkHub.Infrastructure` | SQLite (`Microsoft.Data.Sqlite`), JSON settings, filesystem, process launching, logging | Core |
| `src/WorkHub.Presentation` | View models + MVVM helpers, WPF-free (dialogs via `IDialogService`) | Core |
| `src/WorkHub.App` | WPF views, WPF dialog service, composition root (`WorkHub.exe`) | Core, Infrastructure, Presentation |
| `tests/WorkHub.Tests` | xUnit tests for Core, Infrastructure and Presentation (no window, no external process) | Core, Infrastructure, Presentation |

## Repository settings

Configure in **Settings → Repository** (SVN / Git):

- SVN host, SVN SYSTEM / SVN ORACLE / RELEASE prefixes, path to `TortoiseProc.exe`
- GitBucket host, GIT SYSTEM / GIT ORACLE prefixes

Generated target = `host` + `/` + `prefix` + `SystemCode`, unless a System's repository membership has a custom target.

A **new** `settings.json` starts with the approved configuration (an existing file is never changed or filled in):

| Setting | Initial value |
| --- | --- |
| SVN host | `http://10.194.105.25/svn/` |
| SVN SYSTEM / SVN ORACLE prefix | `GeSL_doc_` |
| RELEASE prefix | `GeSL_rel_` (unchanged default, on the SVN host) |
| TortoiseProc.exe | `C:/Program Files/TortoiseSVN/bin/TortoiseProc.exe` (a starting value; a missing program is still reported) |
| GitBucket host | `http://10.194.105.25:8080/gitbucket/root/` |
| GIT SYSTEM / GIT ORACLE prefix | `GeSL_src_` |

For SystemCode `4000000002` this gives `http://10.194.105.25/svn/GeSL_doc_4000000002` (SVN SYSTEM/ORACLE) and
`http://10.194.105.25:8080/gitbucket/root/GeSL_src_4000000002` (GIT SYSTEM/ORACLE).

## Initial Systems

A **new** environment starts with the approved System master data (75 Systems, 192 repository memberships: 42 SYSTEM
entries in SVN SYSTEM, GIT SYSTEM and RELEASE; 33 ORACLE entries in SVN ORACLE and GIT ORACLE). The data is embedded in
`WorkHub.Infrastructure.dll` (`Seed\InitialSystems.xml`) and loaded with the same rules as the legacy XML import.

"New" means there is no database file yet (or only an empty SQLite file). The new database is built completely in
`Data\workhub.db.new` (schema, then the initial Systems in one transaction) and only then moved into place, so a failed
or interrupted first start keeps nothing and the next start simply tries again. An existing database is never seeded,
even if its Systems table is empty, and Systems the user removed are not recreated.

## Owner Manager

User-defined launcher groups below the fixed Repository groups (schema v2). Items open a web page (http/https),
a file (default app), a folder (Explorer) or a program (.exe started directly, no shell). Targets are used as entered;
WorkHub never deletes or modifies them. Passwords are never stored; `CredentialId` is reserved for a future vault.

**Favorites.** **Add to Favorites** (toolbar, More (⋯), right-click) marks a launcher; **Favorites** then appears above
the Owner groups and lists every favorite, ordered by group then by the launcher's place in its group, with its group's
name. It has no order of its own, so Add Item, Move Up/Down and Move to… are unavailable there; Open, Edit, Copy target
and Delete work as in a group.
- **Remove from Favorites** only removes the mark, without asking: the launcher stays in its group, unchanged.
- **Delete** in Favorites deletes the launcher itself from its group (and from WorkHub). Its confirmation names the
  group and points to Remove from Favorites; Cancel is the default.
- Marking or unmarking does not change the launcher's Updated date. Editing or moving a launcher keeps the mark;
  deleting it or its group removes it. The mark is stored in the existing database column (no schema change), so
  backups and Restore carry it and older WorkHub versions ignore it.
- Favorites is shown only while at least one favorite exists. When the last one is removed or deleted while Favorites
  is open, Favorites disappears and the group you came from is selected again (or the first group; with no group left,
  the Repository group shown before). Another window's changes are seen when Favorites or a group is opened again.

## Workspace

The **Workspace** tab is a logical tree of Workspace Folders and Projects (schema v3). It is WorkHub metadata only:
creating, renaming or moving a folder or project never creates, moves, renames or deletes anything on disk.

- Folders can be nested; Projects sit at the top level or in a folder and cannot contain tree children.
- Folders and projects share one name space per location. Names keep their spelling, case and Unicode text (up to 200
  characters) but are compared ignoring case and width (NFKC + upper case), so `Tools`, `TOOLS` and `ＴＯＯＬＳ` clash.
- A Project has an internal, immutable id, a status (Planning, Active, Maintenance, On Hold, Completed; default Active)
  and optional Owner, Project manager (free text, 100 characters each), Description (4000 characters) and up to 20
  **tags** (schema v10, below).
- **Move to…** moves a folder or project to another folder or the top level; a folder cannot move into itself or one of
  its subfolders, and a name clash at the destination is rejected without changing anything.
- **Drag and drop** (Phase 25) does the same as Move to…, without the dialog: drag a project or folder row onto a folder row to move
  it into that folder, or onto the empty space below the rows or the "Move to top level" strip shown at the top during the drag.
  A project row is not a target. The same rules apply (checked again when you drop; another window's changes are respected); the
  result is shown in the banner; there is no confirmation and no Undo. Resting on a collapsed folder for about 0.8 seconds opens it.
- **Clicking empty space** in the tree clears the selection. Right-clicking empty space clears it too, so **New Folder…** and
  **New Project…** in that menu create at the top level; right-clicking a folder still creates inside it. The space to the right
  of a short name belongs to that row. Esc is unchanged.
- The tree loads when the tab is first opened, and a folder's contents load when it is first expanded.

**Layout.**
- **Selection header.** Selecting a folder or project shows a compact header: its name and location, then one strip
  with the project's status, Created and Updated dates, **Info**, the selection toolbar (Edit, Move, Archive, Move to
  Trash; for a folder: Rename, Move, Archive folder, Move folder to Trash, Remove) and **More (⋯)**. More holds the same menu as a right-click on the tree.
  The selected project's **content fills the rest of the pane**. On narrow windows the strip wraps (dates are never
  cut), and Move and Move to Trash are left to More.
- **Info** (the Info button, **Ctrl+I**, or Info in the menus) opens a drawer beside the content with Owner, Project
  manager, location, status, dates and Description, plus Edit…. For a folder it shows the location and what is
  directly inside. It follows the selection, and closes with ✕, **Esc**, when nothing is selected, or when Trash or
  Archived opens. On narrow windows it opens over the content.
- **Toolbars.** Settings → Workspace has one switch per toolbar, all on by default, each saved on its own:
  - **Show the tree toolbar**: New Folder, New Project, Rename, Move, Archive and Trash (for a project and for a folder)
    and Remove above the tree.
  - **Show the selection toolbar**: Edit, Move, Archive and Trash in the strip. Info and More stay.
  - **Show the content toolbar**: the content actions beside the breadcrumb.

  Hiding one toolbar never hides the others, search, the breadcrumb, the status and dates, Info, LIBRARY, the
  right-click menus or the keys. A right-click on the tree toolbar, the strip or the content header shows or hides
  only that toolbar, and Settings can always show a hidden one again. The choices are stored as
  `ui.workspace.showTreeToolbar`, `showSelectionToolbar` and `showContentToolbar` in `settings.json` (a missing value
  means shown) and are used by other open WorkHub windows after they restart.
- **Buttons of a toolbar** (Phase 27). Under the tree toolbar's and the content toolbar's switch, **Buttons** lists every button
  of that toolbar with its icon, in groups (tree: Create, Edit, Project lifecycle, Folder lifecycle; content: Navigate and
  create, Item, Check, Trash). Untick a button to hide only that button; **Show all buttons** ticks them all again. The
  choices are saved with **Save**, together with the rest of the dialog. A hidden button's command stays in the right-click
  menus, in More (⋯) and on its keys; it is only taken off the toolbar. A separator is drawn only between groups that both still
  show a button.
  - **More (⋯) of the tree:** while the tree toolbar is shown and at least one of its buttons is hidden, More sits at the end of
    the tree toolbar; while the tree toolbar is switched off, a compact More sits beside the search box instead. Both open the
    tree's menu.
  - **More (⋯) of the content:** shown after the content toolbar while the content toolbar is switched off or any of its buttons is
    hidden; it holds every content action, including Up one level and the project's Trash. The content toolbar and its More are
    hidden while the project's Trash is open.
  - **Customize buttons…** in the right-click menu of the toolbars (and in the content More) opens Settings on the Workspace page.
  - The choices are stored as `ui.workspace.treeButtons` and `ui.workspace.contentButtons` in `settings.json`: one `true` /
    `false` per button id. A missing button means shown, ids are read ignoring case, and ids this version does not know are kept.
    Only the buttons you changed are written. An earlier WorkHub (verified with the Phase 26 build) opens such a file, keeps both
    lists exactly as they are when it saves its own settings, and this version then shows every button choice again.
- **LIBRARY** (bottom of the left column): **Archived** (**Ctrl+Shift+A**) and **Trash** (**Ctrl+Shift+T**), each with
  the number of folders and projects it lists. It stays visible however long the tree is.
- **Icons.** Folders, projects, links, notes and every action use one graphical icon each, the same in the tree, the
  lists, the toolbars and the menus. They are original WorkHub artwork: vector drawings in
  `src/WorkHub.App/Resources/Icons.xaml`, as is the WorkHub logo in `Resources/Logo.xaml`. No third-party icon set, icon
  font or system icon is used, so no third-party licence notice applies.
- **Messages that hide by themselves** (Phase 26). A few successful results, which carry no action, hide about **5 seconds**
  after they appear: a move by drag and drop, "Removed the empty folder …", the result of a successful **Undo** (restored project
  or folder), and "Restored to …" in a project's content. The 5 seconds wait while the pointer is over the message or keyboard
  focus is inside it (for example on its Dismiss button), and start again in full once both have left. While the Workspace tab
  (or, for a content message, that project) is not shown, the message stays; it gets a fresh 5 seconds when shown again. Every other message stays until you dismiss it or
  another message replaces it: errors and refusals, a partial result (for example a drop whose tree could not be updated),
  notices that tell you where to find something, and any message with **Undo** or **Details** (Undo stays available as long as
  before). ✕ (Dismiss) still closes any message at once. Messages in the Repository and Owner areas, in the Trash and Archived
  panels and in dialogs are unchanged.
- **Status details.** The window header shows only the WorkHub mark, plus problems and the test-data-root indicator.
  The database schema version and today's backup are shown in **Settings → Backups** and in the mark's tooltip.

**Window position and start tab.** When WorkHub closes it saves the window's position and size (or that it was
maximized) and whether Repository or Workspace was open, as `ui.window` and `ui.lastPrimaryTab` in `settings.json`; the
next start opens the same way. Nothing else in the file is changed by this save.
- A saved position is used only while at least 120 × 32 pixels of its title bar fit on one monitor; otherwise (monitor
  removed, resolution lowered, edited values) WorkHub opens at the default size, centered. A window larger than its
  monitor is shrunk to fit. Monitors left of or above the main one are supported.
- Workspace opens at start only once startup has finished; a start that failed keeps the tab saved before it.
- A close that is refused (for example while a restore moves files) saves nothing. If the settings file cannot be read,
  or another WorkHub window holds it for more than about 2 seconds, the position is not saved this time (noted in the
  log) and the window still closes. With several windows open, the one whose save succeeded last wins.
- After **Restore**, **Put back** or a restart, the new window starts before the closing one saves its position, so it
  opens with the position saved before (normally by the previous normal close); the next normal start uses the latest.
  Logging off or shutting down Windows with WorkHub open does not save the position.

### Workspace Trash (schema v7)

**Move to Trash** (toolbar, context menu, the selection strip or **Del** on a project; always confirmed) moves a whole
Project to the Workspace Trash. Only its marker changes: its details, project folders, links, notes and its own
project Trash entries stay exactly as they are (names, content, note revisions, timestamps) and are read-only while it
is in the Trash. Nothing on disk is touched.

- The project leaves the tree only once the move is saved; while it is saving, it stays selectable and its content stays
  usable. A different selection, its content and any open editor are never affected when the move completes.
- **Undo** (in the banner) restores it. Undo is offered only while you stay on the Workspace tab: leaving the tab (or
  Retry) withdraws it, and a move that completes after you left offers none. The project then selects itself only if you
  have not selected anything else since pressing Undo.
- **Trash (n)** (LIBRARY, bottom of the left column) lists them with the folder they came from and when; **Restore** (or Enter)
  puts the project back into that folder — by identity, wherever that folder is now — or the top level. A folder or
  project with the same name there refuses the restore; nothing is renamed, created or moved. Restoring never changes the
  selection; **Back** (or selecting a tree node) returns to it. The same list holds trashed folders (schema v9, below).
- A project in the Trash reserves no name and is hidden from the tree, search and Move destinations. Acting on a project
  another window moved to the Trash says "This project is in the Trash." and removes it from this tree. A note editor
  keeps your text: Copy draft works, Save as new note is not offered (it would write into the same project).
- **Remove folder** (or **Del** on an empty folder) permanently removes an **empty** Workspace Folder after confirmation.
  It is refused, with the reason and without a dialog, while the folder holds anything — including a project in the Trash,
  because restoring needs its original folder. There is no Undo for removal. **Del** on a folder that is not empty offers
  **Move folder to Trash** instead (below).
- Workspace Projects and Folders are never permanently deleted, and the Workspace Trash has no Empty Trash or automatic
  cleanup. Content in a project's own Trash can be deleted permanently (see "Deleting permanently from a project's Trash").

### Project Archive (schema v8)

**Archive** (toolbar, context menu or the selection strip; always confirmed; no keyboard shortcut) takes a finished
Project out of the tree without trashing it. Only its status (Archived) and an internal archive counter change: its
place, name, details, project folders, links, notes and project Trash entries stay exactly as they are. Nothing on disk
is touched.

- The project leaves the tree only once the archive is saved. If it is still selected then, its content pane closes; a
  different selection, its content and any open note editor are never affected. Open note editors stay open and keep
  saving: an archived project's content stays writable.
- **Undo** (in the banner) restores the exact status it had, with the same rules as Undo after Move to Trash. It applies
  only to that archive: if another window unarchived the project, or unarchived and archived it again, Undo changes
  nothing and says so.
- **Archived (n)** (LIBRARY, bottom of the left column) lists archived projects with the folder they are in. **Unarchive…** (or
  Enter) asks for the status (Completed is preselected) and puts the project back into that folder, wherever it is now.
  Unarchive never changes the selection; **Back** (or selecting a tree node) returns to it. The same list holds archived
  folders (schema v9, below).
- An archived project keeps its name: creating, renaming or moving something to the same name in that folder is refused
  with "An archived project named … already exists here." A folder that holds an archived project cannot be removed.
- An archived project cannot be renamed, edited, moved or moved to the Trash; unarchive it first. Search still finds
  archived projects and their content, marked "Archived"; revealing one opens Archived with it selected.
- **Archive projects…** (right-click on a folder, the tree's or the strip's More (⋯)) lists the projects directly in that
  folder; **Archive projects at the top level…** lists the top-level projects. Projects in subfolders are not listed (use
  Archive folder… for a whole branch). Completed projects start ticked; Space ticks or unticks a row, Ctrl+A ticks all,
  and Cancel is the default (Enter and Esc never archive). At most 500 projects are listed at a time. Each ticked project
  is archived on its own, exactly like Archive above, and only if it is still in that folder: a project moved elsewhere
  meanwhile is left as it is and shown where it is now. If the folder itself (or a folder above it) was archived or moved
  to the Trash meanwhile, the remaining projects are not attempted. The message says how many were archived and why the
  others were not (**Details** lists every project). **Undo** restores exactly the projects this action archived (each one
  only if it was not changed elsewhere) and never changes the selection.
- **Unarchive projects…** (Archived list, toolbar or right-click) lists the archived projects of the Archived list (not
  archived folders, and not projects inside an archived folder). Nothing starts ticked; one **Status** applies to every
  ticked project (Completed is preselected); Space, Ctrl+A and the default Cancel work as in Archive projects…. At most 500
  projects are listed at a time. Each ticked project is unarchived on its own, into the folder it is in now, and only if it
  is still archived as it was listed: one unarchived elsewhere is left as it is (and shown in the tree), and one archived
  again elsewhere stays archived. The message in the Archived list says how many were unarchived and why the others were
  not (**Details** lists every project); it is shown only if the list is still open from where you started. There is no
  Undo (archive the projects again instead). It never selects a project or changes the Workspace message.
- **Older WorkHub versions.** Schema v8 makes WorkHub 1.0.0 (schema v7) refuse this data folder from the next time it
  starts. A 1.0.0 window that is already open is not stopped by this, so close every WorkHub window before the first start
  of this version.

### Folder Archive and Folder Trash (schema v9)

**Archive folder…** and **Move folder to Trash…** (toolbars, context menu, More, or **Del** on a folder that is not empty)
act on a Workspace Folder **with everything in it**. Only that folder's own marker changes; nothing inside it is written,
so every folder and project below keeps its own state (status, archive, Trash) and nothing on disk is touched — the files
and folders that links point to are never moved, edited or deleted.

- **Confirmation.** The dialog shows the folder, where it is (where it goes back to), how many folders, projects (with
  how many of them are archived or in the Trash), links and notes it holds, and up to three of its direct children
  ("and N more"). Cancel is the default (also Enter and Esc). If anything it describes changes before you confirm — a
  project moved in or out, a relevant rename (also a case-only one), an item archived or trashed inside — nothing
  happens and a **new** confirmation shows the current state; only a new click goes ahead. Edits inside (note text,
  link targets, project details) do not count as changes.
- **While archived**, the folder and everything below it leave the tree and are listed as one row under **Archived**. The
  folder keeps its name (nothing else in that place may take it). Projects inside stay writable: their content can be
  edited and open note editors keep saving. No folder or project below it can be created, renamed, edited, moved,
  archived or moved to the Trash, and it is not a Move destination. Search still finds what is inside, marked "Archived (in folder …)"; revealing it opens Archived with the
  folder selected.
- **While in the Trash**, the folder and everything below it leave the tree and search and are listed as one row under
  **Trash**. The name is free for others. Everything below is read-only, including content: an open note editor keeps
  your text (Copy draft works; Save as new note is not offered) and saves again once the folder is restored.
- **An archived folder must be unarchived** before it can be moved to the Trash.
- **Unarchive** (Archived list) and **Restore** (Trash list) put the folder back exactly where it was, under its own name.
  Nothing is created, renamed or moved instead: if another folder or project took the name, or a folder above it is
  archived or in the Trash, the list says so and nothing changes. Archived and trashed items inside come back with
  their own states (a trashed project inside an archived folder is listed "in archived folder …" and can be restored
  once that folder is unarchived). Unarchive and Restore never change the selection.
- **Undo** (in the banner) applies only to that archive or move to the Trash, with the same rules as for projects: if
  another window cleared it, or cleared and repeated it, Undo changes nothing and says so.
- Only the outermost archived or trashed item is listed: a folder or project inside an archived or trashed folder
  belongs to that row. The LIBRARY counts are the numbers of rows listed.
- **Other windows.** A window that still shows a folder another window archived or moved to the Trash removes that
  branch as soon as it reads it again (expanding it, selecting something in it, or any change refused because of it),
  and says why. A selection elsewhere is never affected.
- **Older WorkHub versions.** Schema v9 makes WorkHub 1.1.0 (schema v8) refuse this data folder from the next time it
  starts. A 1.1.0 window that is already open is not stopped by this, so close every WorkHub window before the first
  start of this version. The upgrade keeps a validated copy of the v8 database under `Backups\Migrations`.

### Project tags (schema v10)

**New Project…** and **Edit…** have a **Tags** field: the project's tags as chips (✕ removes one) and a box. **Enter**, a
**comma** or a suggestion adds the typed text; **Backspace** in an empty box removes the last chip. Suggestions are the tags
already used on other projects (not those in the Workspace Trash; archived ones count), each in its most used spelling.

- A tag is 1–40 characters after trimming, on one line, without control characters. Its spelling is kept; tags compare like
  Workspace names (ignoring case and width), so `Infra`, `INFRA` and `ＩＮＦＲＡ` are the same tag. A project has at most 20.
  Adding a tag the project already has keeps the existing one and says "Already tagged “Infra”."
- **Save** saves the tags together with the other details, in one step: both or neither. Text still in the box is added
  first; if it is not a valid tag, or would be the 21st, the dialog stays open and nothing is saved. A box with only spaces
  counts as empty. A tag that stays keeps its spelling and creation date. A Save that does not change the tags leaves the
  stored tags as they are. If the project's tags were changed in another window (or by **Manage tags…**) after the editor
  read them, a Save that changes tags is refused: "The tags of this project were changed in another window. Nothing was
  saved." Your edits stay in the dialog, the current tags are shown, and **Use current tags** or **Keep my tags** decides
  before you save again.
- **Info** shows the tags; clicking one puts its name into the search box and searches (the words are split as usual, so
  `Client A` searches `Client` and `A`).
- **Manage tags…** (Workspace More (⋯) or right-click in the tree) lists the tags in use with how many projects carry them.
  **Rename…** changes a tag's spelling or name, and **Merge into…** folds it into another tag, in every project that is not
  in the Workspace Trash (archived ones included). **Preview** shows exactly what will change; **Confirm** applies it in one
  step, or not at all. If the tags changed in another window after the preview, nothing is written and the new preview is
  shown for a new Confirm. Projects in the Trash (directly or through a folder) keep their tags. A renamed tag keeps its
  creation date; a project that already had the target tag keeps that one. There is no Undo (rename back instead; a merge
  cannot be split automatically). Tags belong to projects only (not to folders, links or notes). While a change is being written
  the dialog cannot be closed; if the list cannot be refreshed afterwards, the change is still made and the result message says so.
- **Delete everywhere…** in the same dialog removes the selected tag from every project that is not in the Workspace Trash
  (archived ones included); projects in the Trash, directly or through a folder, keep it. **Preview** shows how many projects
  lose it and how many in the Trash keep it; **Confirm** deletes it in one step, or not at all. Confirm with the mouse, or
  with **Space** while Confirm has the focus — **Enter** and **Esc** never delete. If the tag changed in another window after
  the preview, nothing is deleted and the new preview is shown for a new Confirm. There is no Undo (backups still contain the
  tag). If the list or the project's details cannot be refreshed afterwards, the tag is still deleted and the message says
  so; close and reopen **Manage tags…** to see the list. A project editor that was open keeps working: a Save that does not
  change the tags keeps the deletion, and a Save that changes them asks you to review the current tags first.
- **Projects with this tag** (below the actions in **Manage tags…**) lists every project that carries the selected tag, with its
  folder (top level: "Workspace"), "Archived" or "In the Trash", and its own spelling when it differs; the header counts them
  ("4 projects, 2 in the Trash keep it", "— and N more" beyond the first 500). **Show in Workspace** (or **Enter** / double-click on
  a row) closes the dialog and selects that project where it is now — under **Archived** when it is archived; projects in the Trash
  cannot be shown, and the list never changes tags and does not filter the tree.
- Tags follow their project: archived projects keep them (read-only, still found by search); a project in the Workspace
  Trash keeps them read-only and they are not searched; Archive, Unarchive, Move to Trash, Restore and Undo change none.
  Copy/Move between projects copies content only, never tags. Permanent deletion from a project's Trash leaves its tags.
- Backups contain the tags. Restoring a v8 or v9 backup upgrades it after its own pre-migration copy (which stays at its
  old version, without tags); a v10 backup brings its tags back.
- **Older WorkHub versions.** Schema v10 makes any WorkHub built for schema v9 or older refuse this data folder from the
  next time it starts ("… schema v10, newer than this build supports (v9). Update WorkHub."), and their backup lists show
  v10 backups as newer. Close every WorkHub window before the first start of this version. The upgrade keeps a validated
  copy of the v9 (or v8) database under `Backups\Migrations`.

### Project content (schema v4–v6)

Selecting a Project shows its **Content** below the details: one container at a time (the Project root or one project
folder) with a breadcrumb. Project folders, links and notes never appear in the main tree and never touch the disk.

- **Project folders** nest inside one Project. Names follow the Workspace rules and are unique among sibling folders.
- **Links** point to a Folder, File (full local or UNC path) or Web page (http/https). Link names may repeat. Only
  surrounding spaces are trimmed; the target is otherwise stored exactly as typed. **Open** hands the target to
  Explorer, the default app or the browser; a link never creates, moves, renames or deletes its target.
- **Move to…** stays within the Project (for another project, see "Copy or move content to another project" below). If someone else moved the item after the dialog opened, nothing moves and the
  dialog says so.
- **Drag and drop** (Phase 29) does the same as Move to…, without the dialog: drag a folder, link or note row onto a folder row of
  the same list to move it into that folder, or onto a segment of the breadcrumb above it (the project or a parent folder) to move
  it up there. Links, notes, the dragged row itself and the current folder's own segment are not targets, and nothing can be
  dropped outside this list (the tree, another project or another window). The same rules apply, checked again when you drop
  (another window's changes are respected); there is no confirmation and no Undo, and resting on a folder row does not open it.
  "Moved “X” to “F”." hides after about 5 seconds; a refusal stays. If the move was made but the list could not be read again,
  the message says "The list could not be updated." and stays; the move is kept. While a drop is being written, a second drop,
  **Move to…** and the other content changes wait for it. Keyboard users keep **Move to…**.
- **Check** / **Check all** are manual (no polling or watchers). *Missing* means the location answered "not found";
  *Unreachable*, *Inaccessible*, *Timed out*, *Location busy* and *Checker busy* mean it could not be verified. At most
  four checks run at once (one per drive or server); each ends within 18 seconds. Web links are never contacted
  (*Not checked (web)*). Results are kept only until WorkHub closes.
- **Notes** (schema v5) are plain text at the Project root or in a project folder, listed after folders and links.
  Selecting a note shows a read-only preview below the list; Enter, double-click, Open or F2 opens the editor. Titles
  follow the Workspace name rules (they may repeat); content may be empty, up to 100,000 characters, and is stored
  exactly as typed (spaces, tabs and line breaks kept).
- The note editor saves on **Save** or **Ctrl+S** and stays open. Closing with unsaved changes asks
  Save / Don't save / Cancel; a failed save never loses the text. If the note was changed or removed elsewhere, nothing
  is overwritten: **Copy draft** puts the text on the clipboard and **Save as new note** saves it next to the original
  (or where the note last was), never anywhere else. After the editor closes, the list re-reads the notes it touched.
- **Save notes automatically** (Settings → Workspace, off by default; stored as `ui.notes.autosave`) also saves an open
  note 3 seconds after you stop typing, and at the latest 30 seconds after a change while you keep typing. It applies to
  editors opened after the setting is saved, and to a new note only after its first Save. Typing is never blocked and the
  text you see is never replaced (a title with spaces around it is stored trimmed, as with Save). It uses the same check as
  Save, so it never overwrites a change made elsewhere: if the note was changed elsewhere, moved to the Trash or deleted,
  or its project is in the Trash, automatic saving stops and the usual choices appear (Copy draft, and Save as new note
  except for a project in the Trash); if the database is busy it stops and asks you to press Save to try again. It never
  retries on its own and starts again after a successful Save or Save as new note. Closing with unsaved text still asks.
- Keyboard: Enter opens, F2 edits, Del moves to the Trash, Backspace or Alt+Up goes up.

### Trash (schema v6)

**Move to Trash** (toolbar, context menu or **Del**, always confirmed) removes a project folder, link or note from the
listing. A folder goes to the Trash together with everything still in it, as one entry. Only WorkHub's own records
change: files, folders and web pages a link points to are never moved, renamed or deleted.

- The confirmation shows how many items the folder contains at that moment. If another window changes the folder before
  the move happens, whatever it contains then goes with it; the message afterwards says exactly how many items moved.
- **Undo** in that message restores it at once. Undo is offered only while the same folder view is still shown.
- **Trash (n)** opens the project's Trash: each entry with the folder it came from, its item count and time.
  **Restore** puts it back into that folder, wherever the folder is now. Restore never creates, restores or renames
  anything else: if the folder is itself in the Trash ("Restore “Drafts” first"), no longer exists, or already has a
  folder with the same name, nothing changes and the entry stays in the Trash.
- An item put in the Trash separately keeps its own entry; restoring its parent folder does not restore it.
- Items in the Trash keep their names, content and note revision, and are read-only. They are hidden from listings,
  Move destinations and search; a folder in the Trash reserves no names. Acting on an item another window moved to the
  Trash says "This item is in the Trash." A note editor keeps your text when its note was moved to the Trash: Copy draft
  works, and Save as new note saves next to the original only if that folder is not in the Trash.
- The Trash keeps everything until it is restored or deleted permanently; there is no automatic cleanup.

### Deleting permanently from a project's Trash

In a project's Trash, **Delete permanently…** (toolbar, context menu or **Shift+Del** in the Trash list; one or more
selected entries) and **Empty Trash…** (every entry of that project) remove entries from WorkHub's database after a
confirmation.

- An item that was moved to the Trash separately from inside a folder (for example a note trashed before its folder) is
  deleted together with that folder. The confirmation lists such items under the folder they are in, with the totals. Selecting
  only such an item deletes only that item.
- The confirmation shows exactly what will be deleted: each entry with its kind, name, item count, when it was trashed and
  where it came from, the project (marked "(archived)" if it is archived) and the totals. **Cancel** is the default; Enter
  and Esc never delete anything. An archived project's Trash can be emptied like any other.
- **Before deleting, WorkHub makes a copy of the whole database** in `Backups\PreDelete\` (validated like a daily backup,
  and checked to contain exactly the confirmed items). If the copy cannot be made, nothing is deleted.
- If anything shown in the confirmation changes before the deletion (another window restores, trashes or deletes an entry
  of that selection, renames the project or a folder the items came from, archives or trashes the project or a folder
  above it), nothing is deleted and the message says so. Review the list and confirm again; WorkHub never retries on
  its own. Items trashed meanwhile that are not part of the selection do not stop a **Delete permanently**, but they do
  stop an **Empty Trash** (which must cover exactly the Trash you confirmed).
- While "Making a backup…" is shown you can **Cancel**: nothing is deleted, and a copy that was already made is kept and
  named in the message. The message says "Cancelled" even if the backup then fails or times out (the reason is written to
  the log). Once "Deleting…" is shown the deletion finishes (or, on an error, is rolled back completely), and
  the message says what happened.
- There is **no Undo**. Deleting removes the items from the **active database only**:
  - the PreDelete copy and your other backups (daily, pre-migration, pre-restore and earlier PreDelete copies) still
    contain them;
  - it is not a secure erasure: the database file and the disk may still hold the old bytes;
  - files, folders and web pages that links point to are never touched.
- To get deleted items back, restore a backup with **Restore…** (below). That returns the **whole database** to the
  moment the backup was taken: every later change (in any project) is undone too. It is not an item-level Undo.

### Copy or move content to another project

**Copy to another project…** and **Move to another project…** (content toolbar, More (⋯) and the right-click menu, next to
**Move to…**) act on the selected folder, link or note:

- Pick the destination **project** (archived projects are marked "(archived)"; projects in the Trash and the current project
  are not offered) and its root or one of its folders. The dialog shows what will be copied ("3 folders, 2 links, 2 notes"),
  how many items in the Trash inside a folder are **not** included, and both locations. **Cancel** is the default.
- Only active content is copied: a folder brings everything active inside it. Items in its Trash stay in this project's Trash.
  Copies are new items in the destination; they keep their creation date, and copied notes start at revision 1. Link targets
  are copied as text: files, folders and web pages are never touched.
- **Move** copies, then puts the original in **this project's Trash**, in one step: either both happen or nothing does. The
  original can be restored from the Trash as usual; restoring it does not remove or change the copy.
- A folder needs a name that is unique among the destination's folders (same rule as everywhere: "Specs", "SPECS" and
  "ＳＰＥＣＳ" collide). On a conflict the dialog suggests a name such as "Specs (2)"; nothing is renamed or merged until you
  confirm a name.
- If anything shown in the dialog changes before you confirm (another window renames, moves, trashes or edits it), nothing is
  copied and the message asks you to try again; the dialog is never resubmitted automatically. At most 10,000 items or
  32 MiB (33,554,432 bytes of UTF-8) of text are copied at once, and folders cannot end up nested deeper than the usual limit at the destination.
- The message after a copy or move offers **Open destination**, which shows the copy where it is now. There is **no Undo**
  across projects.

Not available yet: permanent delete of projects or folders of the Workspace, tags on folders or content, rich text,
dragging content between projects or onto the Workspace tree (content can be dragged within its project, see Project content
above) and manual ordering (including of Favorites).

### Workspace search

**Ctrl+F** on the Workspace tab (or the box above the tree) searches the whole local Workspace: folder and project names,
a project's Owner, Project manager, Description and tags, project-folder names, link names and targets, and note titles and
content. Systems and Owner Manager items are not included (the Repository tab keeps its own search and Ctrl+F).

- Words are separated by spaces (including the full-width space); every word must appear, each in any of an item's
  fields. Matching ignores case and width the same way Workspace names do (NFKC + upper case), so `abc` finds `ＡＢＣ` and
  `ｶﾀｶﾅ` is found by `カタカナ`; hiragana and katakana stay distinct. At most 8 words and 200 characters are used.
- While the box has text, the results replace the tree (at most 200, names first); Esc clears the box and shows the tree
  again. Each result shows where the item is and what matched, with a line of text for descriptions, targets and notes;
  a project found only through a tag shows "Tag: " and that tag (the first matching one in tag order).
- Enter or double-click **reveals** the item: the tree selects its folder or project, the content pane opens the folder
  the item is in now and selects it (a note shows its preview). Nothing is opened or launched; press Enter again on the
  revealed row for that.
- Results are a snapshot. Revealing always re-reads where the item is now: if it was moved, the reveal goes there; if it
  no longer exists, the result is removed. Items in the Trash — and everything in a project in the Workspace Trash — are
  never found; revealing one found earlier says "This item is in the Trash." (or "This item's project is in the Trash.",
  "This item's folder is in the Trash.") and removes that result. Archived projects and their content, and everything in
  an archived folder, are found and marked "Archived"; revealing one opens **Archived** with that project (or the
  outermost archived folder) selected (the tree selection does not change). A reveal updates only the folders on the item's path (including ones
  another window changed); other folders the tree already loaded are not re-read, and re-expanding a loaded folder does
  not refresh it either.
- Search only reads. While another program or window holds the database for writing, the search retries for up to 30
  seconds and says "Waiting for the database…"; typing again or clearing cancels it within about a second.

## Legacy XML import

**Settings → Data → Import Legacy XML** reads an old WorkHub `HubData` file once, on demand. Only `SystemCode`,
`SystemName` and the section are imported: `SYSTEM` items join SVN SYSTEM, GIT SYSTEM and RELEASE; `ORACLE` items join
SVN ORACLE and GIT ORACLE. A read-only preview shows counts, conflicts and invalid entries before anything is written;
the import itself is one transaction. Existing names, disabled memberships and custom targets are never changed, and
re-importing the same file adds nothing. SQLite stays the source of truth — the XML is not synchronized or exported.

## Isolated data root (`--data-root`)

`WorkHub.exe --data-root C:\WorkHubTest` runs WorkHub against a separate data folder instead of
`%LOCALAPPDATA%\WorkHub` (for testing or trying things out). Without arguments nothing changes.

The path must be a full local path whose parent exists. The folder must be new, empty, or an existing WorkHub data
folder. It may not be (or overlap) the normal `%LOCALAPPDATA%\WorkHub` folder. Arguments are checked before anything
is created; an invalid or unknown argument shows an error and exits (code 2). WorkHub never falls back to the normal
profile when an override was given. The header shows "Test data root: …" and the choice is logged in that root's log.

## Build and test

```powershell
dotnet build WorkHub.sln
dotnet test WorkHub.sln
```

Requires the .NET 10 SDK on Windows.

## Developer launches

While developing or testing, never start `src\WorkHub.App\bin\…\WorkHub.exe` directly (Explorer, IDE, shell): without
arguments it opens the real profile, `%LOCALAPPDATA%\WorkHub`. Use the reviewed script instead; agents use it too and
do not write their own launch helpers.

```powershell
New-Item -ItemType Directory C:\WorkHubTest11\roots -Force | Out-Null
tools\dev\Start-WorkHubIsolated.ps1 -DataRoot C:\WorkHubTest11\roots\try-1            # Release build
tools\dev\Start-WorkHubIsolated.ps1 -DataRoot C:\WorkHubTest11\roots\try-1 -Configuration Debug
```

- Every check runs before a process is created; a refusal starts nothing. The data root must be explicit, a strict
  child of `C:\WorkHubTest11\roots`, with an existing parent, and must not overlap the real profile after junctions,
  symbolic links, `subst` drives and 8.3 names are resolved. The executable is always this repository's build.
- After the start the script compares the process command line with the plan and reports `verified`, `MISMATCH` or
  `not independently verified` (inspection unavailable), recorded in `%TEMP%\WorkHubDev\launches.log`. This is
  verification only; it never stops the process. Report anything other than `verified` as such.
- Script tests: `powershell.exe -NoProfile -File tools\dev\tests\WorkHubDevLaunch.Tests.ps1` (fake repository, sandbox
  and profile under `%TEMP%`; nothing is launched).

Before and after a session that builds or launches the app, take a metadata snapshot of the real profile and compare:

```powershell
tools\dev\Get-ProfileSnapshot.ps1 -OutFile $env:TEMP\WorkHubDev\before.tsv
tools\dev\Get-ProfileSnapshot.ps1 -OutFile $env:TEMP\WorkHubDev\after.tsv
tools\dev\Get-ProfileSnapshot.ps1 -Compare $env:TEMP\WorkHubDev\before.tsv -With $env:TEMP\WorkHubDev\after.tsv
```

The snapshot lists names, sizes and timestamps only; it never reads contents or opens SQLite. **Equal metadata does not
prove equal content.** Say "untouched" only on the basis of a snapshot taken after the session's last activity, and only
as "no metadata change".

## Local data

On every start WorkHub ensures `%LOCALAPPDATA%\WorkHub\` contains:

```
Data\workhub.db        SQLite database (schema version in PRAGMA user_version)
Config\settings.json   application configuration (safe defaults, no secrets)
Logs\                  daily diagnostic logs
Backups\               database backups: Daily\ (daily backups), Migrations\ (pre-migration copies),
                       PreRestore\ (copies of your data made before a restore) and PreDelete\ (copies of the whole
                       database made before a permanent deletion from a project's Trash)
```

WorkHub also keeps three small lock files in `Data\` (`workhub-startup.lock`, `workhub-instance.lock` and
`Restore\restore.lock`) that coordinate windows on the same data folder, and `Data\Restore\<operation>\` folders that
record each restore (see "Restoring a backup"). Never delete or edit these.

`Security\credentials.whvault` is **not** created until Password Manager setup (later phase).
An existing database that cannot be opened, fails SQLite's quick integrity check, has a newer schema version, or is a
SQLite file with schema version 0 stops startup and is never replaced. Startup does **not** compare the schema with
WorkHub's own definition: a file at the current version that passes the quick check is used as it is.

## Database backups

**What is protected.** Only the database, `Data\workhub.db`: Systems and memberships, Owner groups and items, the
Workspace tree, Projects (including archived ones and those in the Workspace Trash), Project details, folders, links, notes (with their
revisions) and Project Trash entries. **Not protected:** `Config\settings.json` (repository hosts and prefixes, the
TortoiseProc path — recreated with defaults if lost), `Logs\`, and the files, folders and web pages that links and Owner
items point to (WorkHub stores only their paths and addresses).

**Daily backups (`Backups\Daily\`).** On the first start of each calendar day in Japan time (Asia/Tokyo, whatever the
computer's own time zone), after the database has been opened or upgraded, WorkHub makes one backup:

- It reads a consistent snapshot through SQLite (never a plain file copy), writes it to a temporary file, makes that file
  standalone (no `-journal`, `-wal` or `-shm` file belongs to it) and fully validates it — SQLite integrity check,
  foreign keys, the exact schema definition of this WorkHub version, and the same row counts as the database. Only then
  is it renamed to `workhub_daily_<day>_v<schema>_<time>.db`. An existing file is never overwritten.
- The live database is only read: its journal mode and its own `-journal`/`-wal`/`-shm` files are never changed.
- If another WorkHub window on the same data folder is already making today's backup, this start skips it. A failed
  backup (database busy for more than 10 seconds, disk full, folder not writable, failed check) shows a notice, removes
  nothing, and is retried at the next start that day. Startup itself never fails because of a backup.
- WorkHub keeps the **3 most recent fully validated** daily backups. It removes an older backup only after it has just
  made a new one, has confirmed three newer backups by a full check, and the old backup itself passes the full check.
  Damaged, unrecognized and future-dated files are never removed; neither are pre-migration backups or anything else in
  `Backups\`. Leftover temporary files of an interrupted backup are removed by the next backup.
- A clock set to the wrong day can create a backup under that day; such files are kept, and a file dated in the future
  is neither counted nor removed.

**Pre-migration backups (`Backups\Migrations\`).** Before a schema upgrade WorkHub makes the same kind of standalone,
validated copy at the old version. If it cannot, the database is **not** upgraded and startup stops, as before.

**PreDelete copies (`Backups\PreDelete\`).** Before every permanent deletion from a project's Trash WorkHub makes the same
kind of standalone, fully validated copy of the whole database (`workhub_predelete_v<schema>_<time>.db`) and checks that it
contains exactly the confirmed items. They are listed in Settings → Backups, can be restored with **Restore…**, and are
never removed automatically (also not when the deletion was then cancelled, refused or rolled back). Changes made after
the copy was taken are not in it. `Backups\PreDelete\predelete.lock` coordinates windows; never delete or edit it.

**Settings → Backups** starts with this start's status line (database schema version and today's backup), then lists the
backup folders and shows, for each backup, its date (Japan time), schema version, size,
status and whether this version can use it. *Quick-checked* is a light check made when the list loads; **Validate**
runs the full check (*Fully validated*). **Restore…** is described below. Nothing on the page deletes or overwrites a
backup.

### Restoring a backup

**Restore…** (Settings → Backups, or **Restore from a backup…** when WorkHub could not start) replaces your data with
the selected backup. It happens when WorkHub restarts, before the database is opened:

1. WorkHub copies the backup privately (checking that the copy is byte-for-byte identical) and fully validates the copy.
   Only a fully validated backup of this or an older schema version can be restored; newer, foreign, damaged,
   structurally different or non-standalone files are refused. It also checks your current data without changing it.
2. The confirmation shows the backup, its contents, and how your current data will be kept. Nothing has changed yet;
   **Cancel** (the default) leaves everything as it was. Unsaved Repository settings are saved or discarded first.
3. **Restore and restart** closes this window and starts WorkHub again. Every other WorkHub window on this data folder
   must be closed first (save open notes); WorkHub waits for them and never closes them itself. While it waits you can
   still **Cancel restore** — until WorkHub starts moving your data. After that, the restore finishes or can be put back,
   but not cancelled.
4. Your current data is kept before anything is moved: a **validated safety backup**
   (`Backups\PreRestore\workhub_prerestore_v<N>_<time>.db`) when it is healthy; a **preserved copy**
   (`workhub_preserved_v<N>_<time>.db`, *not* a validated backup) when it is newer, not recognized, structurally different
   or has broken links; nothing (but the files themselves) when it cannot be read. If your current data changed since you
   confirmed, or no safety copy can be made, the restore stops without changing anything.
5. The current `workhub.db` and its `-journal`/`-wal`/`-shm` files are moved, unchanged, to
   `Data\Restore\<operation>\previous\` (with exact copies in `asfound\` if sidecar files existed), the backup copy
   becomes `Data\workhub.db`, and WorkHub opens it as usual — an older backup is upgraded after its own pre-migration
   backup. Settings, `Logs\` and the files your links point to are not changed.

`Backups\PreRestore\` and `Data\Restore\` are kept forever: daily backup retention never touches them, and WorkHub never
deletes what they hold (only its own unfinished temporary files). Daily backups continue as before.

**Put back previous data.** If the restored backup cannot be opened (or could not be put in place), WorkHub offers
**Put back previous data**. It restarts WorkHub and moves your data from before the restore back into `Data\`; the
restored backup is kept in `Data\Restore\<operation>\restored\` (or stays staged). Once you choose Put back it **cannot
be cancelled**: if WorkHub is closed before it finishes, it continues the next time WorkHub starts. **Try starting
again** / **Retry** restart WorkHub without changing anything.

**Interruptions.** Every step is recorded in `Data\Restore\<operation>\journal.json` before it happens. If WorkHub's process is killed in
the middle, the next start recognizes exactly where it stopped from the journal and
the files and finishes the restore or the Put back. A database is only opened after the files are where they belong;
WorkHub never creates a new, empty database while your data is set aside. (This was tested for killed processes; it is
not claimed to survive a power loss or an operating-system crash.)

**Requirements and limits.** The WorkHub data folder must be on a local, fixed **NTFS** drive, with no links or
junctions inside it; network, removable, FAT/exFAT and ReFS folders are refused. Older WorkHub versions do not know
about restores: do not run them on this data folder. If one is running, the restore stops before changing anything
("in use by another program").

### Unfinished restore

If WorkHub reports that it found restore files it cannot finish safely, it has not opened, created or changed any
database. **Do not delete anything.** Use **Open the Restore folder**: each `Data\Restore\<operation>\` folder holds
`journal.json` (what happened), `previous\` (your data from before the restore), possibly `restored\`, `asfound\` and
`candidate.db` (the copy of the backup). Your data from before the restore is in `previous\`; a safety backup or
preserved copy may also be in `Backups\PreRestore\`. To recover by hand, close every WorkHub window, follow the manual
steps below using the files from `previous\` (move them back into `Data\` together), and then move the whole operation
folder out of `Data\Restore\` (for example into `Backups\Recovery-<date>\`) so WorkHub no longer sees it as unfinished.

### Recovering from a backup (manual, advanced)

**Restore…** (above) is the supported way. If you nevertheless go back to a backup by hand, follow these steps exactly.
Each step is yours; nothing finishes an interrupted manual step for you.

What the next start checks: WorkHub opens `Data\workhub.db`, runs SQLite's quick integrity check and reads the schema
version. It refuses (and leaves unchanged) a file that cannot be opened, fails that check, has a newer version, or is a
SQLite file at version 0; it upgrades an older version after making a pre-migration backup. It does **not** check that
a current-version file has WorkHub's schema — a foreign or altered file at the current version would be used. It treats
an empty file as an interrupted first start and replaces it, and if `workhub.db` is **missing** it creates a new
database with only the initial Systems. Opening the database also makes SQLite apply any `workhub.db-journal` or
`workhub.db-wal` lying next to it — even one that belongs to a different database. Hence:

1. While WorkHub is running: **Settings → Backups**, select the backup, click **Validate**. Continue only if it shows
   **Fully validated** and its version is *Current* or *Older*. Never use a backup that is only *Quick-checked*, *Not
   standalone*, *Structure differs*, *Not a WorkHub database*, *Newer WorkHub version* or damaged.
2. Close **every** WorkHub window that uses this data folder; check that no `WorkHub.exe` is still running.
3. Create a folder outside `Data\` for your current data (for example `Backups\Recovery-<date>\`). **Move** — do not
   copy — `Data\workhub.db` together with every `Data\workhub.db-journal`, `workhub.db-wal` and `workhub.db-shm` that
   exists into it. These files belong together: never separate, edit or delete them.
4. Check that `Data\` now contains no `workhub.db*` file.
5. Copy the chosen backup into `Data\` under a temporary name, for example `workhub.db.copying`, and check that the copy
   finished and has the same size as the backup.
6. Rename `workhub.db.copying` to `workhub.db`.
7. Start WorkHub. An older backup is upgraded (with its own pre-migration backup). Settings are not affected.

If something goes wrong:

| Situation | What to do |
| --- | --- |
| Step 3 was interrupted (some files moved, some not) | Do not start WorkHub. Move the moved files back so the database and its `-journal`/`-wal`/`-shm` files are together in `Data\` again, then start over. |
| The copy in step 5 was interrupted | `workhub.db` does not exist yet. Do **not** start WorkHub (it would create a new, nearly empty database). Delete `workhub.db.copying` and repeat step 5. |
| WorkHub was started while `workhub.db` was missing | It created a new database. Close WorkHub, move that new `workhub.db` and its `-journal`/`-wal`/`-shm` files aside, and repeat steps 5–6. Your recovery folder is unaffected. |
| The restored database is refused at startup | It is left unchanged. Close WorkHub, move it aside, and choose another backup or undo the recovery. |
| Undo the whole recovery | Close WorkHub, move `Data\workhub.db*` aside, and move all files from your recovery folder back into `Data\` together. |
