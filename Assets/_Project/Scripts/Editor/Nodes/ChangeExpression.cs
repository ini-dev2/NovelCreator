using System;

[Serializable]
public class ChangeExpression : CharacterNode
{
    public override void OptionsBuild(IOptionDefinitionContext context)
    {
        AddOption<ExpressionId>(context);
    }
}