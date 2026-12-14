using System;
using Unity.GraphToolkit.Editor;
using UnityEditor;

[Serializable]
[Graph(AssetExtension)]
public class NovelGraph : Graph
{
    private const string k_graphName = "Novel Graph";
    internal const string AssetExtension = "gn";

    [MenuItem("Tools/NovelGraph")]
    static void CreateAssetFile()
    {
        GraphDatabase.PromptInProjectBrowserToCreateNewAsset<NovelGraph>(k_graphName);
    }
}