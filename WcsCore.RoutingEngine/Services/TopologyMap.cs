using System.Text.Json;
using WcsCore.RoutingEngine.Domain;
using WcsCore.RoutingEngine.IServices;

namespace WcsCore.RoutingEngine.Services;

public class DecisionPoint
{
    public required string ScannerId { get; init; }
    public required string SectorId { get; init; }
    public List<Edge> OutgoingPaths { get; init; } = new();
}

public class Edge
{
    public required string SegmentId { get; init; }
    public required string TargetScannerId { get; init; }
    public double Cost { get; init; }
}

public class TopologyMap : ITopologyMap
{
    private readonly Dictionary<(string, string), string> _routingTable;
    private readonly Dictionary<string, string> _defaultPaths = new();

    public TopologyMap()
    {
        var json = File.ReadAllText("topology.json");
        var nodes = JsonSerializer.Deserialize<List<GraphNode>>(json)
                    ?? throw new InvalidOperationException("Topology graph is empty or invalid.");

        var builder = new TopologyGraphBuilder();

        foreach (var node in nodes)
        {
            builder.AddNode(node);

            var defaultEdge = node.Edges.FirstOrDefault(e => e.IsDefault);
            if (defaultEdge != null)
            {
                _defaultPaths[node.ScannerId] = defaultEdge.SegmentId;
            }
        }

        _routingTable = builder.BuildRoutingTable();
    }

    public string GetNextSection(string currentScannerId, string targetScannerId)
    {
        if (_routingTable.TryGetValue((currentScannerId, targetScannerId), out var optimalSegment))
        {
            return optimalSegment;
        }

        if (_defaultPaths.TryGetValue(currentScannerId, out var defaultSegment))
        {
            return defaultSegment;
        }

        return "TR-UNKNOWN";
    }
}