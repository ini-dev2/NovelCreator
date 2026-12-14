using System;
using UnityEngine;

[Serializable]
public class PlaySound : BaseNode
{
    public override void PortsBuild(IPortDefinitionContext context)
    {
        base.PortsBuild(context);

        AddInputOutputExecutionPorts(context);
    }

    public override void OptionsBuild(IOptionDefinitionContext context)
    {
        base.OptionsBuild(context);

        AddOption<AudioClip>(context);
    }
}
