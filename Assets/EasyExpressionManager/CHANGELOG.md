# Changelog

## 2.3.2

- Objects tagged EditorOnly (stripped from the build) no longer show up in the menu tree.
- Structure export/import now keeps custom icons, Full Controller item icons and virtual-folder icons. Icons missing from the other project are rebuilt from a copy embedded in the export.
- Re-importing the same structure file no longer asks to set icons again.
- Rescans only happen when something that affects the menu changes, instead of on every project change.
- Menus that reuse submenus very deeply no longer freeze the editor; the scan stops at 10,000 rows and editing is blocked with a warning.
- Undoing an edit that copied a shared menu no longer leaves a broken menu asset behind; failed edits remove the copies they made.
- Renaming an avatar keeps its menu copies instead of making new ones.
- Move… works on items that share a name with a sibling.
- Native Move Up/Down now goes through the safe edit path (one Undo step, rolled back on failure).
- Snapshots now capture Full Controller menus.
- Menu names with carriage returns or other control characters survive JSON export.
- Faster tree drawing with fewer allocations per repaint.
- Old 2.0.x installs at Assets/EasyExpressionManager/Editor are removed by VCC on upgrade.

## 2.3.1

- Added native menu moves and sibling ordering without requiring VRCFury.
- Added safer shared-menu edits and native menu capacity checks.
- Improved snapshot validation, reference restoration, and recovery safeguards.
- Improved structure import/export for duplicate items and escaped menu names.
- Fixed operation cancellation, failed mutations, and dissolve snapshot handling.
- Improved VRCFury scanning and protection for unsupported legacy features.
- Kept project Data outside the package and VRCFury optional.

## 2.3.0

- Converted Easy Expression Manager to a VPM-compatible Unity package.
- Added outline-only auto icons with custom outline thickness.
- VRCFury remains optional; native VRChat expression menus work without it.
