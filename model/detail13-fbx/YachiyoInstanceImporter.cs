// 八千代市モデル detail13: GNインスタンス配置CSVをUnityへ取り込むサンプル
// 使い方:
// 1. *-templates.fbx をUnityへ入れ、テンプレート名ごとのPrefabを作る
// 2. 空のGameObjectにこのスクリプトを付け、templates に (名前, Prefab) を登録
// 3. csvAsset に *-instances.csv を入れ、右クリックメニュー「配置を生成」を実行
// 座標変換: Blender (x=東, y=北, z=上) -> Unity (x, z, y)。回転は rot_z の符号反転をY回転へ。
// ※最初に1本だけ置いて向きを確認し、合わなければ flipYawSign を切り替えてください。
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class YachiyoInstanceImporter : MonoBehaviour
{
    [Serializable]
    public class TemplateEntry
    {
        public string templateName;
        public GameObject prefab;
    }

    public TextAsset csvAsset;
    public List<TemplateEntry> templates = new List<TemplateEntry>();
    public bool flipYawSign = true;
    public bool groupByCollectionPath = true;

    [ContextMenu("配置を生成")]
    public void Generate()
    {
        if (csvAsset == null)
        {
            Debug.LogError("csvAsset が未設定です");
            return;
        }
        var prefabOf = new Dictionary<string, GameObject>();
        foreach (var t in templates)
        {
            if (t.prefab != null) prefabOf[t.templateName] = t.prefab;
        }
        var folderOf = new Dictionary<string, Transform>();
        string[] lines = csvAsset.text.Split('\n');
        int placed = 0, skipped = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0) continue;
            string[] f = line.Split(',');
            // parent_object,collection_path,template,pos_x,pos_y,pos_z,rot_x,rot_y,rot_z,scale_x,scale_y,scale_z
            if (f.Length < 12 || !prefabOf.TryGetValue(f[2], out GameObject prefab))
            {
                skipped++;
                continue;
            }
            float P(int idx) => float.Parse(f[idx], CultureInfo.InvariantCulture);
            Vector3 pos = new Vector3(P(3), P(5), P(4));            // (x, z, y)
            float yaw = flipYawSign ? -P(8) : P(8);
            Quaternion rot = Quaternion.Euler(P(6), yaw, P(7));
            Vector3 scale = new Vector3(P(9), P(11), P(10));        // (sx, sz, sy)

            Transform parent = transform;
            if (groupByCollectionPath && f[1].Length > 0)
            {
                if (!folderOf.TryGetValue(f[1], out parent))
                {
                    string[] parts = f[1].Split('/');
                    Transform cur = transform;
                    string key = "";
                    foreach (string part in parts)
                    {
                        key = key.Length == 0 ? part : key + "/" + part;
                        if (!folderOf.TryGetValue(key, out Transform next))
                        {
                            var go = new GameObject(part);
                            go.transform.SetParent(cur, false);
                            next = go.transform;
                            folderOf[key] = next;
                        }
                        cur = next;
                    }
                    parent = cur;
                    folderOf[f[1]] = parent;
                }
            }
            GameObject inst = Instantiate(prefab, parent);
            inst.transform.localPosition = pos;
            inst.transform.localRotation = rot;
            inst.transform.localScale = scale;
            placed++;
        }
        Debug.Log($"配置完了: {placed} 個 / スキップ {skipped} 個");
    }
}
