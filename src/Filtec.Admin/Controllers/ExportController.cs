using Filtec.Services.Interface;
using Filtec.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Filtec.Admin.Controllers;

[ApiController]
[Authorize]
[Route("api/export")]
public class ExportController(IExportService exportService) : ControllerBase, IActionFilter
{
    private const string Excel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const string Zip = "application/zip";

    /// <summary>
    /// Enforces <see cref="AccessPolicy.CanExport"/> server-side. [Authorize] alone only proves the
    /// caller is signed in: a Catálogo-level account cannot see any export button, yet could still
    /// GET these routes directly and download the whole workbook. AccessPolicy is otherwise applied
    /// in the UI only, so this is the one place the rule is actually enforced for HTTP callers.
    /// </summary>
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var claim = User.FindFirst("AccessLevel")?.Value;
        if (!Enum.TryParse<AccessLevel>(claim, out var level) || !AccessPolicy.CanExport(level))
            context.Result = Forbid();
    }

    public void OnActionExecuted(ActionExecutedContext context) { }

    [HttpGet("all")]
    public async Task<IActionResult> ExportAll()
    {
        var bytes = await exportService.ExportAllAsync();
        return File(bytes, Excel, "Filtec.xlsx");
    }

    [HttpGet("formulas")]
    public async Task<IActionResult> ExportFormulas()
    {
        var bytes = await exportService.ExportFormulasAsync();
        return File(bytes, Excel, "Formulas.xlsx");
    }

    [HttpGet("formulas/detail")]
    public async Task<IActionResult> ExportFormulasDetail()
    {
        var bytes = await exportService.ExportFormulasDetailAsync();
        return File(bytes, Zip, "Formulas_Detalle.zip");
    }

    [HttpGet("products")]
    public async Task<IActionResult> ExportProducts()
    {
        var bytes = await exportService.ExportProductsAsync();
        return File(bytes, Excel, "Productos.xlsx");
    }

    [HttpGet("suppliers")]
    public async Task<IActionResult> ExportSuppliers()
    {
        var bytes = await exportService.ExportSuppliersAsync();
        return File(bytes, Excel, "Proveedores.xlsx");
    }

    [HttpGet("materials")]
    public async Task<IActionResult> ExportMaterials()
    {
        var bytes = await exportService.ExportMaterialsAsync();
        return File(bytes, Excel, "Materiales.xlsx");
    }
}
