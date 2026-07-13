using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WcsCore.RoutingEngine.IServices;

namespace WcsCore.RoutingEngine.Services
{
    public class BoxTracker : IBoxTracker
    {
        // Diccionary: Key = Barcode, Value = SegmentId
        private readonly ConcurrentDictionary<string, string> _activeBoxes = new();

        public void RegisterBox(string barcode, string targetScannerId)
        {
            _activeBoxes[barcode] = targetScannerId;
        }

        public bool TryGetDestination(string barcode, out string? targetScannerId)
        {
            return _activeBoxes.TryGetValue(barcode, out targetScannerId);
        }
    }
}
