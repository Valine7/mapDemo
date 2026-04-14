using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

// 场景物体批量替换材质工具（无需预制体）
public class SceneObjectMaterialReplacer : EditorWindow
{
    // 目标材质（要替换成的材质）
    private Material targetMaterial;
    // 是否替换场景中所有物体（否则只替换选中的）
    private bool replaceAllSceneObjects = false;
    // 可选：只替换名称含关键词的物体（留空则不限制）
    private string objectNameFilter = "";

    // 打开工具窗口
    [MenuItem("Tools/场景物体材质批量替换工具")]
    static void OpenWindow()
    {
        GetWindow<SceneObjectMaterialReplacer>("场景材质替换");
    }

    void OnGUI()
    {
        // 1. 选择目标材质
        targetMaterial = (Material)EditorGUILayout.ObjectField(
            "目标材质",
            targetMaterial,
            typeof(Material),
            false
        );

        // 2. 选择替换范围
        replaceAllSceneObjects = EditorGUILayout.Toggle("替换场景中所有物体", replaceAllSceneObjects);
        if (!replaceAllSceneObjects)
        {
            EditorGUILayout.HelpBox("未勾选「替换所有」时，仅处理Hierarchy中选中的物体", MessageType.Info);
        }
        // 名称筛选（可选）
        objectNameFilter = EditorGUILayout.TextField("物体名称筛选（含关键词）", objectNameFilter);

        // 3. 执行替换按钮
        if (GUILayout.Button("一键替换材质") && targetMaterial != null)
        {
            ReplaceSceneObjectsMaterial();
            EditorUtility.DisplayDialog("成功", "材质替换完成！", "确定");
        }
        else if (targetMaterial == null && GUILayout.Button("一键替换材质"))
        {
            EditorUtility.DisplayDialog("错误", "请先选择目标材质！", "确定");
        }
    }

    // 核心逻辑：替换场景物体的材质
    private void ReplaceSceneObjectsMaterial()
    {
        List<Renderer> renderers = new List<Renderer>();

        // 方式1：替换选中的物体
        if (!replaceAllSceneObjects)
        {
            GameObject[] selectedObjects = Selection.gameObjects;
            if (selectedObjects.Length == 0)
            {
                EditorUtility.DisplayDialog("提示", "未选中任何场景物体！", "确定");
                return;
            }
            // 获取选中物体及其子物体的所有渲染器
            foreach (GameObject obj in selectedObjects)
            {
                obj.GetComponentsInChildren<Renderer>(true, renderers);
            }
        }
        // 方式2：替换场景中所有物体
        else
        {
            // 获取当前激活场景的所有渲染器
            Renderer[] allRenderers = Object.FindObjectsOfType<Renderer>(true);
            renderers.AddRange(allRenderers);
        }

        // 遍历渲染器，替换材质
        int replacedCount = 0;
        foreach (Renderer renderer in renderers)
        {
            // 跳过预制体实例的根物体（避免误改预制体，只改场景内的独立物体）
            if (PrefabUtility.IsPartOfPrefabInstance(renderer.gameObject) &&
                PrefabUtility.GetOutermostPrefabInstanceRoot(renderer.gameObject) == renderer.gameObject)
            {
                continue;
            }

            // 名称筛选：只处理含关键词的物体
            if (!string.IsNullOrEmpty(objectNameFilter) && !renderer.gameObject.name.Contains(objectNameFilter))
            {
                continue;
            }

            // 替换所有材质槽位为目标材质
            Material[] newMaterials = new Material[renderer.materials.Length];
            for (int i = 0; i < newMaterials.Length; i++)
            {
                newMaterials[i] = targetMaterial;
            }
            renderer.materials = newMaterials;
            replacedCount++;

            // 可选：只替换第一个材质槽位（取消下面注释即可）
            // renderer.material = targetMaterial;
        }

        // 提示替换数量
        if (replacedCount == 0)
        {
            EditorUtility.DisplayDialog("提示", "未找到符合条件的物体！", "确定");
        }
    }
}