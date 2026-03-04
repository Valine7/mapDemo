using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class TileTypeSetterWindow : EditorWindow
{
    private List<DeployableTile> allTiles = new List<DeployableTile>();
    private Vector2 scrollPos;

    [MenuItem("Tools/格子类型设置工具")]
    public static void ShowWindow()
    {
        GetWindow<TileTypeSetterWindow>("格子类型设置");
    }

    private void OnEnable()
    {
        RefreshTileList();
    }

    private void RefreshTileList()
    {
        allTiles.Clear();
        var tiles = FindObjectsOfType<DeployableTile>();
        allTiles.AddRange(tiles);
    }

    private void OnGUI()
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("刷新列表"))
        {
            RefreshTileList();
        }
        if (GUILayout.Button("全部设为地面"))
        {
            SetAllTilesType(TileType.Ground);
        }
        if (GUILayout.Button("全部设为高台"))
        {
            SetAllTilesType(TileType.Ranged);
        }
        GUILayout.EndHorizontal();

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        foreach (var tile in allTiles)
        {
            if (tile == null) continue;
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.ObjectField(tile, typeof(DeployableTile), true);
            var newType = (TileType)EditorGUILayout.EnumPopup(tile.tileType, GUILayout.Width(100));
            if (newType != tile.tileType)
            {
                Undo.RecordObject(tile, "Change Tile Type");
                tile.tileType = newType;
                EditorUtility.SetDirty(tile);
            }
            GUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();
    }

    private void SetAllTilesType(TileType type)
    {
        Undo.RecordObjects(allTiles.ToArray(), "Set All Tile Type");
        foreach (var tile in allTiles)
        {
            if (tile != null)
                tile.tileType = type;
        }
    }
}