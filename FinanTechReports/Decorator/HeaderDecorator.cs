using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Decorator
{
    public class HeaderDecorator : IReportProcessor
    {
        private readonly IReportProcessor _next;
        public HeaderDecorator(IReportProcessor next) => _next = next;
        public string Process(string content) =>
            _next.Process($"=== FinanTech Solutions | {DateTime.Now:yyyy-MM-dd} ===\n{content}");
    }
}
