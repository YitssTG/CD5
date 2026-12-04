using UnityEngine;
using UnityEditor;
using CyberDefense.UI;

public static class ValidateAll8Views
{
    [MenuItem("CyberDefense/V7.5.3/Validar ocho vistas")]
    public static void MenuRun() { Debug.Log("[V7.5.3] " + Run()); }

    public static string Run()
    {
        var catalog = MinigameArtCatalog.Load();
        if (catalog == null) return "FAIL: MinigameArtCatalog null";
        if (catalog.panelTechA == null || catalog.cardSlate == null ||
            catalog.texScanCyan == null || catalog.iconChip == null)
            return "FAIL: SharedUI key sprites missing";
        if (catalog.stPortStart == null || catalog.stPortGoal == null ||
            catalog.stSignalHeads == null || catalog.stSignalHeads.Length < 6 ||
            catalog.stSparks == null || catalog.stSparks.Length < 4)
            return "FAIL: SignalTrace key sprites missing";
        if (catalog.nrPortGray == null || catalog.nrPortDotCyan == null ||
            catalog.nrLockGreen == null || catalog.nrRippleGreen == null)
            return "FAIL: NetworkRouting key sprites missing";
        if (catalog.crTiles == null || catalog.crTiles.Length != 49 ||
            catalog.crOpenEndRed == null || catalog.crFrameRed == null)
            return "FAIL: CircuitRepair key sprites missing";
        for (int i = 0; i < catalog.crTiles.Length; i++)
            if (catalog.crTiles[i] == null) return "FAIL: CircuitRepair tile " + i + " missing";

        var root = new GameObject("TempMinigameValidationRoot", typeof(RectTransform), typeof(Canvas));
        try
        {
            var st = new GameObject("ST", typeof(RectTransform)).AddComponent<SignalTraceView>();
            st.transform.SetParent(root.transform, false);
            st.Build();

            var nr = new GameObject("NR", typeof(RectTransform)).AddComponent<NetworkRoutingView>();
            nr.transform.SetParent(root.transform, false);
            nr.Build();

            var cr = new GameObject("CR", typeof(RectTransform)).AddComponent<CircuitRepairView>();
            cr.transform.SetParent(root.transform, false);
            cr.Build();

            var bf = new GameObject("BF", typeof(RectTransform)).AddComponent<BruteForceView>();
            bf.transform.SetParent(root.transform, false);
            bf.Build(() => { });

            var sql = new GameObject("SQL", typeof(RectTransform)).AddComponent<SqlDiagnosisView>();
            sql.transform.SetParent(root.transform, false);
            sql.Build(() => { });

            var ph = new GameObject("PH", typeof(RectTransform)).AddComponent<PhishingInspectionView>();
            ph.transform.SetParent(root.transform, false);
            ph.Build();

            var ip = new GameObject("IP", typeof(RectTransform)).AddComponent<IpTrackerView>();
            ip.transform.SetParent(root.transform, false);
            ip.Build();

            var mem = new GameObject("MEM", typeof(RectTransform)).AddComponent<PhishingMemoryView>();
            mem.transform.SetParent(root.transform, false);
            mem.Build(() => { });

            return "8_VIEWS_OK; catalog=OK";
        }
        finally
        {
            Object.DestroyImmediate(root);
        }
    }
}
