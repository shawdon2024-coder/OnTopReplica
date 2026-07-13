# OnTopReplica Main Control Neocom Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make the OnTopReplica main controller a borderless, self-drawn Neocom-style EVE window with a monochrome command rail, a single primary monitor action, and native-equivalent drag/resize behavior.

**Architecture:** MainForm owns workspace composition, command events, monitor-count refresh, and borderless window hit testing. EveControlPanelControls provides focused self-drawn title, navigation-button, glyph, primary-command, and frame controls. The existing platform tray and side-panel flows stay unchanged.

**Tech Stack:** C# 7-era Windows Forms, .NET Framework 4.7, WindowsFormsAero, Visual Studio 2022 MSBuild.

---

### Task 1: Establish the Neocom UI contract

**Files:**
- Create: `tests/MainControlPanelContract.ps1`

- [ ] **Step 1: Write the failing contract check**

Assert that the main form uses `FormBorderStyle.None`, disables full-client glass, preserves `WS_THICKFRAME`, declares borderless resize handling, and composes `EveTitleBar`, `EveNavigationButton`, `EvePrimaryCommand`, and `EveFramePanel` controls.

- [ ] **Step 2: Run the check and verify the expected failure**

Run: `powershell -ExecutionPolicy Bypass -File tests/MainControlPanelContract.ps1`

Expected: failure because the current controller still composes three `EveActionButton` rows and has no Neocom navigation rail.

### Task 2: Add isolated Neocom controls

**Files:**
- Create: `src/OnTopReplica/EveControlPanelControls.cs`
- Modify: `src/OnTopReplica/OnTopReplica.csproj`

- [ ] **Step 1: Replace boxed action controls**

Implement `EveNavigationButton`, `EvePrimaryCommand`, and an `EveGlyph` enum. Draw monochrome monitor, settings, exit, and hide glyphs with GDI primitives; draw dim, hover, active, and pressed states without colored resource bitmaps. Keep these controls free of application business logic.

- [ ] **Step 2: Keep the legacy project registration correct**

Confirm `EveControlPanelControls.cs` remains in the explicit `Compile` item list in `OnTopReplica.csproj`.

### Task 3: Compose the Neocom controller

**Files:**
- Modify: `src/OnTopReplica/MainForm.cs`
- Modify: `src/OnTopReplica/MainForm.Designer.cs`
- Modify: `src/OnTopReplica/Native/HT.cs`
- Modify: `src/OnTopReplica/FullscreenFormManager.cs`

- [ ] **Step 1: Replace the three action rows with a command rail and workspace**

Use a 42px navigation rail and an unframed content workspace. Wire monitor creation to the active rail item and primary command; wire settings and exit to their existing methods. Attach tooltips to every icon-only rail control.

- [ ] **Step 2: Add monitor-status refresh**

Show the count of tracked monitor windows in the workspace and refresh it when a monitor form is created or closed. Preserve the existing list ownership and close behavior.

- [ ] **Step 3: Preserve movement and resizing**

Keep title-bar left drag through `WM_NCLBUTTONDOWN` with `HT.CAPTION`. Retain the top-level `WM_NCHITTEST` path, `WS_THICKFRAME`, and message-coordinate calculation while preserving click-through behavior.

- [ ] **Step 4: Preserve the non-glass controller surface**

Keep `Padding.Empty` in MainForm startup and when the legacy fullscreen manager restores the main form.

### Task 4: Verify and document

**Files:**
- Modify: `tests/MainControlPanelContract.ps1`
- Modify: `HANDOFF.md`
- Modify: `Docs/superpowers/specs/2026-07-10-ontopreplica-recall-change-record.md`

- [ ] **Step 1: Run the contract check until it passes**

Run: `powershell -ExecutionPolicy Bypass -File tests/MainControlPanelContract.ps1`

Expected: pass for all borderless Neocom surface requirements.

- [ ] **Step 2: Build both configurations**

Run: `MSBuild.exe src/OnTopReplica.sln /t:Restore,Build /p:Configuration=Debug /p:Platform='Any CPU' /v:minimal`

Run: `MSBuild.exe src/OnTopReplica.sln /t:Build /p:Configuration=Release /p:Platform='Any CPU' /v:minimal`

Expected: both builds succeed; only the known unsupported `Installer.vdproj` warning may remain.

- [ ] **Step 3: Perform manual acceptance**

Start `src/OnTopReplica/bin/Release/OnTopReplica.exe`, confirm the compact title, monochrome rail icons, tooltips, primary monitor command, active/inactive hierarchy, title drag, real-mouse edge/corner resize, hide-to-tray, settings, and explicit exit.

- [ ] **Step 4: Update handoff records before commit**

Record cause, source files, validation commands, manual test result, and residual risks in HANDOFF.md and the existing change record.
