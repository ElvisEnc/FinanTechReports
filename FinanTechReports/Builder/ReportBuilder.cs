using FinanTechReports.Models;
using FinanTechReports.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanTechReports.Builder
{
    public class ReportBuilder
    {
        private string _title = string.Empty;
        private string _format = "PDF";
        private ReportData? _data;
        private IReportStrategy? _strategy;

        public ReportBuilder SetTitle(string title) { _title = title; return this; }
        public ReportBuilder SetFormat(string format) { _format = format; return this; }
        public ReportBuilder SetData(ReportData data) { _data = data; return this; }
        public ReportBuilder SetStrategy(IReportStrategy s) { _strategy = s; return this; }

        public Report Build()
        {
            return new Report
            {
                Title = _title,
                Format = _format,
                Content = _strategy!.Process(_data!)
            };
        }
    }
}
