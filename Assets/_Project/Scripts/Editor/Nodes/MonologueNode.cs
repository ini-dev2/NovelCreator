using System;

[Serializable]
public class MonologueNode : BaseNode
{
    public override void PortsBuild(IPortDefinitionContext context)
    {
        base.PortsBuild(context);

        AddInputOutputExecutionPorts(context);
    }

    public override void OptionsBuild(IOptionDefinitionContext context)
    {
        base.OptionsBuild(context);

        AddTextOption(context);
    }
}
