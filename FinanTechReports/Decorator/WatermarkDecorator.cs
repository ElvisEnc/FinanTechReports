using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Decorator
{
    public class WatermarkDecorator :IReportProcessor
    {
        private readonly IReportProcessor _next;
        public WatermarkDecorator(IReportProcessor next) => _next = next;
        public string Process(string content) =>
            _next.Process($"{content}\n[CONFIDENCIAL]");
    }
}
