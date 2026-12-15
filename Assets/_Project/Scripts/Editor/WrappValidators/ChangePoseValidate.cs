using Unity.GraphToolkit.Editor;

public class ChangePoseValidate : CheckPortValidate, IValidate
{
    public string ErrorMessage => "ChangePose need character reference";

    public bool Validate(Graph graph)
    {
        return ValidateInputPort<ChangePose, Character>(graph, 1);
    }
}