using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Decorator
{
    public interface IReportProcessor
    {
        string Process(string content);
    }
}
