using FinanTechReports.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Adapter
{
    public class ApiDeliveryAdapter : IReportDelivery
    {
        public void Deliver(Report report) =>
       Console.WriteLine($"[API] Publicando '{report.Title}' en endpoint REST.");
    }
}
