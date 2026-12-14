using System;

[Serializable]
public class ChoiceNode : BaseNode
{
    private const string CHOICE = "Choices";

    public override void PortsBuild(IPortDefinitionContext context)
    {
        base.PortsBuild(context);

        AddInputPort(context);
        AddInputPort(context, CHOICE);
    }
}