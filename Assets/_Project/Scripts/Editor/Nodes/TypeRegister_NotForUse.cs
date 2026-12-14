public class TypeRegister_NotForUse : BaseNode
{
    public override void PortsBuild(IPortDefinitionContext context)
    {
        AddInputPort<Character>(context, Character.FILE_NAME);
        AddInputPort<Background>(context, Background.FILE_NAME);
        AddInputPort<int>(context, "int");
        AddInputPort<float>(context, "float");
        AddInputPort<string>(context, "string");
        AddInputPort<bool>(context, "bool");
    }
}