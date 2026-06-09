using FinanTechReports.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Adapter
{
    public class ReportDeliveryService
    {
        private readonly IReportDelivery _delivery;
        public ReportDeliveryService(IReportDelivery delivery) => _delivery = delivery;
        public void Send(Report report) => _delivery.Deliver(report);
    }
}
