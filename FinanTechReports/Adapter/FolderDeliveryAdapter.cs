using FinanTechReports.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Adapter
{
    public class FolderDeliveryAdapter: IReportDelivery
    {
        public void Deliver(Report report) =>
        Console.WriteLine($"[CARPETA] Guardando '{report.Title}' en carpeta compartida.");
    }
}
