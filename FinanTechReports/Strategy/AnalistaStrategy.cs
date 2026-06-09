using FinanTechReports.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Strategy
{
    public class AnalistaStrategy : IReportStrategy
    {
        public string Process(ReportData data)
        {
            return $"[ANALISTA] Período: {data.Period} | Ingresos: {data.TotalRevenue:C} | Gastos: {data.TotalExpenses:C} | Utilidad: {data.NetProfit:C} | Margen: {data.NetProfit / data.TotalRevenue * 100:F1}%";
        }
    }
}
