using System;

[Serializable]
public class End : BaseNode
{
    public override void PortsBuild(IPortDefinitionContext context)
    {
        AddInputPort(context);
    }
}
