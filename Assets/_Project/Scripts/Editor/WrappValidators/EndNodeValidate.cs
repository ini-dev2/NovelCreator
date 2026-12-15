using System.Linq;
using Unity.GraphToolkit.Editor;

public class EndNodeValidate : IValidate
{
    public string ErrorMessage => "There must be at least one end";

    public bool Validate(Graph graph)
    {
        return graph.GetNodes().OfType<End>().Count() > 0;
    }
}