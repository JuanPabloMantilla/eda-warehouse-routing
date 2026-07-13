using WcsCore.RoutingEngine.Domain;

namespace WcsCore.RoutingEngine.Services;

public class TopologyGraphBuilder
{
    private readonly Dictionary<string, GraphNode> _nodes = new();

    public void AddNode(GraphNode node) => _nodes[node.ScannerId] = node;

    public Dictionary<(string, string), string> BuildRoutingTable()
    {
        var routingTable = new Dictionary<(string, string), string>();
        var possibleTargets = _nodes.Values.ToList();

        foreach (var startNode in _nodes.Values)
        {
            var shortestPaths = CalculateShortestPaths(startNode.ScannerId);

            foreach (var target in possibleTargets)
            {
                if (startNode.ScannerId == target.ScannerId) continue;

                // Extract the first segment of the shortest path
                if (shortestPaths.TryGetValue(target.ScannerId, out var firstEdgeToTake))
                {
                    // Key is (CurrentScanner, TargetScanner)
                    routingTable[(startNode.ScannerId, target.ScannerId)] = firstEdgeToTake.SegmentId;
                }
            }
        }

        return routingTable;
    }

    private Dictionary<string, GraphEdge> CalculateShortestPaths(string startScannerId)
    {
        var distances = _nodes.Keys.ToDictionary(k => k, k => double.PositiveInfinity);
        var previousEdges = new Dictionary<string, GraphEdge>();
        var priorityQueue = new PriorityQueue<string, double>();

        distances[startScannerId] = 0;
        priorityQueue.Enqueue(startScannerId, 0);

        while (priorityQueue.Count > 0)
        {
            var currentId = priorityQueue.Dequeue();
            var currentNode = _nodes[currentId];

            foreach (var edge in currentNode.Edges)
            {
                var newDist = distances[currentId] + edge.Cost;

                if (newDist < distances[edge.TargetScannerId])
                {
                    distances[edge.TargetScannerId] = newDist;

                    // Store the incoming edge to reconstruct the path later
                    previousEdges[edge.TargetScannerId] = edge;
                    priorityQueue.Enqueue(edge.TargetScannerId, newDist);
                }
            }
        }

        // Reconstruct only the "first hop" for each possible destination
        var firstHops = new Dictionary<string, GraphEdge>();
        foreach (var destNode in _nodes.Keys)
        {
            if (destNode == startScannerId || !previousEdges.ContainsKey(destNode)) continue;

            var curr = destNode;
            GraphEdge? firstEdge = null;

            while (curr != startScannerId)
            {
                firstEdge = previousEdges[curr];
                curr = _nodes.Values.First(n => n.Edges.Contains(firstEdge)).ScannerId;
            }

            if (firstEdge != null) firstHops[destNode] = firstEdge;
        }

        return firstHops;
    }
}