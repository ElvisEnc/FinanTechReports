using FinanTechReports.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Adapter
{
    public class EmailDeliveryAdapter:IReportDelivery
    {
        public void Deliver(Report report) =>
        Console.WriteLine($"[EMAIL] Enviando '{report.Title}' por correo electrónico.");
    }
}
