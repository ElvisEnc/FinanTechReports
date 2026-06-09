using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Models
{
    public class Report
    {
        public string Title { get; set; } = string.Empty;
        public string Format { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
