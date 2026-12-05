namespace BarberBoss.Application.UseCases.Billings.Reports;

public interface IGenerateBillingsReportExcelUseCase
{
    Task<byte[]> Execute(DateOnly date);
}
