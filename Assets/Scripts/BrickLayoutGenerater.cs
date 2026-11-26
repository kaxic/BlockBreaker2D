using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class BrickLayoutGenerater : MonoBehaviour
{
    [Header("Block Prefabs")]
    [SerializeField] private GameObject normalPrefab;
    [SerializeField] private GameObject reinforcedPrefab;
    [SerializeField] private GameObject unbreakablePrefab;


    [Header("Stage Layout")]
    [SerializeField, TextArea(3, 12)]
    private string layout =
        "NNNNNN\n" +
        "NNNNNN\n" +
        "NNNNRN";


    [Header("Grid Setting")]
    [SerializeField, Min(0.1f)] private float columnSpacing = 2.3f;
    [SerializeField, Min(0.1f)] private float rowSpacing = 0.7f;

    [SerializeField] private float topY = 3.5f;
    [SerializeField] private float centerX = 0f;
    [SerializeField] private float blockZ = 0f;


    private const string GeneratedPrefix = "Generated_Brick_R";


#if UNITY_EDITOR
    [ContextMenu("ブロック配置を生成・再生成")]
    private void Regenerate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("再生を停止してからブロックを生成してください。", this);
            return;
        }

        if (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded)
        {
            Debug.LogError("保存対象のScene上で実行してください。", this);
            return;
        }


        string cleanedLayout = (layout ?? "").Replace("\r", "").Trim('\n');
        string[] rows = cleanedLayout.Split('\n');

        if (rows.Length == 0 || rows[0].Length == 0)
        {
            Debug.LogError("配置データが空です。", this);
            return;
        }

        int columnCount = rows[0].Length;

        if (rows.Length > 20 || columnCount > 30)
        {
            Debug.LogError("配置の上限は20行・30列です。", this);
            return;
        }


        int newBrickCount = 0;
        for (int r = 0; r < rows.Length; r++) 
        {
            if (rows[r].Length != columnCount)
            {
                Debug.LogError($"{r + 1}行目の列数が一致しません。", this);
                return;
            }

            for (int c = 0; c < columnCount; c++)
            {
                char type = rows[r][c];

                if (type == '.')
                {
                    continue;
                }


                GameObject prefab = GetPrefab(type);

                if (prefab == null)
                {
                    Debug.LogError($"配置図の{r + 1}行{c + 1}列を確認。" +
                        $"文字 '{type}' に対応するPrefabがありません。" +
                        "使用可能な文字は N・R・I・. です。", this);
                    return;
                }

                if(!PrefabUtility.IsPartOfPrefabAsset(prefab))
                {
                    Debug.LogError($"{prefab.name}はPrefabアセットではありません。", this);
                    return;
                }

                if (prefab.GetComponent<Brick>() == null)
                {
                    Debug.LogError($"{prefab.name}にBrick.csがありません。", this);
                    return;
                }

                newBrickCount++;
            }
        }

        if (newBrickCount == 0)
        {
            Debug.LogError("生成するブロックがありません。", this);
            return;
        }


        List<GameObject> oldBricks = new List<GameObject>();

        foreach(Transform child in transform)
        {
            bool generatedName = child.name.StartsWith(GeneratedPrefix, StringComparison.Ordinal);
            bool isPrefabInstance = PrefabUtility.IsAnyPrefabInstanceRoot(child.gameObject);


            if (!generatedName || !isPrefabInstance)
            {
                Debug.LogError(
                    $"管理対象外の子オブジェクト " +
                    $"'{child.name}' があります。" +
                    "安全のため再生成を中止しました。",this);
                return;
            }


            oldBricks.Add(child.gameObject);
        }


        Undo.IncrementCurrentGroup();

        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Regenerate Block Layout");


        try
        {
            for(int r = 0; r < rows.Length; r++)
            {
                for(int c = 0; c < columnCount; c++)
                {
                    char type = rows[r][c];

                    if (type == '.')
                    {
                        continue;
                    }

                    GameObject prefab = GetPrefab(type);


                    GameObject brick = PrefabUtility.InstantiatePrefab(prefab, gameObject.scene)
                        as GameObject;

                    if (brick == null)
                    {
                        throw new InvalidOperationException("Prefabの生成に失敗しました。");
                    }


                    Undo.RegisterCreatedObjectUndo(brick, "Create Generated Brick");

                    Undo.SetTransformParent(brick.transform, transform, false, "Parent Generated Brick");

                    Undo.RecordObject(brick.transform, "Position Generated Brick");


                    float x = centerX + (c - (columnCount - 1) / 2f) * columnSpacing;
                    float y = topY - r * rowSpacing;

                    brick.transform.localPosition = new Vector3(x, y, blockZ);
                    brick.transform.localRotation = Quaternion.identity;


                    Undo.RecordObject(brick, "Name Generated Brick");

                    brick.name = $"{GeneratedPrefix}{r + 1}_C{c + 1}_{type}";


                    PrefabUtility.RecordPrefabInstancePropertyModifications(brick.transform);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(brick);
                }
            }
            

            foreach(GameObject oldBrick in oldBricks)
            {
                Undo.DestroyObjectImmediate(oldBrick);
            }

            Undo.CollapseUndoOperations(undoGroup);


            EditorSceneManager.MarkSceneDirty(gameObject.scene);

            Debug.Log($"ブロックを{newBrickCount}個生成しました。"
                + $"（{rows.Length}行×{columnCount}列）", this);
        }
        catch(Exception exception)
        {
            Undo.RevertAllDownToGroup(undoGroup);

            Debug.LogError("生成中に問題が発生したため変更を取り消しました。", this);

            Debug.LogException(exception, this);
        }
    }

    private GameObject GetPrefab(char type)
    {
        switch (type)
        {
            case 'N':
                return normalPrefab;
            case 'R':
                return reinforcedPrefab;
            case 'I':
                return unbreakablePrefab;
            default:
                return null;
        }
    }
#endif
}