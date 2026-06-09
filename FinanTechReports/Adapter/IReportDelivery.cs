using FinanTechReports.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Adapter
{
    public interface IReportDelivery
    {
        void Deliver(Report report);
    }
}
