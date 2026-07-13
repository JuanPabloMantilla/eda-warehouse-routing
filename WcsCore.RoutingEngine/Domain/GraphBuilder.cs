using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WcsCore.RoutingEngine.Domain
{
    public record GraphEdge
    {
        public required string SegmentId { get; init; }
        public required string TargetScannerId { get; init; }
        public required double Cost { get; init; }
        public bool IsDefault { get; init; } = false;
    }

    public record GraphNode
    {
        public required string ScannerId { get; init; }
        public string? BelongsToIdSector { get; init; }
        public List<GraphEdge> Edges { get; init; } = [];
    }
}
