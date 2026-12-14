using System;
using Unity.GraphToolkit.Editor;

[Serializable]
public abstract class BaseNode : Node
{
    public const string ID_NAME = "Id";
    public virtual string INPUT_PORT_NAME { get; private set; } = "";
    public virtual string OUTPUT_PORT_NAME { get; private set; } = "";

    #region CONNECTIONS

    public void AddInputOutputExecutionPorts(IPortDefinitionContext context)
    {
        context.AddInputPort(INPUT_PORT_NAME)
            .WithDisplayName(INPUT_PORT_NAME)
            .WithConnectorUI(PortConnectorUI.Arrowhead)
            .Build();

        context.AddOutputPort(OUTPUT_PORT_NAME)
            .WithDisplayName(OUTPUT_PORT_NAME)
            .WithConnectorUI(PortConnectorUI.Arrowhead)
            .Build();
    }

    public void AddInputPort(IPortDefinitionContext context)
    {
        context.AddInputPort(INPUT_PORT_NAME)
            .WithDisplayName(INPUT_PORT_NAME)
            .WithConnectorUI(PortConnectorUI.Arrowhead)
            .Build();
    }

    public void AddInputPort(IPortDefinitionContext context, string portName)
    {
        context.AddInputPort(portName).Build();
    }

    public void AddInputPort<T>(IPortDefinitionContext context, string portName)
    {
        context.AddInputPort<T>(portName).Build();
    }

    public void AddOutputPort(IPortDefinitionContext context)
    {
        context.AddOutputPort(OUTPUT_PORT_NAME)
            .WithDisplayName(OUTPUT_PORT_NAME)
            .WithConnectorUI(PortConnectorUI.Arrowhead)
            .Build();
    }

    public void AddOutputPort<T>(IPortDefinitionContext context, string portName)
    {
        context.AddOutputPort<T>(portName).Build();
    }

    public void AddOutputPort(IPortDefinitionContext context, string portName)
    {
        context.AddOutputPort(portName).Build();
    }

    protected override void OnDefinePorts(IPortDefinitionContext context)
    {
        PortsBuild(context);
    }

    public virtual void PortsBuild(IPortDefinitionContext context)
    {
    }

    #endregion CONNECTIONS

    #region OPTIONS

    public void AddOption<T>(IOptionDefinitionContext context, string optionName = "")
    {
        context.AddOption<T>(optionName).Build();
    }

    public void AddTextOption(IOptionDefinitionContext context, string optionName = "Text")
    {
        context.AddOption<string>(optionName).Build();
    }

    protected override void OnDefineOptions(IOptionDefinitionContext context)
    {
        AddOption<int>(context, ID_NAME);

        OptionsBuild(context);
    }

    public virtual void OptionsBuild(IOptionDefinitionContext context)
    {
    }

    #endregion OPTIONS
}
