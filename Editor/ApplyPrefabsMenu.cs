using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Vtcong.EditorTools
{
    public static class ApplyPrefabsMenu
    {
        [MenuItem("GameObject/Apply Prefabs", false, 0)]
        [MenuItem("MyTool/Apply Prefabs %#z")]
        public static void ApplyPrefabs()
        {
            var roots = new List<GameObject>();
            foreach (var gameObject in Selection.gameObjects)
            {
                var root = PrefabUtility.GetNearestPrefabInstanceRoot(gameObject);
                if (root == null)
                {
                    Debug.LogWarning($"[Apply Prefabs] '{gameObject.name}' không phải prefab instance, bỏ qua.", gameObject);
                    continue;
                }

                if (!roots.Contains(root)) roots.Add(root);
            }

            foreach (var root in roots)
            {
                var path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(root);
                PrefabUtility.SaveAsPrefabAssetAndConnect(root, path, InteractionMode.UserAction);
                Debug.Log($"[Apply Prefabs] Đã apply '{root.name}' -> {path}", root);
            }
        }
    }
}
