# WorkHub Phase 30 proposal: roadmap status after Phase 29, and a scope for Phase 30

Status: **proposal, Revision 2 — awaiting review.** Nothing is implemented. Every decision in §7 (P30-Q1…Q8) is **pending**.
Baseline: `main` = `74266fa04d9e647388e7ad9f54d0f50e93c1b646` (Phase 29 merged by fast-forward). Branch: `codex/phase-30-roadmap`,
created from that commit (Revision 1 = `b1ef817`). Use the tracked .NET 10 solution; real profiles stay out of scope; no harness,
build, test run, probe, WorkHub launch, tag or release in this step.

### Revision 1 → Revision 2

| Area | Revision 1 (`b1ef817`) | Revision 2 |
| --- | --- | --- |
| Phase 14 history (§2.2, §4) | "full suites at `33f802f` support"; the Phase 14 Release record was not stated | The recorded **full Release 2,040 passed / 0 failed / 4 skipped**, incl. the **15** new regressions (15/15 Release), on the final source named in the addendum (HEAD `cc3b8da` + 37 working-tree files); full Debug and GUI a–f of that record **pending**; the record is kept as it is |
| Phase 15 history (§2.2, §4) | "G1–G7 passed on the pre-commit 64 MiB build" | Same, and separated from what that build did **not** cover: S10, the measurement and the full suites **at 32 MiB** (report §8.9); the 64 MiB-era full suites (report §8.4) recorded as history |
| Recording rule (§5.1, §4, VT-7) | "verified at `<SHA>`" | Under Q2 (a) / Q3 (a) a phase is "verified at `<SHA>`" only once **all** its criteria hold at that SHA; historical runs keep their results and status; Workspace permanent-delete conditions 1–2 change **only after** step A's evidence is reviewed |
| P3 (§5.4) | one line, "both SQLite builds if the case requires it" | Specified: both engines are required (Phase 17 §8); fixture with 20 tags per Project at the feasibility scale, queries, recorded budgets, configuration, engine identification, results per engine; Q4 options compared by what each can measure; one engine only → that engine's result, P3 pending for the other |
| Expected lists (§5.3) | "targeted groups taken from the A0 TRX by name" | An **expected-case list** per item (full test name, parameter variant, configuration) written **before** the runs; TRX reconciliation reports missing, skipped and renamed-after-Phase-28 cases; the D10 kit lists (17 and 138 results) checked on their own; a test counts only after its exact name and variant are matched |
| GUI case classes (§2.2, §5.2, VT-3) | 78 (+1 optional) in one count | Mandatory, conditional, optional, record-only and superseded cases separated; **W2 mandatory** (may end `PENDING (host)`), **W11 optional**, **GD7 conditional** (needs a test-only fault switch), **GD8 Delete part mandatory**, only GD8's Rename control superseded by GP3-R; Phase 17 **C1** added, Phase 17 **G9** record-only per Phase 17 §8; counts recomputed (§2.2) |
| Build identity (§5.1, VT-1) | binaries "equal those of `74266fa`" | No byte-equality claim (the version metadata carries the source SHA, e.g. `1.1.0+74266fa…`): the product source diff from `74266fa` is shown empty, and the source SHA, configuration and SHA-256 of the `WorkHub.exe` / `WorkHub.dll` that actually ran are recorded |
| Skipped list (§5.6, VT-2) | "count changes by exactly that name" | Under Q4 (b) or (d) the exact name of the one opt-in P3 test allowed into the default skipped list is fixed in advance; the other skipped names are compared one by one; the P3 run has its own TRX; expected counts per Q4 option (§5.6) |
| §0, §3, decisions | — | §0 unchanged (B16 timeout of the first Debug run kept; O2 cause unknown); P30-Q4 gains option (d); P30-Q8 (b) no longer makes W2 optional (W2 stays mandatory); every decision still **pending** |

## 0. Phase 29 milestone and evidence carried over

Phase 29 closed at `74266fa` (`git merge --ff-only` of `codex/phase-29-roadmap` onto `adaf133`, pushed as `adaf133..74266fa`).
Commits reviewed (`git show --check` clean for each): `8b9b57f` (proposal Revision 1), `cfd2bef` (Revision 2), `1260c02` (R2a),
`2aa087b` (R2b), `5f6eb18` (implementation), `1e4e84d` (review fixes), `33f802f` (CD-16 expected order), `74266fa` (breadcrumb text
drop target). Total diff `adaf133..74266fa`: 9 files — `docs/phase-29-proposal.md`, `README.md`, `MainWindow.xaml`,
`MainWindow.xaml.cs`, `ProjectContentViewModel.cs`, `ProjectContentViewModel.DragDrop.cs`, `Phase29ContractTests.cs`,
`GatedProjectContentStore.cs`, `ProjectContentDragDropTests.cs`. No TRX, log, GUI script, database, profile, build output or version
change is in the history; the local `Directory.Build.props` diff (1.1.0 → 1.2.0) stays uncommitted.

