using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WcsCore.RoutingEngine.IServices
{
    public interface ITopologyMap
    {
        string GetNextSection(string currentScannerId, string targetScannerId);
    }
}
