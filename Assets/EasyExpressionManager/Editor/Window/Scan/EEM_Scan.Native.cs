// ═════════════════════════════════════════════════════════════════════════════
// Easy Expression Manager — native VRC menu scanning
// ═════════════════════════════════════════════════════════════════════════════

using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEditor;
using VRC.SDK3.Avatars.Components;
using VRC.SDK3.Avatars.ScriptableObjects;

public partial class EASYExpressionManager
{

    // A submenu used from two places shows in both, like in game. onPath only
    // holds the current branch, so cycles stop but reuse doesn't.
    void BuildVRCMenu(ExpressionNode parent, VRCExpressionsMenu menu, HashSet<VRCExpressionsMenu> onPath)
    {
        if (menu == null || !onPath.Add(menu)) return;
        visitedMenus.Add(menu);

        var controls = menu.controls;
        string keyPrefix = "vrc:" + parent.sourceKey + ":" + menu.GetInstanceID() + ":";
        for (int i = 0; i < controls.Count; i++)
        {
            var c = controls[i];
            if (c == null) continue;
            if (!TakeScanRow()) break;
            var node = new ExpressionNode
            {
                rawName = c.name ?? "",
                type = NodeTypeOf(c),
                sourceMenu = menu, sourceControl = c, parent = parent, icon = c.icon,
                sourceControlCount = controls.Count,
                sourceKey = keyPrefix + i
            };
            if (c.type == VRCExpressionsMenu.Control.ControlType.SubMenu && c.subMenu != null)
                BuildVRCMenu(node, c.subMenu, onPath);
            parent.children.Add(node);
        }
        onPath.Remove(menu);
    }

    // Reused submenus multiply: 15 small menus can expand to 50,000 rows and
    // freeze the editor. Past the cap the tree is incomplete, so edits are refused.
    const int MAX_SCAN_ROWS = 10000;
    int scanRowsLeft = MAX_SCAN_ROWS;
    bool scanTruncated;

    bool TakeScanRow()
    {
        if (scanRowsLeft <= 0) { scanTruncated = true; return false; }
        scanRowsLeft--;
        return true;
    }

}
