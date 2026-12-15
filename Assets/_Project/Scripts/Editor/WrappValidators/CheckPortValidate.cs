using System.Collections.Generic;
using System.Linq;
using Unity.GraphToolkit.Editor;

public class CheckPortValidate
{
    public bool ValidateInputPort<TNodeType, TPortInputType>(Graph graph, int portId) where TNodeType : Node
    {
        var val = graph.GetNodes().OfType<TNodeType>();

        foreach (var v in val)
        {
            if (v.GetInputPort(portId).TryGetValue<TPortInputType>(out var val1))
            {
                return false;
            }
        }

        return true;
    }

    public bool ValidateOuputSinglePort<TNodeType, TPortOutputType>(Graph graph,
                                                                   int portId,
                                                                   out string message)
        where TNodeType : Node
        where TPortOutputType : Node
    {
        var nodes = graph.GetNodes().OfType<TNodeType>();

        List<IPort> ports = new();

        foreach (var node in nodes)
        {
            ports.Clear();

            node.GetOutputPort(portId).GetConnectedPorts(ports);

            if (ports.Count != 1)
            {
                message = $"{typeof(TNodeType).Name} must have exactly one connection. Current: {ports.Count}";
                return false;
            }

            var connectedNode = ports[0].GetNode();

            if (connectedNode is not TPortOutputType)
            {
                message = $"Connection can be only: {typeof(TPortOutputType).Name}. Actual: {connectedNode.GetType().Name}";
                return false;
            }
        }

        message = string.Empty;
        return true;
    }
}

