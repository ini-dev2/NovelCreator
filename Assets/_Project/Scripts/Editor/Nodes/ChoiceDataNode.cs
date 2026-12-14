using System;

[Serializable]
public class ChoiceDataNode : BaseNode
{
    public override void PortsBuild(IPortDefinitionContext context)
    {
        base.PortsBuild(context);

        AddOutputPort(context, "Choice");

        AddOutputPort(context);
    }

    public override void OptionsBuild(IOptionDefinitionContext context)
    {
        base.OptionsBuild(context);

        AddTextOption(context);
    }
}