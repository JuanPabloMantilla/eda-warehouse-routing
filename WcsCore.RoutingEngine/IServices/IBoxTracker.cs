using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WcsCore.RoutingEngine.IServices
{
    public interface IBoxTracker
    {
        void RegisterBox(string barcode, string targetScannerId);
        bool TryGetDestination(string barcode, out string? targetScannerId);
    }
}
