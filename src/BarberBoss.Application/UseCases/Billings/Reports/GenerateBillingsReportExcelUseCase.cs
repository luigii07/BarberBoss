using BarberBoss.Domain.Extensions;
using BarberBoss.Domain.Reports;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Domain.Service;
using ClosedXML.Excel;

namespace BarberBoss.Application.UseCases.Billings.Reports;

public class GenerateBillingsReportExcelUseCase(
    IBillingsReadOnlyRepository readOnlyRepository,
    ILoggedUser loggedUser) : IGenerateBillingsReportExcelUseCase
{
    private readonly IBillingsReadOnlyRepository _readOnlyRepository = readOnlyRepository;
    private readonly ILoggedUser _loggedUser = loggedUser;

    public async Task<byte[]> Execute(DateOnly date)
    {
        var loggedUser = await _loggedUser.Get();

        var billings = await _readOnlyRepository.FilterByMonth(loggedUser, date);

        if (billings.Count == 0)
        {
            return [];
        }

        using var workbook = new XLWorkbook();

        workbook.Author = loggedUser.Name;
        workbook.Style.Font.FontSize = 12;
        workbook.Style.Font.FontName = "Times New Roman";

        var worksheet = workbook.Worksheets.Add(date.ToString("Y"));

        InsertHeader(worksheet);

        var raw = 2;

        foreach (var billing in billings)
        {
            worksheet.Cell($"A{raw}").Value = billing.Date.ToString();
            worksheet.Cell($"B{raw}").Value = billing.BarberName;
            worksheet.Cell($"C{raw}").Value = billing.ClientName;
            worksheet.Cell($"D{raw}").Value = billing.ServiceName;
            worksheet.Cell($"E{raw}").Value = billing.Amount;
            worksheet.Cell($"F{raw}").Value = billing.PaymentMethod.PaymentMethodToString();
            worksheet.Cell($"G{raw}").Value = billing.Status.StatusToString();
            worksheet.Cell($"H{raw}").Value = billing.Notes;

            raw++;
        }

        worksheet.Columns().AdjustToContents();

        using var file = new MemoryStream();

        workbook.SaveAs(file);

        return file.ToArray();
    }

    private static void InsertHeader(IXLWorksheet worksheet)
    {
        worksheet.Cell("A1").Value = ResourceReportGenerationMessages.DATE;
        worksheet.Cell("B1").Value = ResourceReportGenerationMessages.BARBER_NAME;
        worksheet.Cell("C1").Value = ResourceReportGenerationMessages.CLIENT_NAME;
        worksheet.Cell("D1").Value = ResourceReportGenerationMessages.SERVICE_NAME;
        worksheet.Cell("E1").Value = ResourceReportGenerationMessages.AMOUNT;
        worksheet.Cell("F1").Value = ResourceReportGenerationMessages.PAYMENT_METHOD;
        worksheet.Cell("G1").Value = ResourceReportGenerationMessages.STATUS;
        worksheet.Cell("H1").Value = ResourceReportGenerationMessages.NOTES;

        worksheet.Cells("A1:H1").Style.Fill.BackgroundColor = XLColor.FromHtml("FCBA03");
    }
}
