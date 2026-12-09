using UnityEditor;

// Tells open windows which asset paths were reimported, deleted or moved, so a
// window only rescans when one of the menus it shows actually changed.
class EEMAssetWatcher : AssetPostprocessor
{
    public static event System.Action<string[]> AssetsChanged;

    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        if (AssetsChanged == null) return;
        var all = new string[imported.Length + deleted.Length + moved.Length + movedFrom.Length];
        imported.CopyTo(all, 0);
        deleted.CopyTo(all, imported.Length);
        moved.CopyTo(all, imported.Length + deleted.Length);
        movedFrom.CopyTo(all, imported.Length + deleted.Length + moved.Length);
        AssetsChanged(all);
    }
}