Summary of the reports in `C:\WorkHubTest11\evidence\p29-verify-33f802f\` and `C:\WorkHubTest11\evidence\p29-verify-74266fa\`
(Windows, test data and test profiles only):

| SHA | Evidence | Result |
| --- | --- | --- |
| `1e4e84d` | Phase 29 target group, Debug and Release | **221/223** each; both CD-16 variants failed on the expected row order (fixed in `33f802f`, which changes only that assertion) |
| `33f802f` | Target group, Debug and Release | **223/223** each |
| `33f802f` | Full Debug, first run (kept as recorded) | **2,997 passed / 1 failed / 6 skipped**: B16 timed out at its 60 s limit (64.3 s) |
| `33f802f` | Full Debug re-run; full Release | **2,998 / 0 / 6** each; the skipped list equals the Phase 28 baseline by name |
| `33f802f` | GUI GT29-1–6 (Release, real mouse) | GT29-1, 3, 4, 5, 6 **PASS**; **GT29-2 FAIL** (a drop on the breadcrumb's text was refused) |
| `74266fa` | Fix: the breadcrumb target is the crumb button under the pointer (text and padding alike); TG29-C6 | related group, Debug: **39/39** incl. TG29-C6 |
| `74266fa` | GUI GT29-1–3 (Release, test profile `C:\WorkHubTest11\roots\p29-gui-74266fa`) | **PASS** all three; GT29-2 dropped directly on the text "P" and `GN` moved to the root |
| `74266fa` | Full suites; GT29-4–6 | **not re-run** at this SHA (their results stand at `33f802f`) |

**O2** did not occur in any Phase 29 run; its cause is still unknown. Phase 14–23, D10 (the Settings toolbar fix) and P3 stay
tracked separately (§2.2). Known margin: B16 in the full Debug suite runs close to its 60 s bound (Phase 28 report §7; 64.3 s once
here).

## 1. Sources

- `README.md` at `74266fa`: `:433–435` "Not available yet: permanent delete of projects or folders of the Workspace, tags on folders
  or content, rich text, dragging content between projects or onto the Workspace tree … and manual ordering (including of
  Favorites)"; `:187` Workspace Projects and Folders are never permanently deleted; `:540` the vault file is not created until
  Password Manager setup (later phase); `:577` PreDelete copies are never removed automatically.
- `docs/phase-28-proposal.md` Revision 2: candidates C1–C8, the four recorded conditions for Workspace permanent delete (§4.1), the
  tree / Favorites ordering split (§3.1–3.2).
- `docs/phase-29-proposal.md`: §2.2 (pending acceptance list), §4 (conditions re-checked), §7 **P29-Q1 (a)** content drag and drop,
  **P29-Q2 (a)** the verification backlog stays tracked separately for Phase 29, with option (b) "schedule D2 as Phase 30".
- Records kept outside the repository (the local Codex documents folder: `outputs\` for proposals and reports, `work\` for kits and
  evidence), read for §2.2 and §5:
  - `WorkHub_Phase14_Verification_Addendum.md` (§1 source identity, §3 results, §5 commit readiness) and
    `WorkHub_Phase14_Implementation_Report.md` §11.2–§11.3 (regressions, full suites on the final source);
  - `WorkHub_Phase15_Implementation_Report.md` §8.4 (full suites, 64 MiB era), §8.5 (G1–G7), §8.9 (32 MiB change, tests blocked);
  - `WorkHub_Phase16_Proposal.md` (W1–W11) and `work\phase16-release-gui-verify\RESULTS-PHASE16-RELEASE-GUI.md`;
  - `WorkHub_Phase17_Proposal.md` §6 (G1–G9, C1, P1–P3), §8 (verification rule) and `WorkHub_Phase17_Implementation_Report.md` §1;
    `work\phase17-probes\PROBE-REPORT.md` (P1a–P1l, P2: 227/227 on both engines, DDL probes before implementation);
  - the Phase 18, 19, 21 implementation reports; the Phase 18, 19, 20, 21, 22, 23 proposals (their GUI case tables);
  - `WorkHub_Settings_Toolbar_Fix_Report.md` and the kit `work\settings-kit-b1965a7e-…\settings-kit-b1965a7e\kit\expected\`
    (`settings-ui.txt`, `settings-group.txt`).
- `tests/WorkHub.Tests/Workspace/WorkspaceSearchFeasibilityTests.cs` and `CrossProjectMeasurementTests.cs` at `74266fa` (opt-in
  measurements, `WORKHUB_FEASIBILITY=1`), `src/WorkHub.Infrastructure/Persistence/SqliteWorkspaceSearchStore.cs` (search path).
- `docs/phase-28-baseline-triage.md` §1: every checkpoint from `e3cd895` (Phase 14) to `9ddbafc` (Phase 24) was built and run on this
  host in Phase 28, and Phases 25–29 ran suites and real-mouse GUI here, so the block that left Phases 14–23 unverified (Smart App
  Control refusing fresh builds) no longer stops builds, suites or GUI runs on this host.

## 2. What the code at `74266fa` does

### 2.1 Implemented and verified (by their own acceptance)

| Item | Code | Verification |
| --- | --- | --- |
| Projects with this tag (Phase 24) | `TaggedProjectModels.cs`, Manage tags list + Show in Workspace | target group 51/51 Debug and Release; GUI GT24-1–4 PASS (Phase 25 proposal, baseline section) |
| Workspace tree drag and drop, empty-space click (Phase 25) | `WorkspaceAreaViewModel.DragDrop.cs`, `WorkspaceTreeHitTest.cs` | Phase 25 GUI evidence |
| Operation messages hide after 5 s (Phase 26) | `BannerAutoDismiss.cs` | Phase 26 evidence |
| Per-button toolbar visibility (Phase 27) | `WorkspaceToolbarButtons.cs` | GT27-1–10, TB-M4 |
| Phase 28 fixes (B20, TD-VM2, Q4, Delete Apply list lock); full suite made a real gate | `WorkspaceAreaViewModel`, `ManageTagsViewModel` | Phase 28 step 2 report (2,960 / 0 / 6 at `92eee32`) |
| **Content drag and drop within one Project (Phase 29) — completed scope** | `ProjectContentViewModel.DragDrop.cs`; `MainWindow.xaml(.cs)` `Content_DragOver` / `Content_Drop` / `BreadcrumbDropTarget` | §0: target group 223/223, full suites 2,998 / 0 / 6 at `33f802f`; GT29-4–6 at `33f802f`, GT29-1–3 at `74266fa` |

### 2.2 Code present, separate acceptance still pending

The full suite at `33f802f` (2,998 / 0 / 6, both configurations) contains the automated tests of these phases, and Phase 28 fixed the
stale tests and defects found in Phases 17–22. That **supports** them at a later source; it is **not** their acceptance. Each phase's
record names its own criteria, and the historical runs below keep their results and status whatever Phase 30 finds.

**Historical records (kept as they are):**

| Phase | What the record shows | What it does not cover |
| --- | --- | --- |
| **14** Project-Trash permanent delete + PreDelete | On the **final source named in the addendum** — HEAD `cc3b8da08edf98579e25b43ba3ebc260a3652e2a` plus 37 working-tree files matching `work\phase14-fix2\final\worktree-hashes-final.txt` — **full Release 2,044 total: 2,040 passed / 0 failed / 4 skipped** (the 4 opt-in feasibility measurements), including the **15 new regressions** (8 `ProjectTrashCountOrderingTests` + 7 purge cancel / boundary cases; 15/15 on Release) (implementation report §11.2–11.3; addendum §5). That source was later committed as checkpoint `e3cd895`; their identity is not re-checked here | **Full Debug** (the only run was 368 passed / 1,662 failed, every failure the Smart App Control load refusal, no product assertion) and **GUI a–f**: both **PENDING** (addendum §3: "NOT VERIFIED") |
| **15** Copy / Move between Projects | **GUI G1–G7 PASS** on the pre-commit build with the **64 MiB** bound (report §8.5, root `p15-gui-3`); full suites on that 64 MiB source: Debug 2,135 / 0 / 6, Release 2,134 / **1** / 6 (the failure a Phase 14 view-model test, 15/15 in 5 isolated reruns; report §8.4); S10 at 67,108,864 bytes 5/5 | Everything **at the committed 32 MiB bound** (D-15.6, report §8.9): S10 at 33,554,432 / +1 bytes, the 32 MiB Release measurement, the lock-hold time, and the full suites were blocked and are **PENDING**; G1–G7 were not re-run on the 32 MiB build |
| **16** window state, Owner Favorites | full Release and W1–W11 not run ("no suitable machine") | all |
| **17** Project tags (v10) incl. **P3** | probes P1a–P1l and P2: 227/227 on both engines (before implementation); one targeted Release run 301/307 | full suites, G1–G9, C1, **P3** |
| **18** note autosave | builds only | full suites, N1–N9, D8 record |
| **19** Bulk Archive | builds only | acceptance, full suites, G1–G9 |
| **20** Bulk Unarchive | — | full suites, GU1–GU10 |
| **D10** Settings toolbar fix | kit prepared, stopped before build | the kit's test steps |
| **21 / 22 / 23** tag rename–merge / delete / close–refresh | compile checks only | tests and GUI (below) |

**Open criteria per phase and case class.** *Mandatory*: needed for acceptance (a hardware-bound mandatory case may end
`PENDING (host)`, which leaves the phase unaccepted). *Conditional*: run only if its precondition exists, otherwise `N/A` with the
reason. *Optional*: recorded if run, never blocks. *Record-only*: a measurement or note the phase asked for, not a pass criterion.
*Superseded*: the expected result was replaced by a later approved phase; verified against the current contract under its new id.

| Phase (checkpoint) | Automated criteria | GUI / technical — mandatory | Conditional / optional / record-only | Superseded | Kit / driver state |
| --- | --- | --- | --- | --- | --- |
| **14** (`e3cd895`) | PreDelete targeted group incl. the 15 regressions, Debug and Release; full Debug; full Release | **a** Shift+Del in the Project Trash list; **b** multi-selection, closure, totals, Restore single-selection, Cancel, one purge; **c** archived Project / Project under an archived Folder; **d** ancestor Folder trashed from a second window; **e** note draft with a second window; **f** window-only images (long names, indentation, Cancel / Confirm) — **6** | — | — | `work\phase14-fix2\gui\helpers.ps1`, `seed.ps1`: case logic reusable, written for an older UI and snapshot |
| **15** (`2b8d3c4`) | targeted Phase 15 group incl. **S10** at 33,554,432 / +1, Debug and Release; full Release; 32 MiB Release measurement (`Measure_32MiBPayload_CopyThenMove`) with the lock-hold time | **G1–G7** — **7** | 10,000-row measurement (`Measure_10000Rows_CopyThenMove`): record-only | 64 MiB bound → 32 MiB (S10's old size) | `work\phase15-kit-2b8d3c4` bound to the old snapshot; G1–G7 driver from report §8.5 |
| **16** (`dc7169a`) | full Release | **W1–W10** — **10** (W2 needs a second monitor to the **left**: may end `PENDING (host)`) | **W11** optional (mixed DPI) | — | `work\phase16-kit-dc7169a(-r2)` bound to the old snapshot |
| **17** (`7aecdab`) | M / S / R / T / Q / V / X groups, Debug and Release; **P3** on both engines (§5.4) | **G1–G8**; **C1** (older build `dc7169a` refuses a copy of the G7 test root at v10, files byte-identical) — **9** | **G9** record-only ("G9 noted", Phase 17 §8) | — | `work\phase17-kit-7aecdab`; G7 needs synthetic v8 / v9 / v10 backups; **no P3 test exists** |
| **18** (`34670c1`) | full suites (autosave tests named in the report) | **N1–N9** — **9** | D8 timing record: record-only | — | `work\phase18-kit-be041556` |
| **19** (`9438101`) | acceptance groups, full suites | **G1–G9** — **9** | — | — | `work\phase19-kit-e9e4fa58(-r2)` |
| **20** (`ecfe105`) | full suites | **GU1–GU10** — **10** | — | — | `work\phase20-kit-6dd7c1c7` |
| **D10** (`0fe1158`) | kit lists: `SettingsDialogUiSaveTests` (11 methods, **17** results) and namespace `WorkHub.Tests.Settings` (100 methods, **138** results, incl. the 17), Debug and Release (§5.3) | — | — | — | kit bound to snapshot `b1965a7e…` (pre-commit) |
| **21** (`7e4ac51` + `c1e92c2`) | Phase 21 tests incl. TE7 / TE8 / TE8b, R1–R4 | **GT1–GT6** — **6** | — | — | no kit; Phase 21 proposal |
| **22** (`dcc657f`, `2f166e3`, `e4d86a7`) | TD / TD-VM / TD-C | **GD1–GD6** and **GD8 (Delete part)** — **7** | **GD7** conditional: only with a test-only fault switch in the build; otherwise `N/A`, refresh failures covered by TD-VM9–11 | **GD8 Rename control** → **GP3-R** | no kit; Phase 22 proposal §4 |
| **23** (`c3d9f04`) | TP1–TP8, TP-R14, TP-C1–C3 | **GP1, GP2, GP3-D, GP3-R** — **4** | — | — | no kit; Phase 23 proposal §4 |

**Counts.** Mandatory GUI / technical items: 6 + 7 + 10 + 9 + 9 + 9 + 10 + 6 + 7 + 4 = **77** (76 GUI cases + Phase 17 C1).
Conditional: 1 (GD7). Optional: 1 (W11). Record-only: 3 (Phase 17 G9, Phase 18 D8 timing, Phase 15 10,000-row measurement).
Superseded: 1 (GD8 Rename control, verified as GP3-R, already counted in Phase 23). Measurements that are criteria: P3 (two engines),
the 32 MiB measurement with lock-hold time. Revision 1's "78 (+1 optional)" counted GD7 and GD8 as two mandatory cases, omitted C1
and counted G9 as mandatory; it is replaced by this table.

Other superseded expectations: the stale tests of Phases 17–22 updated in Phase 28 step 2 (each with its citation); their current
names are reconciled in §5.3.

### 2.3 Not implemented

| Item | Evidence at `74266fa` |
| --- | --- |
| Content drag **between** Projects or onto the Workspace tree | README `:434`; Phase 29 limits the drag session to one `ProjectContentViewModel` and refuses other windows and the tree |
| Manual ordering of the tree (C5a) | `WorkspaceNodes.SortOrder` written as `0` on insert (`SqliteWorkspaceStore.cs:1302`), never read for ordering; nodes sort by `WorkspaceNodeOrder` (`WorkspaceRules.cs:182`) |
| Manual ordering of Favorites (C5b) | no Favorites-only order value (Phase 28 §3.2) |
| Tags on folders or content (C6) | `ProjectTags` references `Projects (NodeId)` only (`V010_ProjectTags.cs:37`) |
| Rich text notes (C7) | plain text, `MaxContentLength` 100,000 (`ProjectNoteModels.cs:118`) |
| Workspace permanent delete (C4) | rule `README.md:187`; guards `TR_WorkspaceNodes_DeleteOnlyEmptyFolder`, `TR_Projects_NoDelete` (`V007_WorkspaceProjectTrash.cs:94`, `:102`) and the V009 / V010 guards (§4) |
| Password Manager (C8) | `WorkHubPaths.VaultFile` defined (`WorkHubPaths.cs:76`), never created |

## 3. Candidates for Phase 30

| # | Candidate | User value | Data risk | Size | Testability |
| --- | --- | --- | --- | --- | --- |
| **V** | **Verification of the pending acceptance of Phases 14–23, D10, P3** | indirect but broad: closes the oldest open records, gives evidence for the shipped behaviour of ten phases, can close Workspace permanent-delete conditions 1–2 | none (test profiles, no product change) | large: 77 mandatory items, P3 on two engines, measurements, drivers to re-base | high; the host now runs builds, suites and real-mouse GUI (Phases 25–29) |
| F1 | Manual ordering of the tree (C5a) | low–medium | low–medium (writes the existing `SortOrder`) | medium–large: every `WorkspaceNodeOrder` user must choose an order (Phase 28 §3.1) | medium |
| F2 | Tags on folders / content (C6) | medium | medium: schema v11, search, Copy / Move between Projects | large | medium |
| F3 | Content drag between Projects / onto the tree | low–medium (Copy / Move to project exists with its preview and confirmation) | medium: cross-project moves need the Phase 15 preview, limits and confirmation, which a drop has none of | medium–large | medium |
| F4 | Workspace permanent delete (C4) | medium | **high, irreversible** | large (v11 to lift the guards) | **blocked** (§4) |
| F5 | Rich text (C7), Password Manager (C8), Favorites ordering (C5b) | varies | medium–high | large | low–medium |

**Why V now.** Phase 29 completed the last interaction gap that was cheap and low-risk. The remaining feature candidates need a
schema change (F2, C5b), change ordering everywhere (F1), repeat a confirmed flow without its safeguards (F3) or are blocked (F4).
Ten phases of shipped code carry "pending" records only because the host could not run them, and that block is gone (§1). Phases 14
and 15 are the most data-sensitive (permanent deletion, cross-project moves) and are two of the four conditions for F4. P29-Q2 (b)
already named this as the Phase 30 option.

## 4. Workspace permanent delete: the four recorded conditions, re-checked at `74266fa`

| # | Condition (Phase 28 Revision 2 §4.1) | Evidence now | Status | What would close it |
| --- | --- | --- | --- | --- |
| 1 | Phase 14 verified: PreDelete targeted tests, full Release, full Debug, GUI a–f | historical: full Release 2,040 / 0 / 4 with the 15 regressions on the addendum's final source; full Debug and GUI a–f never run. Supporting only: full suites at `33f802f` contain the Phase 14 tests | **Open** | step A1 at the Phase 30 SHA: the expected Phase 14 list (§5.3) passed in Debug and Release, full Debug and full Release from A0, GUI a–f PASS; then the step A report is reviewed |
| 2 | Phase 15 verified: full Release, GUI G1–G7; S10 and the 32 MiB Release measurement | historical: G1–G7 PASS on the 64 MiB build; nothing recorded at the committed 32 MiB bound | **Open** | step A2 at the Phase 30 SHA: G1–G7 PASS (Q3 (a)) or the §8.5 PASS accepted (Q3 (b)); S10 at 33,554,432 / +1 by name in Debug and Release; full Release from A0; the 32 MiB measurement with lock-hold time; then review |
| 3 | Reviewed design note + probe plan for the delete guards on `winsqlite3` and on the SQLite of Microsoft.Data.Sqlite | not written; guards unchanged (§2.3) | **Open** | a reviewed design note and probe plan (not in V; P30-Q7) |
| 4 | Decisions on PreDelete retention (incl. a disk-space warning) and v11 numbering | PreDelete copies never removed automatically (`README.md:577`); v9 / v10 in no published release (tags `v1.0.0`, `v1.1.0`, `v1.2.0-rc.1`) | **Open** | product decisions (not in V) |

**Update rule.** Conditions 1 and 2 stay **Open** in this document until step A's report shows every criterion of the condition met
at the Phase 30 SHA **and** that report has been reviewed (VT-7). The update then says "met at `<SHA>`" and keeps the historical rows
above unchanged. A partial step A (for example GUI d still pending) leaves the condition open and lists what is missing.

Supplementary evidence also still missing (Phase 28 §4.2): approval to change the `README.md:187` rule; the complete list of
dependent tables with a no-orphan test; rules for nested archived / trashed states and other windows; a restore drill from a
PreDelete copy for a deleted subtree. **Recommendation: not Phase 30.** V can close conditions 1 and 2 at most.

## 5. Proposed scope: Phase 30 = V, verification of the pending acceptance backlog

### 5.1 Rules

- **Build identity.** All runs use one Phase 30 source SHA: `74266fa` plus commits on the phase branch that change no product code.
  The report shows `git diff --stat 74266fa <SHA> -- src/` empty and lists any `tests/` change (allowed only as approved under
  P30-Q4 (b) / (d)) and `docs/` changes. Release and Debug are built from a clean worktree at `<SHA>`. For every run the report records
  the source SHA, the configuration and the **SHA-256 of the `WorkHub.exe` and `WorkHub.dll` that actually ran** (for GUI: the path
  from `Win32_Process.ExecutablePath`, hashed; for suites: the test output's copies). Binaries are **not** required to equal the bytes
  built at `74266fa`: the version metadata carries the source SHA (`1.1.0+<sha>`), so a docs-only commit changes the bytes.
- **What "verified" means.** Under P30-Q2 (a) and Q3 (a), a phase is recorded as **"verified at `<SHA>`"** only after **every**
  mandatory criterion of its row in §2.2 holds at that SHA (automated lists matched by name and passed, measurements within budget,
  mandatory GUI / technical items PASS). A case result alone is "PASS at `<SHA>`". Historical runs keep their results and status;
  nothing re-labels them.
- **Superseded contracts** are verified against the current contract and listed as SUPERSEDED with the replacing id, never as FAIL.
- **Full suites support, they do not replace.** Full Debug and Release at the Phase 30 SHA are baseline evidence. A phase whose
  criteria name a full suite gets it from that run. A test inside the full-suite totals counts for a phase only after its exact name
  and parameter variant are matched against the phase's expected list (§5.3).
- **No product change.** A FAIL is recorded with its log and a minimal reproduction and stops nothing else; fixes are decided at the
  review stop (P30-Q5). Test-only additions only as approved under P30-Q4.
- **Test profiles only** under `C:\WorkHubTest11\roots\`, launched with the worktree's `tools\dev\Start-WorkHubIsolated.ps1`; exe path
  and `--data-root` checked before any input; fixtures through WorkHub's own dialogs or the phase's documented synthetic setup; real
  mouse / keyboard (`SendInput`) where the case is about input; state through UIA and read-only SQLite; PrintWindow images of WorkHub
  windows only.

### 5.2 Structure: two steps with a review stop

**Step A — baseline and the data-sensitive phases**, then a report and a **review stop**:

| Item | Run | Closes (only after review) |
| --- | --- | --- |
| A0 baseline | full Debug and full Release at the Phase 30 SHA, one run each; skipped names compared one by one (§5.6); a B16 timeout re-run once with both TRX kept (P30-Q6) | baseline; the "full suite" criteria of every phase |
| A1 Phase 14 | expected list (§5.3), Debug and Release; GUI a–f | Phase 14; condition 1 |
| A2 Phase 15 | expected list incl. S10 at 33,554,432 / +1, Debug and Release; `Measure_32MiBPayload_CopyThenMove` (criterion, with lock-hold time) and `Measure_10000Rows_CopyThenMove` (record) in Release, `WORKHUB_FEASIBILITY=1`, own TRX; GUI G1–G7 (Q3) | Phase 15; condition 2 |
| A3 D10 | the kit's 17 and 138 results matched by name and variant in the A0 TRX, Debug and Release (§5.3) | D10 |
| A4 P3 | §5.4, per engine | P3 (per engine) |

**Step B — GUI acceptance of Phases 16–23**, after approval of step A's report: B1 Phase 16 (W1–W10, W11 optional), B2 Phase 17
(G1–G8, C1, G9 record), B3 Phase 18 (N1–N9, D8 record), B4 Phase 19 (G1–G9), B5 Phase 20 (GU1–GU10), B6 Phase 21 (GT1–GT6), B7 Phase 22
(GD1–GD6, GD8 Delete part, GD7 conditional), B8 Phase 23 (GP1, GP2, GP3-D, GP3-R); plus each phase's expected automated list
reconciled against the A0 TRX (§5.3). Notes: W2 needs a left-hand second monitor; G7 and C1 need older builds (`git archive` of a v8 /
v9 checkpoint and of `dc7169a` into scratch, each with its own isolated launcher); GP1 / GP2 hold the write with `BEGIN EXCLUSIVE` on a
separate connection below the 30 s busy timeout.

### 5.3 Expected-case lists (written before any run)

- **Lists first.** Before A0 runs, the step A report's appendix holds an expected list for A1, A2 and A3; before step B, one for each
  of Phases 16–23. Each entry: the **fully qualified test name**, the **parameter variant** as the TRX shows it (`[InlineData]` /
  `[MemberData]` arguments) or "none", the **configurations** to check (Debug, Release, or both), and the source of the entry (the
  phase report section, kit file or proposal table).
- **Sources of the lists.** A1: the Phase 14 groups of implementation report §11 (store, schema / restore / crash, view model, UI
  contract and search, incl. `PreDeleteRestoreTests` and the 15 regressions). A2: the Phase 15 groups of report §8 incl. S10 and the
  measurement tests. A3: `settings-ui.txt` (`SettingsDialogUiSaveTests`, 11 methods / 17 results) and `settings-group.txt` (namespace
  `WorkHub.Tests.Settings`, 100 methods / 138 results at snapshot `b1965a7e`). B: the test classes each phase report or proposal names.
- **Reconciliation against the TRX.** Each entry ends as **matched-passed**, **matched-failed**, **skipped** (with the skip reason),
  **missing** (no result of that name and variant), or **renamed** (the old name is absent and a result with a new name exists; the
  rename is traced to its commit, for example a Phase 28 step 2 update, and the new name is used only with that citation). Results
  of the phase's classes that are **not** on the list are reported as **extra** (for example Settings tests added in Phase 27).
- **D10 separately.** The kit's lists were written for the pre-commit snapshot `b1965a7e` and were "never observed in a real run";
  the reconciliation of those 17 / 138 results is its own table, with missing or renamed entries explained against `0fe1158` and the
  later Settings changes.
- **Rule.** Totals never stand in for names: a phase's automated criterion is met only when every list entry is matched-passed in each
  required configuration (or an approved superseded / renamed mapping exists).

### 5.4 P3 — search timing with tags on two SQLite engines

**Requirement.** Phase 17 §6 defines P3 as "search timing at the feasibility fixture scale (300 projects … 5,000 notes) plus 20 tags
on each project", within the existing budgets of `WorkspaceSearchFeasibilityTests`; Phase 17 §8 requires P1–P3 "recorded for both
SQLite builds": the System32 **`winsqlite3`** and the SQLite bundled with **Microsoft.Data.Sqlite** (via SQLitePCLRaw `e_sqlite3`).
P1 / P2 were recorded on both (227/227); P3 never ran.

**Fixture** (synthetic, a temporary root; the same database file serves both engines in turn):
- the feasibility seed of `WorkspaceSearchFeasibilityTests.Performance`: 300 Projects, 500 project folders, 2,000 links, 5,000 notes
  of 20,000 characters each (100,000,000 note characters), in the **Japanese / full-width** vocabulary (the budgeted variant) and
  in the ASCII vocabulary (reported only, as today);
- plus **20 tags on each Project** (6,000 `ProjectTags` rows) inserted through the store's rules (well-formed names within the 40-character limit, unique `NameKey` per Project), drawn from a fixed vocabulary that includes the query words below so tag matches
  occur, and with per-Project variation so the tag masks differ.

**Queries** (each: one warm-up, then 5 timed runs, as `Performance`): the existing Japanese cases (no match `zzzneedle`, broad `会議`,
title + content, title, project names, width-folded `abc`, half-width kana `カタカナ`) **plus** tag cases: a word that matches only tags,
a word that matches tags and content, and a two-word query whose words match different tags of one Project (the Phase 17 R2b §4.4 OR
of tag masks).

**Budgets as recorded** (no new budget): Japanese / full-width cases **max ≤ 2 s** per query over the 5 runs (`Performance`'s
assertion, from the Phase 6 P2 gate); ASCII cases reported without a bound. Result count and `Truncated` recorded per query (limit 200).

**Configuration and engine identification** (recorded per engine): Release build of the harness or test; host, OS build, .NET SDK;
`SELECT sqlite_version();`, `PRAGMA compile_options;` (hashed and kept), and the loaded native module path and file version
(`C:\Windows\System32\winsqlite3.dll` vs the `e_sqlite3.dll` beside the test output), so a result cannot be attributed to the wrong
engine.

**Results kept per engine:** seed time; per query median / min / max of the 5 runs; hits and `Truncated`; the budget verdict; and, as a
fidelity check, the set of matching node ids per query compared between the two engines on the same file (must be equal).

**What each engine can run.** The product search (`SqliteWorkspaceSearchStore`) runs only on Microsoft.Data.Sqlite: it opens connections
through `SqliteConnectionFactory`, registers the application function `wh_mask` with `connection.CreateFunction` (`:106`) and reads
`ProjectTags` (`:262`). On `winsqlite3` the same SQL can run only through a separate host that registers an equivalent `wh_mask`
(P/Invoke `sqlite3_create_function_v2`), as the Phase 17 probes did for DDL. That measures the engine on WorkHub's SQL, not the
shipped code path; the report says so.

**P30-Q4 options compared:**

| Option | Microsoft.Data.Sqlite | `winsqlite3` | Repeatable | Repository change |
| --- | --- | --- | --- | --- |
| (a) scratch harness outside the repository | yes (product store referenced from the build) | yes (P/Invoke host) | by re-running the kept script | none |
| (b) one opt-in test in `WorkspaceSearchFeasibilityTests` | yes, the real product path | **no** (the test project has no `winsqlite3` path) | yes, in the suite (`WORKHUB_FEASIBILITY=1`) | one test, skipped by default |
| (c) leave P3 pending | no | no | — | none |
| (d) (b) for Microsoft.Data.Sqlite + the (a) harness for `winsqlite3` | yes, product path | yes, P/Invoke host | partly in the suite | one test |

If the chosen option measures only one engine (for example (b) alone), the report records that engine's result and **P3 stays
PENDING for the other engine**; Phase 17 is not "verified at `<SHA>`" until both are recorded.

### 5.5 Missing kits and preparation (part of the phase, reported before the runs)

- **Drivers re-based on the current UI** for every phase: the old kits verify old snapshot hashes and would refuse the current source
  by design; their case texts and seeds are reused, their hash checks are not. Phases 21–23 have no kit; drivers are written from the
  proposals' case tables.
- **Fixtures:** per phase, on a new test profile; two-window cases use two processes on one test root (as GT29-4).
- **Older builds** for Phase 17 G7 (v8 / v9 backups) and C1 (`dc7169a`), built from `git archive` into scratch, never from a real
  profile.
- **P3:** as chosen under P30-Q4 (§5.4).
- **Evidence folders:** `C:\WorkHubTest11\evidence\p30-<step>-<sha>\`, outside the repository; only summaries go into the step report
  committed on the phase branch.

### 5.6 Skipped list and expected counts

- **Current skipped list** (6 names, equal to the Phase 28 baseline at `33f802f`): `CrossProjectMeasurementTests.Measure_10000Rows_CopyThenMove`,
  `CrossProjectMeasurementTests.Measure_32MiBPayload_CopyThenMove`, `WorkspaceSearchFeasibilityTests.ExclusiveLock_HeldThroughTheDeadline_ProductionBudget`,
  `WorkspaceSearchFeasibilityTests.Performance_Ascii`, `WorkspaceSearchFeasibilityTests.Performance_JapaneseFullWidth`,
  `WorkspaceSearchFeasibilityTests.Performance_Resolve_20LevelsDeep_1000SiblingsPerLevel`.
- **Allowed addition, fixed in advance (only under Q4 (b) or (d)):** exactly one name,
  `WorkHub.Tests.Workspace.WorkspaceSearchFeasibilityTests.Performance_P3_JapaneseFullWidth_20TagsPerProject`, a `[FeasibilityFact]`
  skipped by default. No other name may join the skipped list. The six names above are compared one by one in A0.
- **P3 run:** filtered to that name with `WORKHUB_FEASIBILITY=1`, Release, its own TRX and output log, kept apart from the A0 TRX.
- **Expected default full-suite counts at the Phase 30 SHA** (not yet observed; `74266fa` adds TG29-C6 to the `33f802f` result):

| Q4 option | Total | Passed | Failed | Skipped |
| --- | --- | --- | --- | --- |
| (a) or (c) | 3,005 | 2,999 | 0 | 6 |
| (b) or (d) | 3,006 | 2,999 | 0 | 7 (the 6 + the P3 name) |

A different count is reported with the names that cause it; it is not adjusted to fit.

### 5.7 Out of scope

F1–F5 (§3), Workspace permanent delete and its conditions 3–4, any product, schema, migration, settings key, package or version
change, release work, the .NET 8 legacy variant, real profiles. Product fixes for a FAIL unless approved under P30-Q5.

### 5.8 Data and Settings impact

None in the product. Test profiles get their own `settings.json` writes (Phase 16 window state, Phase 18 autosave, Phase 27 button
choices where a case needs them). Under Q4 (b) / (d) one opt-in test is added to the test project (§5.6).

### 5.9 Regressions to keep

- Full suites at the Phase 30 SHA per §5.6, skipped names unchanged except the one pre-approved P3 name.
- Phase 24–29 evidence stays tied to its SHAs; nothing in Phase 30 re-labels it. Historical Phase 14–23 records stay as they are.
- No change to B16's fixture, bound or assertions.

## 6. Acceptance tests (design level)

- **VT-1 build identity:** for each run the report gives the source SHA, the configuration, `git diff --stat 74266fa <SHA> -- src/`
  (empty) and the list of `tests/` / `docs/` changes, and the SHA-256 of the `WorkHub.exe` and `WorkHub.dll` that actually ran (GUI: the
  `Win32_Process.ExecutablePath` file). No byte-equality with the `74266fa` build is claimed.
- **VT-2 baseline and skipped list:** full Debug and Release TRX at that SHA; totals against §5.6 for the chosen Q4 option; the skipped
  names compared one by one with the six baseline names (plus only the pre-approved P3 name under Q4 (b) / (d)); any failure listed
  by name with its re-run result under P30-Q6; the P3 run's TRX kept separately.
- **VT-3 case table:** every item of §2.2 appears once with its class (mandatory / conditional / optional / record-only / superseded)
  and one status: **PASS / FAIL / PENDING / PENDING (host) / N/A / RECORDED / SUPERSEDED (→ id)**, with evidence (log line, UIA
  reading, SQLite snapshot, window image) and, for PENDING / N/A, the concrete reason. The table's counts equal §2.2 (77 mandatory,
  1 conditional, 1 optional, 3 record-only, 1 superseded); no case is silently dropped. GD8's Delete part is a mandatory row; only
  its Rename control is SUPERSEDED (→ GP3-R).
- **VT-4 profile safety:** for every launch, exe path and `--data-root` from `Win32_Process` recorded before the first input; no path
  under `%LOCALAPPDATA%\WorkHub`.
- **VT-5 data checks:** each data-changing case records the database state before and after (read-only connection) and asserts the
  case's expected rows; Phase 14 cases also record the PreDelete copy (file, size, integrity check).
- **VT-6 measurements:** the 32 MiB measurement (with lock-hold time) and the 10,000-row record report host, configuration and numbers.
  **P3** reports, **per engine**: engine identification (`sqlite_version()`, compile-options hash, module path and version), the
  fixture (counts incl. 6,000 tags), each query's 5 timings, hits, `Truncated`, the 2 s verdict for the Japanese cases, and the
  cross-engine equality of matching ids. An engine without a result is reported PENDING; P3 is complete only with both.
- **VT-7 recording and review stop:** step B starts only after step A's report is approved. A phase is written as "verified at `<SHA>`"
  only when every mandatory criterion of its §2.2 row is met at that SHA; historical results and statuses are quoted unchanged.
  Conditions 1–2 of §4 change only after the reviewed step A report shows every criterion of the condition met.
- **VT-8 expected lists:** every automated criterion has its list (§5.3) written before the run; the reconciliation shows each entry as
  matched-passed / matched-failed / skipped / missing / renamed (with citation), plus extras; the D10 table covers the kit's 17 and
  138 results on its own.
- **VT-9 FAIL handling:** each FAIL has a minimal reproduction on a test profile; no product code changes without an approval recorded
  in the phase document.

## 7. Decisions (all pending review)

- **P30-Q1 scope:** (a) V, verification backlog in steps A and B with a review stop (recommended); (b) V step A only (Phase 14, 15,
  D10, P3), step B left for a later phase; (c) F1 tree manual ordering; (d) F2 tags on content (schema v11).
- **P30-Q2 SHA rule:** (a) verify at the Phase 30 SHA and record "verified at `<SHA>`" (only when every criterion holds there) beside the
  untouched historical records (recommended); (b) rebuild each checkpoint (`e3cd895` … `c3d9f04`) and verify there (exact historical
  acceptance, many more builds; superseded behaviour would be tested on old code).
- **P30-Q3 Phase 15 G1–G7:** (a) re-run at the Phase 30 SHA (recommended); (b) accept the §8.5 PASS on the pre-commit 64 MiB build
  together with S10 and the measurement at 32 MiB.
- **P30-Q4 P3** (§5.4): (a) scratch harness outside the repository, both engines; (b) one opt-in test, Microsoft.Data.Sqlite only (P3
  stays pending for `winsqlite3`); (c) leave P3 pending; (d) (b) plus the (a) harness for `winsqlite3` (recommended: both engines, the
  product path measured in the suite).
- **P30-Q5 a FAIL:** (a) record it, finish the step, propose fixes at the review stop (recommended); (b) fix in Phase 30 after
  approval, with a regression shown failing before and passing after.
- **P30-Q6 B16 in A0:** (a) one re-run on timeout, both TRX kept, as in Phase 29 (recommended); (b) no re-run, report as is.
- **P30-Q7 Workspace permanent delete:** (a) stays deferred; V reports conditions 1–2 only (recommended); (b) add the condition 3
  design note and probe plan as a documentation item of Phase 30.
- **P30-Q8 hardware-bound cases:** W2 stays mandatory either way. (a) W2 ends `PENDING (host)` with the reason if no left-hand
  second monitor exists, which leaves Phase 16 unaccepted until it runs; W11 stays optional (recommended); (b) also look for a
  second host for W2 / W11 within Phase 30.

## 8. Not changed by this proposal

No source, test, schema, settings, package or version change. No harness, build, test run, GUI run, probe, tag or release.
