using Unity.GraphToolkit.Editor;

public interface IValidate
{
    string ErrorMessage { get; }
    bool Validate(Graph graph);
}
