# WorkHub Phase 30 proposal: roadmap status after Phase 29, and a scope for Phase 30

Status: **proposal, Revision 1 — awaiting review.** Nothing is implemented. Every decision in §7 (P30-Q1…Q8) is **pending**.
Baseline: `main` = `74266fa04d9e647388e7ad9f54d0f50e93c1b646` (Phase 29 merged by fast-forward). Branch: `codex/phase-30-roadmap`,
created from that commit. Use the tracked .NET 10 solution; real profiles stay out of scope; no test run, tag or release in this step.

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
- The earlier proposals, reports and kits kept outside the repository (the local Codex documents folder, here `outputs\` and
  `work\`), read for the exact case lists of §2.2: the Phase 14 verification addendum (`WorkHub_Phase14_Verification_Addendum.md`),
  the Phase 15, 17, 18, 19, 21 implementation reports, the Phase 16, 17, 18, 19, 20, 21, 22, 23 proposals, the Settings toolbar fix
  report and its kit README, and `work\phase16-release-gui-verify\RESULTS-PHASE16-RELEASE-GUI.md`.
- `docs/phase-28-baseline-triage.md` §1: every checkpoint from `e3cd895` (Phase 14) to `9ddbafc` (Phase 24) was built and run on this
  host in Phase 28, so the environment block that left Phases 14–23 unverified (Smart App Control refusing fresh builds) no longer
  stops builds, suites or GUI runs here (Phases 25–29 also ran suites and GUI on this host).

## 2. What the code at `74266fa` does

### 2.1 Implemented and verified (by their own acceptance)

| Item | Code | Verification |
| --- | --- | --- |
| Projects with this tag (Phase 24) | `TaggedProjectModels.cs`, Manage tags list + Show in Workspace | target group 51/51 Debug and Release; GUI GT24-1–4 PASS (Phase 25 proposal §0) |
| Workspace tree drag and drop, empty-space click (Phase 25) | `WorkspaceAreaViewModel.DragDrop.cs`, `WorkspaceTreeHitTest.cs` | Phase 25 GUI evidence |
| Operation messages hide after 5 s (Phase 26) | `BannerAutoDismiss.cs` | Phase 26 evidence |
| Per-button toolbar visibility (Phase 27) | `WorkspaceToolbarButtons.cs` | GT27-1–10, TB-M4 |
| Phase 28 fixes (B20, TD-VM2, Q4, Delete Apply list lock); full suite made a real gate | `WorkspaceAreaViewModel`, `ManageTagsViewModel` | Phase 28 step 2 report (2,960 / 0 / 6 at `92eee32`) |
| **Content drag and drop within one Project (Phase 29) — completed scope** | `ProjectContentViewModel.DragDrop.cs`; `MainWindow.xaml(.cs)` `Content_DragOver` / `Content_Drop` / `BreadcrumbDropTarget` | §0: target group 223/223, full suites 2,998 / 0 / 6 at `33f802f`; GT29-4–6 at `33f802f`, GT29-1–3 at `74266fa` |

### 2.2 Code present, separate acceptance still pending

The full suite at `33f802f` (2,998 / 0 / 6, both configurations) contains the automated tests of these phases, and Phase 28 fixed the
stale tests and defects found in Phases 17–22. That **supports** them at a later source but is **not** their acceptance: each phase's
record names its own criteria, mostly GUI cases never run because the host refused fresh builds at the time.

| Phase (checkpoint) | Recorded criteria still open | Last record | Kit / driver state |
| --- | --- | --- | --- |
| **14** Project-Trash permanent delete + PreDelete (`e3cd895`) | PreDelete targeted tests; full Release; full Debug; GUI **a** Shift+Del in the Project Trash list, **b** multi-selection / closure / totals / Restore single-selection / Cancel / one purge, **c** archived Project and Project under an archived Folder, **d** ancestor Folder trashed from a second window, **e** note draft with a second window, **f** window-only images (long names, indentation, Cancel / Confirm) | addendum: **NOT VERIFIED** (stopped at preflight) | `work\phase14-fix2\gui\helpers.ps1`, `seed.ps1` — written for an older UI and snapshot; must be re-based on the current UI |
| **15** Copy / Move between Projects (`2b8d3c4`) | full Release; GUI **G1–G7**; **S10** at 32 MiB; the 32 MiB Release measurement; lock-hold time (D-15.6) | G1–G7 **PASS on the pre-commit 64 MiB build** (report §8.5); after the 32 MiB change: S10, measurement, full suites **pending** (report §8.9) | `work\phase15-kit-2b8d3c4` bound to the old snapshot; G1–G7 driver from §8.5; measurement = opt-in `CrossProjectMeasurementTests.Measure_32MiBPayload_CopyThenMove` (`WORKHUB_FEASIBILITY=1`) |
| **16** window state, Owner Favorites (`dc7169a`) | full Release; GUI **W1–W10** (W11 optional, mixed DPI). W2 needs a second monitor placed to the **left** | `RESULTS-PHASE16-RELEASE-GUI.md`: no suitable machine, **pending** | `work\phase16-kit-dc7169a(-r2)` bound to the old snapshot |
| **17** Project tags, schema v10 (`7aecdab`) incl. **P3** | full suites; GUI **G1–G9** (G7: restore synthetic v8, v9 and v10 backups); **P3** search timing at the feasibility scale with 20 tags per project | report: partly tested (301/307 targeted Release), **NOT VERIFIED** | `work\phase17-kit-7aecdab`; **no P3 test exists**: the feasibility tests (`WorkspaceSearchFeasibilityTests`) seed no tags; v8 / v9 backups must be produced from older builds |
| **18** opt-in note autosave (`34670c1`) | full suites; GUI **N1–N9**; the D8 timing record (record only, not a pass criterion) | report: **NOT VERIFIED** (all runs blocked) | `work\phase18-kit-be041556` bound to the old snapshot |
| **19** Bulk Archive (`9438101`) | acceptance; full suites; GUI **G1–G9** | report: **NOT VERIFIED** | `work\phase19-kit-e9e4fa58(-r2)` |
| **20** Bulk Unarchive (`ecfe105`) | full suites; GUI **GU1–GU10** | pending (Phase 21–24 proposals §1) | `work\phase20-kit-6dd7c1c7` |
| **D10** Settings toolbar fix (`0fe1158`) | the Settings test groups of the kit (`expected\settings-ui.txt`, `expected\settings-group.txt`), Debug and Release | report §7: kit **stopped before build**, no TRX | `WorkHub_SettingsFix_TestKit_b1965a7e` bound to snapshot `b1965a7e…` (pre-commit) |
| **21** tag rename / merge (`7e4ac51` + `c1e92c2`) | the Phase 21 tests incl. TE7 / TE8 / TE8b and R1–R4; GUI **GT1–GT6** | report §8: **pending** | no kit; cases in the Phase 21 proposal |
| **22** tag delete everywhere (`dcc657f`, `2f166e3`, `e4d86a7`) | TD / TD-VM / TD-C tests; GUI **GD1–GD8** (GD7 optional, only with a test-only fault switch) | **pending** | no kit; cases in the Phase 22 proposal §4 |
| **23** close / refresh parity (`c3d9f04`) | TP1–TP8, TP-R14, TP-C1–C3; GUI **GP1, GP2, GP3-D, GP3-R** | **pending** (compile check only) | no kit; cases in the Phase 23 proposal §4 |

GUI cases still open: 6 + 7 + 10 (+1 optional) + 9 + 9 + 9 + 10 + 6 + 8 + 4 = **78** (+1 optional), plus P3, the 32 MiB
measurement and the Phase 15 lock-hold record.

Superseded contracts (a later approved phase changed the behaviour; the old expectation cannot pass on the current code by design):
- **GD8's Rename control** (Phase 22: X closes the dialog during a held Rename) — replaced by **GP3-R** (Phase 23: the dialog stays
  open). The Phase 23 proposal already keeps GD8's Rename control as "Phase 22 evidence only" at `e4d86a7`.
- **Phase 15's 64 MiB bound** — replaced by 32 MiB (D-15.6); G1–G7 are not near either bound.
- Test expectations updated in Phase 28 step 2 (stale tests of Phases 17–22, each with its citation).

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
| **V** | **Verification of the pending acceptance of Phases 14–23, D10, P3** | indirect but broad: closes the oldest open records, makes the shipped behaviour of ten phases evidenced, and moves Workspace permanent-delete conditions 1–2 | none (test profiles, no product change) | large: 78 GUI cases, P3, measurements, kits to re-base | high; the host now runs builds, suites and real-mouse GUI (Phases 25–29) |
| F1 | Manual ordering of the tree (C5a) | low–medium | low–medium (writes the existing `SortOrder`) | medium–large: every `WorkspaceNodeOrder` user must choose an order (Phase 28 §3.1) | medium |
| F2 | Tags on folders / content (C6) | medium | medium: schema v11, search, Copy / Move between Projects | large | medium |
| F3 | Content drag between Projects / onto the tree | low–medium (Copy / Move to project exists with its preview and confirmation) | medium: cross-project moves need the Phase 15 preview, limits and confirmation, which a drop has none of | medium–large | medium |
| F4 | Workspace permanent delete (C4) | medium | **high, irreversible** | large (v11 to lift the guards) | **blocked** (§4) |
| F5 | Rich text (C7), Password Manager (C8), Favorites ordering (C5b) | varies | medium–high | large | low–medium |

**Why V now.** Phase 29 completed the last interaction gap that was cheap and low-risk. The remaining feature candidates either need
a schema change (F2, C5b), change ordering everywhere (F1), duplicate a confirmed flow without its safeguards (F3) or are blocked
(F4). Meanwhile ten phases of shipped code carry "pending" records only because the host could not run them; that block is gone
(§1). Phase 14 and 15 are the most data-sensitive (permanent deletion, cross-project moves) and are two of the four conditions for
F4. P29-Q2 (b) already named this as the Phase 30 option.

## 4. Workspace permanent delete: the four recorded conditions, re-checked at `74266fa`

| # | Condition (Phase 28 Revision 2 §4.1) | Evidence now | Status | What would close it |
| --- | --- | --- | --- | --- |
| 1 | Phase 14 verified: PreDelete targeted tests, full Release, full Debug, GUI a–f | full suites at `33f802f` contain the Phase 14 tests (supporting, later source); targeted run and GUI a–f not done | **Open** | V step A: Phase 14 targeted group + full suites at the Phase 30 SHA, GUI a–f PASS (§5.3) |
| 2 | Phase 15 verified: full Release, GUI G1–G7; S10 and the 32 MiB Release measurement | G1–G7 passed only on the pre-commit 64 MiB build; S10 at 32 MiB, measurement, full suites at the committed bound not recorded as Phase 15 evidence | **Open** | V step A: G1–G7 at the Phase 30 SHA, S10 by name in both configurations, opt-in 32 MiB measurement in Release |
| 3 | Reviewed design note + probe plan for the delete guards on `winsqlite3` and on the SQLite of Microsoft.Data.Sqlite | not written; guards unchanged (§2.3) | **Open** | a design note and probe plan, reviewed (not in V; see P30-Q7) |
| 4 | Decisions on PreDelete retention (incl. a disk-space warning) and v11 numbering | PreDelete copies never removed automatically (`README.md:577`); v9 / v10 in no published release (tags `v1.0.0`, `v1.1.0`, `v1.2.0-rc.1`) | **Open** | product decisions (not in V) |

Supplementary evidence also still missing (Phase 28 §4.2): approval to change the `README.md:187` rule; the complete list of
dependent tables with a no-orphan test; rules for nested archived / trashed states and other windows; a restore drill from a
PreDelete copy for a deleted subtree. **Recommendation: not Phase 30.** V would close conditions 1 and 2 at most.

## 5. Proposed scope: Phase 30 = V, verification of the pending acceptance backlog

### 5.1 Rules

- **One SHA under test.** All runs use the Phase 30 source SHA: `74266fa` plus documentation-only commits on the phase branch (so the
  product binaries equal those of `74266fa`; the report states the SHA of the build and checks that the branch diff since `74266fa`
  touches only `docs/` and, if P30-Q4 (b) is chosen, the test project). Release and Debug from a clean worktree; hashes of
  `WorkHub.exe` / `WorkHub.dll` recorded.
- **What a PASS means.** A case passes when its recorded expected result holds on the current code. It is reported as
  "verified at `<SHA>`"; the original checkpoint's own record stays as it was ("not verified at `e3cd895`" etc.). Historical
  snapshots are not rebuilt for acceptance (P30-Q2).
- **Superseded contracts** (§2.2) are verified against the current contract and listed as superseded, never as failed.
- **Full suites support, they do not replace.** Full Debug and Release at the Phase 30 SHA are baseline evidence. A phase whose
  criteria name a full suite gets it from that run; its GUI and targeted criteria still need their own results.
- **No product change.** A FAIL is recorded with its log and a minimal reproduction and stops nothing else; fixes are decided at the
  review stop (P30-Q5). Test-only additions only as approved under P30-Q4.
- **Test profiles only** under `C:\WorkHubTest11\roots\`, launched with the worktree's `tools\dev\Start-WorkHubIsolated.ps1`; exe path
  and `--data-root` checked before any input; fixtures through WorkHub's own dialogs or the phase's documented synthetic setup;
  real mouse / keyboard (`SendInput`) where the case is about input; state read through UIA and read-only SQLite; PrintWindow
  images of WorkHub windows only.

### 5.2 Structure: two steps with a review stop

**Step A — baseline and the data-sensitive phases** (Phase 14, 15, D10, P3), then a report and a **review stop**:

| Item | Run | Closes |
| --- | --- | --- |
| A0 baseline | full Debug and full Release at the Phase 30 SHA, one run each; skipped list compared by name with `33f802f` (6); a B16 timeout is re-run once with both TRX kept (P30-Q6) | baseline for every phase; the "full suite" criteria of 14, 15 and later phases |
| A1 Phase 14 | targeted group (Phase 14 store, schema / restore / crash, view model, UI contract tests incl. `PreDeleteRestoreTests`) Debug and Release; GUI a–f | Phase 14; condition 1 |
| A2 Phase 15 | targeted Phase 15 group incl. **S10** (exact 33,554,432 / +1) by name, Debug and Release; opt-in `Measure_32MiBPayload_CopyThenMove` and `Measure_10000Rows_CopyThenMove` in Release with `WORKHUB_FEASIBILITY=1` (lock-hold time recorded); GUI G1–G7 | Phase 15; condition 2 |
| A3 D10 | the Settings test names of `expected\settings-ui.txt` and `expected\settings-group.txt`, Debug and Release, each name found and passed | D10 |
| A4 P3 | search timing at the feasibility scale with 20 tags per project, both SQLite builds if the case requires it (P30-Q4) | P3 |

**Step B — GUI acceptance of Phases 16–23**, after approval of step A's report:

| Item | Cases | Notes |
| --- | --- | --- |
| B1 Phase 16 | W1–W10 (+W11 optional) | W2 / W11 need a second monitor on the left / mixed DPI; if the host lacks it, **PENDING (host)** with the reason |
| B2 Phase 17 | G1–G9 | G7 needs synthetic v8 / v9 / v10 backups made from older builds (`git archive` of a v8 / v9 checkpoint into scratch, its own isolated launcher) |
| B3 Phase 18 | N1–N9; D8 timing record (record only) | N1 writes `ui.notes.autosave` in the test profile's settings only |
| B4 Phase 19 | G1–G9 | — |
| B5 Phase 20 | GU1–GU10 | GU10 uses a large batch (e.g. 200 Projects) |
| B6 Phase 21 | GT1–GT6 | — |
| B7 Phase 22 | GD1–GD8 | GD8's Rename control superseded by GP3-R; GD7 only if a test-only fault switch exists (none expected → covered by TD-VM9–11, reported N/A) |
| B8 Phase 23 | GP1, GP2, GP3-D, GP3-R | write held with `BEGIN EXCLUSIVE` / `IMMEDIATE` on a separate connection, below the 30 s busy timeout |

The targeted test groups of 16–23 are taken from the A0 full-suite TRX by name (each phase's test classes listed in the report).

### 5.3 Missing kits and preparation (part of the phase, reported before the runs)

- **Drivers re-based on the current UI** for every phase: the old kits (`work\phase14-fix2\gui`, `phase15/16/17/18/19/20` kits,
  the Settings kit) verify old snapshot hashes and would refuse the current source by design; their case texts and seeds are reused,
  their hash checks are not. Phase 21–23 have no kit; drivers are written from the proposals' case tables.
- **Fixtures:** per phase, on a new test profile; two-window cases use two processes on one test root (as GT29-4).
- **P3:** no test seeds tags at the feasibility scale (P30-Q4).
- **Phase 17 G7 backups:** v8 and v9 databases produced from older checkpoints in scratch (never from a real profile).
- **Evidence folders:** `C:\WorkHubTest11\evidence\p30-<step>-<sha>\`, kept outside the repository; only summaries go into the
  report document committed on the phase branch.

### 5.4 Out of scope

F1–F5 (§3), Workspace permanent delete and its conditions 3–4, any product, schema, migration, settings key, package or version
change, release work, the .NET 8 legacy variant, real profiles. Product fixes for a FAIL unless approved under P30-Q5.

### 5.5 Data and Settings impact

None in the product. Test profiles get their own `settings.json` writes (Phase 16 window state, Phase 18 autosave, Phase 27 button
choices where a case needs them). If P30-Q4 (b) is chosen, one opt-in test is added to the test project (skipped unless
`WORKHUB_FEASIBILITY=1`), so the default suite count and skipped list change by exactly that name.

### 5.6 Regressions to keep

- Full suites at the Phase 30 SHA: 2,998 passed / 0 failed / 6 skipped per configuration (the `33f802f` result; `74266fa` adds
  TG29-C6, so 2,999 expected), skipped names unchanged.
- Phase 24–29 evidence stays tied to its SHAs; nothing in Phase 30 re-labels it.
- No change to B16's fixture, bound or assertions.

## 6. Acceptance tests (design level)

- **VT-1 identity:** the report names the build SHA, shows that the branch diff since `74266fa` is documentation (or the approved test
  file) only, and lists exe / dll hashes per configuration.
- **VT-2 baseline:** full Debug and Release TRX at that SHA; totals; skipped list compared by name; any failure listed by name with its
  re-run result under P30-Q6.
- **VT-3 case table:** every case of §5.2 appears once with **PASS / FAIL / PENDING / SUPERSEDED / N/A**, its evidence (log line,
  UIA reading, SQLite snapshot, window image) and, for PENDING, the concrete reason (e.g. "no left-hand monitor"). No case is
  silently dropped.
- **VT-4 profile safety:** for every launch, exe path and `--data-root` from `Win32_Process` recorded before the first input; no
  path under `%LOCALAPPDATA%\WorkHub`.
- **VT-5 data checks:** each data-changing case records the database state before and after (read-only connection) and asserts the
  case's expected rows; Phase 14 cases also record the PreDelete copy (file, size, integrity check).
- **VT-6 measurements:** the 32 MiB / 10,000-row measurements and P3 report host, configuration, SQLite build and numbers against the
  recorded budgets.
- **VT-7 review stop:** step B starts only after step A's report is approved; the step A report lists the conditions 1–2 status.
- **VT-8 FAIL handling:** each FAIL has a minimal reproduction on a test profile; no product code changes without an approval
  recorded in the phase document.

## 7. Decisions (all pending review)

- **P30-Q1 scope:** (a) V, verification backlog in steps A and B with a review stop (recommended); (b) V step A only (Phase 14, 15,
  D10, P3), step B left for a later phase; (c) F1 tree manual ordering; (d) F2 tags on content (schema v11).
- **P30-Q2 SHA rule:** (a) verify at the Phase 30 SHA and record "verified at `<SHA>`" beside the untouched checkpoint records
  (recommended); (b) rebuild each checkpoint (`e3cd895` … `c3d9f04`) and verify there (exact historical acceptance, many more builds,
  and superseded behaviour would have to be tested on old code).
- **P30-Q3 Phase 15 G1–G7:** (a) re-run at the Phase 30 SHA (recommended); (b) accept the §8.5 PASS on the pre-commit 64 MiB build
  together with S10 and the measurement at 32 MiB.
- **P30-Q4 P3:** (a) a scratch measurement harness outside the repository (no code change); (b) one opt-in feasibility test with tags
  in the test project (test-only commit, skipped by default) (recommended: repeatable); (c) leave P3 pending.
- **P30-Q5 a FAIL:** (a) record it, finish the step, propose fixes at the review stop (recommended); (b) fix in Phase 30 after
  approval, with a regression shown failing before and passing after.
- **P30-Q6 B16 in A0:** (a) one re-run on timeout, both TRX kept, as in Phase 29 (recommended); (b) no re-run, report as is.
- **P30-Q7 Workspace permanent delete:** (a) stays deferred; V reports conditions 1–2 only (recommended); (b) add the condition 3
  design note and probe plan as a documentation item of Phase 30.
- **P30-Q8 hardware-bound cases (W2, W11):** (a) PENDING (host) with the reason if no left-hand second monitor / mixed DPI is
  available (recommended); (b) move them to an optional list that does not block Phase 16's acceptance.

## 8. Not changed by this proposal

No source, test, schema, settings, package or version change. No build, test run, GUI run, probe, tag or release.
