using FinanTechReports.Adapter;
using FinanTechReports.Builder;
using FinanTechReports.Decorator;
using FinanTechReports.Models;
using FinanTechReports.Strategy;

var data = new ReportData
{
    Period = "Q1-2026",
    TotalRevenue = 850_000m,
    TotalExpenses = 620_000m
};

// BUILDER + STRATEGY
var report = new ReportBuilder()
    .SetTitle("Informe Financiero Q1-2026")
    .SetFormat("PDF")
    .SetData(data)
    .SetStrategy(new EjecutivoStrategy())
    .Build();

Console.WriteLine("REPORTE GENERADO:");
Console.WriteLine(report.Content);
Console.WriteLine();

// DECORATOR
IReportProcessor processor =
    new HeaderDecorator(
        new WatermarkDecorator(
            new EncryptionDecorator(
                new CompressionDecorator(
                    new BaseProcessor()))));

report.Content = processor.Process(report.Content);
Console.WriteLine("REPORTE PROCESADO:");
Console.WriteLine(report.Content);
Console.WriteLine();

// ADAPTER
var service = new ReportDeliveryService(new EmailDeliveryAdapter());
service.Send(report);

service = new ReportDeliveryService(new FolderDeliveryAdapter());
service.Send(report);

service = new ReportDeliveryService(new ApiDeliveryAdapter());
service.Send(report);
