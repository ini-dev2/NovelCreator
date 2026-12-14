using System;

[Serializable]
public abstract class CharacterNode : BaseNode
{
    public override void PortsBuild(IPortDefinitionContext context)
    {
        OnCharacterSettings(context);
    }

    public virtual void OnCharacterSettings(IPortDefinitionContext context)
    {
        AddInputOutputExecutionPorts(context);
        AddInputPort<Character>(context, Character.FILE_NAME);
    }
}
