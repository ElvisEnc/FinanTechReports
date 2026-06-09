using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Decorator
{
    public class BaseProcessor: IReportProcessor
    {
        public string Process(string content) => content;
    }
}
