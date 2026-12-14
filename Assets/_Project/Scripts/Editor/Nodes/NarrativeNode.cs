using System;

[Serializable]
public class NarrativeNode : BaseNode
{
    public const string TEXT_OPTION = "Text";

    public override void PortsBuild(IPortDefinitionContext context)
    {
        base.PortsBuild(context);

        AddInputOutputExecutionPorts(context);
    }

    public override void OptionsBuild(IOptionDefinitionContext context)
    {
        base.OptionsBuild(context);

        AddTextOption(context, TEXT_OPTION);
    }
}