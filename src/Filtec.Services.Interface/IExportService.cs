namespace Filtec.Services.Interface;

public interface IExportService
{
    Task<byte[]> ExportAllAsync();
    Task<byte[]> ExportFormulasAsync();
    Task<byte[]> ExportFormulasDetailAsync();
    Task<byte[]> ExportProductsAsync();
    Task<byte[]> ExportSuppliersAsync();
    Task<byte[]> ExportMaterialsAsync();
    Task<byte[]> ExportPackingsAsync();
    Task<byte[]> ExportPresentacionesAsync();

    /// <summary>
    /// Builds the payroll ("Planilla") workbook for the given date range: one worksheet with
    /// active employees, live Excel formulas for the derived columns (hourly rate, worked hours,
    /// gross, CCSS deduction, net) and a totals row.
    /// </summary>
    Task<byte[]> ExportPlanillaAsync(DateTime from, DateTime to);
}
