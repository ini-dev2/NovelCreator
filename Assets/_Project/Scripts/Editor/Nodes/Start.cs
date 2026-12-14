using System;

[Serializable]
public class Start : BaseNode
{
    public override void PortsBuild(IPortDefinitionContext context)
    {
        AddOutputPort(context, "");
    }
}
