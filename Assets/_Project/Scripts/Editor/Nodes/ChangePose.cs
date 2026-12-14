using System;

[Serializable]
public class ChangePose : CharacterNode
{
    public override void OptionsBuild(IOptionDefinitionContext context)
    {
        AddOption<PoseId>(context);
    }
}
