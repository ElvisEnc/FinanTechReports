using FinanTechReports.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Strategy
{
    public interface IReportStrategy
    {
        string Process(ReportData data);
    }
}
