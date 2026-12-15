using Unity.GraphToolkit.Editor;
using UnityEditor.AssetImporters;

[ScriptedImporter(1, NovelGraph.AssetExtension)]
public class NovelGraphWrapper : ScriptedImporter
{
    private readonly static IValidate[] _validates =
    {
        new StartNodeValidate(),
        new EndNodeValidate(),
        new ChangeExpressionValidate(),
        new ChangePoseValidate(),
        new ChoiceDataValidate(),
    };

    public override void OnImportAsset(AssetImportContext ctx)
    {
        var graph = GraphDatabase.LoadGraphForImporter<NovelGraph>(ctx.assetPath);

        if (graph == null)
        {
            ctx.LogImportError($"Failed to load Visual Novel Director graph asset: {ctx.assetPath}");
            return;
        }

        if (!ValidateRules(graph, ctx))
        {
            return;
        }
    }

    public static bool ValidateRules(Graph graph, AssetImportContext ctx)
    {
        ConsoleUtility.Clear();

        foreach (var item in _validates)
        {
            if (!item.Validate(graph))
            {
                ctx.LogImportError(item.ErrorMessage);
                return false;
            }
        }

        return true;
    }
}
