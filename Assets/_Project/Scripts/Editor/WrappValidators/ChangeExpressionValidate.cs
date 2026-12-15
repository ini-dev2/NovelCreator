using Unity.GraphToolkit.Editor;

public class ChangeExpressionValidate : CheckPortValidate, IValidate
{
    public string ErrorMessage => "ChangeExpression need character reference";

    public bool Validate(Graph graph)
    {
        return ValidateInputPort<ChangeExpression, Character>(graph, 1);
    }
}

public class ChoiceDataValidate : CheckPortValidate, IValidate
{
    public string ErrorMessage => nodeName + errorMessage;

    private string errorMessage = "";
    private string nodeName = "ChoiceData ";

    public bool Validate(Graph graph)
    {
        return ValidateOuputSinglePort<ChoiceDataNode, ChoiceNode>(graph, 0, out errorMessage);
    }
}
