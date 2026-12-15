using System.Linq;
using Unity.GraphToolkit.Editor;

public class StartNodeValidate : IValidate
{
    public string ErrorMessage => "Start node is null";

    public bool Validate(Graph graph)
    {
        return graph.GetNodes().OfType<Start>().FirstOrDefault() != null;
    }
}

