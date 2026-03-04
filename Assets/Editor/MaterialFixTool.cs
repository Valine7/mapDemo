using UnityEditor;
using UnityEngine;

public class MaterialFixTool : EditorWindow
{
    [MenuItem("Tools/修复选中模型的材质")]
    private static void FixSelectedModelsMaterials()
    {
        // 获取所有选中的对象
        foreach (var obj in Selection.objects)
        {
            ModelSearchAndRemapMaterials(obj);
        }

        Debug.Log("材质修复完成！");
    }

    [MenuItem("Tools/材质修复工具窗口")]
    private static void ShowWindow()
    {
        var window = GetWindow<MaterialFixTool>
            ();
        window.titleContent = new GUIContent("材质修复工具");
        window.Show();
    }

    private void OnGUI()
    {
        GUILayout.Label("FBX材质修复工具", EditorStyles.boldLabel);
        GUILayout.Space(10);

        if (GUILayout.Button("修复选中模型的材质"))
        {
            FixSelectedModelsMaterials();
        }

        GUILayout.Space(10);
        GUILayout.Label("选中Project中的FBX文件后点击按钮");
    }

    private static void ModelSearchAndRemapMaterials(UnityEngine.Object obj)
    {
        string path = AssetDatabase.GetAssetPath(obj);
        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;

        if (importer != null)
        {
            // 设置材质导入方式
            importer.materialLocation = ModelImporterMaterialLocation.External;
            importer.materialName = ModelImporterMaterialName.BasedOnTextureName;
            importer.materialSearch = ModelImporterMaterialSearch.RecursiveUp;

            // 执行重新映射
            importer.SearchAndRemapMaterials(
                ModelImporterMaterialName.BasedOnTextureName,
                ModelImporterMaterialSearch.RecursiveUp
            );

            importer.SaveAndReimport();
            Debug.Log($"已修复: {path}");
        }
    }
}