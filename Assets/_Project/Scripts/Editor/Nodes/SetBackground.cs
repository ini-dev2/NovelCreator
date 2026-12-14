using System;

[Serializable]
public class SetBackground : BaseNode
{
    public override void PortsBuild(IPortDefinitionContext context)
    {
        AddInputOutputExecutionPorts(context);
        AddInputPort<Background>(context, Background.FILE_NAME);
    }
}
