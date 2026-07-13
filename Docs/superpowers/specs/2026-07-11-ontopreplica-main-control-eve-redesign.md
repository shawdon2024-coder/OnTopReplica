# OnTopReplica Main Control Neocom Design

## Goal

Replace the current boxed control panel with a compact Neocom-inspired main controller. The application name remains OnTopReplica.

## Reference Principles

The visual direction follows EVE UI Modernization principles: dark base tones, a controlled highlight color, inactive controls that are dim rather than merely transparent, monochrome interface icons, and clear active/inactive window states. The result should read as a science-fiction instrument rather than an operating-system dialog.

The reference's blurred scene transparency is not copied literally. Full-client DWM glass previously made Windows Forms text and backgrounds render incorrectly in this application. The controller instead uses opaque dark layers with restrained scan-line and light accents so commands stay readable.

## Layout

- A 28px title strip shows OnTopReplica, a compact status code, a draggable area, and a single hide-to-tray icon.
- A 42px left navigation rail contains self-drawn monochrome icons for monitor creation, settings, and explicit exit. Hover state uses the highlight color; the current monitor command has a short illuminated rail marker.
- The content surface is a single monitor workspace, not three stacked buttons. It shows the monitor heading, the number of active monitor windows, a concise source-selection hint, and one icon-plus-text primary command for creating a monitor.
- Settings and exit remain direct rail commands. Tooltips name all rail icons. Exit stays visually subdued until hovered so it cannot compete with the main operation.

## Visual System

- Base: near-black blue-green background and low-contrast panel divisions.
- Highlight: cyan light used only for the active rail item, primary command, focus, and hover feedback.
- State: inactive items are desaturated and dim; pressed state briefly brightens the control edge instead of mimicking a raised desktop button.
- Borders: use sparse 1px separators and short line segments. Do not wrap every command in a heavy rectangle.
- Icons: draw local monochrome GDI glyphs. Do not reuse the existing colored bitmap icons for this controller.

## Behavior and Boundaries

- Reuse existing monitor creation, settings, tray hiding, exit, single-instance, and side-panel paths.
- Retain the custom title drag and the current borderless resize work. Do not modify MonitorForm or side panels in this pass.
- MainForm owns layout and event wiring. EveControlPanelControls owns glyph rendering, navigation-button states, and reusable frame/title painting.

## Verification

Run the source-level UI contract, build Debug and Release with Visual Studio 2022 MSBuild, then inspect the Release executable manually. Manual acceptance covers title readability, rail tooltips and command mapping, primary monitor selection, hover/press hierarchy, tray hiding, settings, explicit exit, title drag, and real-mouse resizing.
