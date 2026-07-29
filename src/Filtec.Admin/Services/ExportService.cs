using ClosedXML.Excel;
using Filtec.Models;
using Filtec.Services;
using Filtec.Services.Interface;
using Filtec.Library;
using System.IO.Compression;
using System.Text.RegularExpressions;

namespace Filtec.Admin.Services;

internal sealed class ExportService(
    IFormulasService formulasService,
    IProductosService productosService,
    ISuppliersServices suppliersService,
    IMaterialesService materialesService,
    IPackingServices packingService,
    IPresentacionesService presentacionesService,
    IUnitOfTypesService unitOfTypes,
    IEmpleadosService empleadosService,
    IAusenciasService ausenciasService) : ExportBase, IExportService
{
    private sealed class ExportSheet<T>
    {
        public string Name { get; init; } = "";
        public List<T> Items { get; init; } = [];
    }

    // ── Public endpoints ─────────────────────────────────────────────────────

    public async Task<byte[]> ExportAllAsync()
    {
        var formulasTask     = formulasService.GetListAsync([]);
        var productsTask     = productosService.GetListWithPricesAsync([]);
        var productSuppTask  = productosService.GetSuppliersAsync();
        var materialsTask    = materialesService.GetListAsync([]);
        var materialSuppTask = materialesService.GetSuppliersAsync();
        var packingsTask     = packingService.GetListAsync([]);
        var packingSuppTask  = packingService.GetSuppliersAsync();
        var suppliersTask    = suppliersService.GetListAsync([]);
        await Task.WhenAll(formulasTask, productsTask, productSuppTask,
                           materialsTask, materialSuppTask,
                           packingsTask, packingSuppTask, suppliersTask);

        return await Task.Run(() =>
        {
            AssignLogicalIds(productsTask.Result,  productSuppTask.Result);
            AssignLogicalIds(materialsTask.Result, materialSuppTask.Result);
            AssignLogicalIds(packingsTask.Result,  packingSuppTask.Result);

            using var workbook = new XLWorkbook();
            CreateWorkSheetForFormulasAll(formulasTask.Result, workbook);
            CreateWorkSheetForIProducts(
                new ExportSheet<Product> { Name = "Productos", Items = productsTask.Result }, workbook);
            CreateWorkSheetForSupplierAndItems(
                new ExportSheet<SupplierInfo> { Name = "Productos Proveedores", Items = productSuppTask.Result },
                workbook, "Producto");
            CreateWorkSheetForMaterials(
                new ExportSheet<Material> { Name = "Materiales", Items = materialsTask.Result }, workbook);
            CreateWorkSheetForSupplierAndItems(
                new ExportSheet<SupplierInfo> { Name = "Materiales Proveedores", Items = materialSuppTask.Result },
                workbook, "Material");
            CreateWorkSheetForPackings(packingsTask.Result, workbook);
            CreateWorkSheetForSupplierAndItems(
                new ExportSheet<SupplierInfo> { Name = "Empaques Proveedores", Items = packingSuppTask.Result },
                workbook, "Empaque");
            CreateWorkSheetForSuppliers(
                new ExportSheet<Supplier> { Name = "Proveedores", Items = suppliersTask.Result }, workbook);
            return ToBytes(workbook);
        });
    }

    public async Task<byte[]> ExportFormulasAsync()
    {
        var formulas = await formulasService.GetListAsync([]);
        return await Task.Run(() =>
        {
            using var workbook = new XLWorkbook();
            CreateWorkSheetForFormulasAll(formulas, workbook);
            return ToBytes(workbook);
        });
    }

    public async Task<byte[]> ExportFormulasDetailAsync()
    {
        var formulas = await formulasService.GetListAsync([]);
        return await Task.Run(() =>
        {
            using var memStream = new MemoryStream();
            using (var zip = new ZipArchive(memStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var formula in formulas)
                {
                    var safeName = Regex.Replace(formula.Name, @"[<>:""/\\|?*\x00-\x1F]", "");
                    var entry = zip.CreateEntry(safeName + ".xlsx", CompressionLevel.Fastest);
                    using var stream = entry.Open();
                    using var workbook = new XLWorkbook();
                    CreateWorkSheetForFormula(formula, workbook);
                    workbook.SaveAs(stream);
                }
            }
            return memStream.ToArray();
        });
    }

    public async Task<byte[]> ExportProductsAsync()
    {
        var productsTask = productosService.GetListWithPricesAsync([]);
        var suppliersTask = productosService.GetSuppliersAsync();
        await Task.WhenAll(productsTask, suppliersTask);

        return await Task.Run(() =>
        {
            AssignLogicalIds(productsTask.Result, suppliersTask.Result);
            using var workbook = new XLWorkbook();
            CreateWorkSheetForIProducts(
                new ExportSheet<Product> { Name = "Productos", Items = productsTask.Result }, workbook);
            CreateWorkSheetForSupplierAndItems(
                new ExportSheet<SupplierInfo> { Name = "Productos Proveedores", Items = suppliersTask.Result },
                workbook, "Producto");
            return ToBytes(workbook);
        });
    }

    public async Task<byte[]> ExportSuppliersAsync()
    {
        var suppliers = await suppliersService.GetListAsync([]);
        return await Task.Run(() =>
        {
            using var workbook = new XLWorkbook();
            CreateWorkSheetForSuppliers(new ExportSheet<Supplier> { Items = suppliers, Name = "Proveedores" }, workbook);
            return ToBytes(workbook);
        });
    }

    public async Task<byte[]> ExportMaterialsAsync()
    {
        var materialsTask = materialesService.GetListAsync([]);
        var suppliersTask = materialesService.GetSuppliersAsync();
        await Task.WhenAll(materialsTask, suppliersTask);

        return await Task.Run(() =>
        {
            AssignLogicalIds(materialsTask.Result, suppliersTask.Result);
            using var workbook = new XLWorkbook();
            CreateWorkSheetForMaterials(
                new ExportSheet<Material> { Name = "Materiales", Items = materialsTask.Result }, workbook);
            CreateWorkSheetForSupplierAndItems(
                new ExportSheet<SupplierInfo> { Name = "Materiales Proveedores", Items = suppliersTask.Result },
                workbook, "Material");
            return ToBytes(workbook);
        });
    }

    public async Task<byte[]> ExportPackingsAsync()
    {
        var packingsTask  = packingService.GetListAsync([]);
        var suppliersTask = packingService.GetSuppliersAsync();
        await Task.WhenAll(packingsTask, suppliersTask);

        return await Task.Run(() =>
        {
            AssignLogicalIds(packingsTask.Result, suppliersTask.Result);
            using var workbook = new XLWorkbook();
            CreateWorkSheetForPackings(packingsTask.Result, workbook);
            CreateWorkSheetForSupplierAndItems(
                new ExportSheet<SupplierInfo> { Name = "Empaques Proveedores", Items = suppliersTask.Result },
                workbook, "Empaque");
            return ToBytes(workbook);
        });
    }

    public async Task<byte[]> ExportPresentacionesAsync()
    {
        var items = await presentacionesService.GetListAsync([]);
        return await Task.Run(() =>
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Presentaciones");
            var row = 1;
            ws.CreateCell(row, 1, "Codigo",       ActionHeader);
            ws.CreateCell(row, 2, "Nombre",        ActionHeader);
            ws.CreateCell(row, 3, "Fórmula",       ActionHeader);
            ws.CreateCell(row, 4, "Empaque",       ActionHeader);
            ws.CreateCell(row, 5, "Costo Total",   ActionHeader);
            ws.CreateCell(row, 6, "Precio Venta",  ActionHeader);
            ws.SheetView.FreezeRows(1);
            foreach (var p in items)
            {
                row++;
                ws.CreateCell(row, 1, p.Id.ToString()[..8]);
                ws.CreateCell(row, 2, p.Name);
                ws.CreateCell(row, 3, p.FormulaNombre);
                ws.CreateCell(row, 4, p.PackingDisplay);
                ws.CreateCellCurrency(row, 5, p.CostoTotal, ActionCurrency);
                ws.CreateCellCurrency(row, 6, p.SalePrice,  ActionCurrency);
            }
            AddStyleToSheet(ws);
            return ToBytes(workbook);
        });
    }

    public async Task<byte[]> ExportPlanillaAsync(DateTime from, DateTime to)
    {
        var employeesTask = empleadosService.GetListAsync();
        var ausenciasTask = ausenciasService.GetListAsync();
        await Task.WhenAll(employeesTask, ausenciasTask);

        var rows = PlanillaCalculator.BuildRows(employeesTask.Result, ausenciasTask.Result, from, to);

        return await Task.Run(() =>
        {
            using var workbook = new XLWorkbook();
            CreateWorkSheetForPlanilla(workbook, from, to, rows);
            return ToBytes(workbook);
        });
    }

    #region Planilla

    // Column layout mirrors the "Planilla 2026" template (Antigüedad / N de cuenta / IBAN removed;
    // Comisiones sits before Extras laboradas and folds into the Subtotal).
    private const int ColNum = 1, ColName = 2, ColCedula = 3, ColHireDate = 4, ColCelular = 5,
                      ColSalary = 6, ColDaily = 7, ColHourSimple = 8, ColExtra15 = 9, ColExtra175 = 10,
                      ColComisiones = 11, ColOvertimeHours = 12, ColOvertimePay = 13, ColWorkedDays = 14,
                      ColSubtotal = 15, ColDeduction = 16, ColTotal = 17;
    private const int FirstDataRow = 6; // employees start at row 6

    // Parameter cells the deduction formulas reference (rates stored negative → deduction is negative).
    private const string StandardRateCell = "$F$2";
    private const string ReducedRateCell  = "$F$3";

    private static string ColLetter(int col) => ((char)('A' + col - 1)).ToString();

    private void CreateWorkSheetForPlanilla(
        XLWorkbook workbook, DateTime from, DateTime to,
        List<PlanillaCalculator.PlanillaRow> rows)
    {
        var ws = workbook.Worksheets.Add("Planilla");

        // Title.
        ws.CreateCell(1, ColName, $"PLANILLA del {from:dd-MM-yyyy} al {to:dd-MM-yyyy}",
            c => { c.Style.Font.Bold = true; c.Style.Font.FontSize = 13; });

        // CCSS rate parameters. Every deduction cell references these so editing a rate in the sheet
        // recalculates the whole planilla.
        Action<IXLCell> paramLabel = c =>
        {
            c.Style.Font.Bold = true;
            c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        };
        ws.CreateCell(2, ColCelular, "Rebajo de la caja", paramLabel);
        ws.CreateCellPercentage(2, ColSalary, -10.83m,   // = -PlanillaCalculator.StandardCcssRate
            c => c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right);
        ws.CreateCell(3, ColCelular, "Rebajo de la caja reducido", paramLabel);
        ws.CreateCellPercentage(3, ColSalary, -6.50m,    // = -PlanillaCalculator.ReducedCcssRate
            c => c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right);

        // Header row (row 5).
        const int hdr = 5;
        ws.CreateCell(hdr, ColNum, "#", ActionHeader);
        ws.CreateCell(hdr, ColName, "Nombre", ActionHeader);
        ws.CreateCell(hdr, ColCedula, "No de identidad", ActionHeader);
        ws.CreateCell(hdr, ColHireDate, "Fecha de ingreso", ActionHeader);
        ws.CreateCell(hdr, ColCelular, "Celular", ActionHeader);
        ws.CreateCell(hdr, ColSalary, "Salario Mensual", ActionHeader);
        ws.CreateCell(hdr, ColDaily, "Salario diario", ActionHeader);
        ws.CreateCell(hdr, ColHourSimple, "Precio hora simple", ActionHeader);
        ws.CreateCell(hdr, ColExtra15, "Hora extra x1.5", ActionHeader);
        ws.CreateCell(hdr, ColExtra175, "Hora extra x1.75", ActionHeader);
        ws.CreateCell(hdr, ColComisiones, "Comisiones", ActionHeader);
        ws.CreateCell(hdr, ColOvertimeHours, "Extras laboradas", ActionHeader);
        ws.CreateCell(hdr, ColOvertimePay, "Extras a pagar", ActionHeader);
        ws.CreateCell(hdr, ColWorkedDays, "Días laborados", ActionHeader);
        ws.CreateCell(hdr, ColSubtotal, "Subtotal", ActionHeader);
        ws.CreateCell(hdr, ColDeduction, "Deducciones", ActionHeader);
        ws.CreateCell(hdr, ColTotal, "Salario quincenal a pagar", ActionHeader);
        ws.SheetView.FreezeRows(hdr);

        Action<IXLCell> number = c =>
        {
            c.Style.NumberFormat.Format = "General";   // whole numbers show clean (no dangling ".")
            c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        };
        Action<IXLCell> deduction = c =>
        {
            c.Style.Font.FontColor = XLColor.Red;
            c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        };
        var currencyFmt = "\"" + Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencySymbol + "\"#,##0.00 ";

        var salary     = ColLetter(ColSalary);        // F
        var daily      = ColLetter(ColDaily);          // G
        var hourSimple = ColLetter(ColHourSimple);     // H
        var extra15    = ColLetter(ColExtra15);        // I
        var comis      = ColLetter(ColComisiones);     // K
        var hours      = ColLetter(ColOvertimeHours);  // L
        var pay        = ColLetter(ColOvertimePay);    // M
        var days       = ColLetter(ColWorkedDays);     // N
        var sub        = ColLetter(ColSubtotal);       // O
        var ded        = ColLetter(ColDeduction);      // P

        var row = hdr;
        var index = 0;
        foreach (var r in rows)
        {
            row++;
            index++;
            var workedDays = r.WorkedDays;
            var rateCell   = r.ReducedCcss ? ReducedRateCell : StandardRateCell;

            ws.CreateCell(row, ColNum, index, number);
            ws.CreateCell(row, ColName, r.Name);
            ws.CreateCell(row, ColCedula, r.Cedula ?? "");
            if (r.HireDate is not null)
            {
                var dateCell = ws.Cell(row, ColHireDate);
                dateCell.Value = r.HireDate.Value;
                dateCell.Style.NumberFormat.Format = "dd/MM/yyyy";
            }
            ws.CreateCell(row, ColCelular, r.Celular ?? "");
            ws.CreateCellCurrency(row, ColSalary, r.Salary, 2, ActionCurrency);                                            // F: monthly salary
            ws.CreateCellFormulaCurrency(row, ColDaily, $"={salary}{row}/30", 2, ActionCurrency);                          // G: daily = salary ÷ 30
            ws.CreateCellFormulaCurrency(row, ColHourSimple, $"={daily}{row}/9.6", 2, ActionCurrency);                     // H: hourly = daily ÷ 9.6
            ws.CreateCellFormulaCurrency(row, ColExtra15, $"={hourSimple}{row}*1.5", 2, ActionCurrency);                   // I: overtime ×1.5
            ws.CreateCellFormulaCurrency(row, ColExtra175, $"={hourSimple}{row}*1.75", 2, ActionCurrency);                 // J: overtime ×1.75
            ws.Cell(row, ColComisiones).Style.NumberFormat.Format = currencyFmt;                                          // K: comisiones (blank, editable)
            ws.Cell(row, ColOvertimeHours).Style.NumberFormat.Format = "General";                                         // L: overtime hours (blank, manual)
            ws.CreateCellFormulaCurrency(row, ColOvertimePay, $"={extra15}{row}*{hours}{row}", 2, ActionCurrency);         // M: overtime pay = ×1.5 × hours
            ws.CreateCell(row, ColWorkedDays, workedDays, number);                                                         // N: worked days = period − absences
            ws.CreateCellFormulaCurrency(row, ColSubtotal, $"=({daily}{row}*{days}{row})+{pay}{row}+{comis}{row}", 2, ActionCurrency); // O: subtotal (+ comisiones)
            ws.CreateCellFormulaCurrency(row, ColDeduction, $"={sub}{row}*{rateCell}", 2, deduction);                      // P: CCSS deduction (negative)
            ws.CreateCellFormulaCurrency(row, ColTotal, $"={sub}{row}+{ded}{row}", 2, ActionCurrency);                     // Q: quincenal = subtotal + deduction
        }

        if (rows.Count > 0)
        {
            var totalRow = row + 1;
            Action<IXLCell> totalCur = c =>
            {
                c.Style.Font.Bold = true;
                c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            };
            // Deductions are negative → show the total in red like the per-row deduction cells.
            Action<IXLCell> totalCurRed = c =>
            {
                c.Style.Font.Bold = true;
                c.Style.Font.FontColor = XLColor.Red;
                c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            };
            ws.CreateCell(totalRow, ColName, "Totales", c => c.Style.Font.Bold = true);
            ws.CreateCellFormulaCurrency(totalRow, ColSalary, $"=SUM({salary}{FirstDataRow}:{salary}{row})", 2, totalCur);
            ws.CreateCellFormulaCurrency(totalRow, ColComisiones, $"=SUM({comis}{FirstDataRow}:{comis}{row})", 2, totalCur);
            ws.CreateCellFormulaCurrency(totalRow, ColOvertimePay, $"=SUM({pay}{FirstDataRow}:{pay}{row})", 2, totalCur);
            ws.CreateCellFormulaCurrency(totalRow, ColSubtotal, $"=SUM({sub}{FirstDataRow}:{sub}{row})", 2, totalCur);
            ws.CreateCellFormulaCurrency(totalRow, ColDeduction, $"=SUM({ded}{FirstDataRow}:{ded}{row})", 2, totalCurRed);
            ws.CreateCellFormulaCurrency(totalRow, ColTotal, $"=SUM({ColLetter(ColTotal)}{FirstDataRow}:{ColLetter(ColTotal)}{row})", 2, totalCur);

            // Footer note (matches the template guidance).
            ws.CreateCell(totalRow + 2, ColName,
                "CCSS: 50% solo los tres primeros días.  INS: a criterio de Gerencia hasta un 40%.",
                c => { c.Style.Font.FontSize = 8; c.Style.Font.Italic = true; });
        }

        ws.Columns().AdjustToContents();
    }

    #endregion

    // ── Sheet builders ───────────────────────────────────────────────────────

    #region Formulas

    private void CreateWorkSheetForFormulasAll(List<Formula> formulas, XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add("Fórmulas");
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Nombre", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, "Cantidad", ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Unidad", ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Costo", ActionHeader);
        worksheet.CreateCell(rowIndex, 5, "Descripción", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var f in formulas)
        {
            rowIndex++;
            worksheet.CreateCell(rowIndex, 1, f.Name);
            worksheet.CreateCell(rowIndex, 2, f.Amount);
            worksheet.CreateCell(rowIndex, 3, unitOfTypes.GetUnitOfSymbolDisplayName(f.UnitOf, f.UnitSymbol));
            worksheet.CreateCellCurrency(rowIndex, 4, f.Cost, ActionCurrency);
            worksheet.CreateCell(rowIndex, 5, f.Description ?? "");
        }

        AddStyleToSheet(worksheet);
    }

    private void CreateWorkSheetForFormula(Formula formula, XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add(formula.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Nombre", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, "Cantidad", ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Unidad", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        rowIndex++;
        worksheet.CreateCell(rowIndex, 1, formula.Name);
        worksheet.CreateCell(rowIndex, 2, formula.Amount);
        worksheet.CreateCell(rowIndex, 3, unitOfTypes.GetUnitOfSymbolDisplayName(formula.UnitOf, formula.UnitSymbol));

        rowIndex += 2;
        worksheet.CreateCell(rowIndex, 2, "Materiales", ActionHeader);
        rowIndex += 2;

        worksheet.CreateCell(rowIndex, 1, "Producto", ActionHeaderSecondHeader);
        worksheet.CreateCell(rowIndex, 2, "Cantidad", ActionHeaderSecondHeader);
        worksheet.CreateCell(rowIndex, 3, "Unidad", ActionHeaderSecondHeader);

        foreach (var mat in formula.Materials)
        {
            rowIndex++;
            worksheet.CreateCell(rowIndex, 1, mat.Name ?? mat.MaterialId.ToString());
            worksheet.CreateCell(rowIndex, 2, mat.Amount);
            worksheet.CreateCell(rowIndex, 3, unitOfTypes.GetUnitOfSymbolDisplayName(mat.UnitOf ?? "", mat.UnitSymbol ?? ""));
        }

        AddStyleToSheet(worksheet);
    }

    #endregion

    #region Products

    private void CreateWorkSheetForIProducts(ExportSheet<Product> configuration, XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add(configuration.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Codigo", ActionHeader);
        AddCodigoTooltip(worksheet.Cell(rowIndex, 1), "productos");
        worksheet.CreateCell(rowIndex, 2, "Nombre", ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Presentación", ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Precio Unitario", ActionHeader);
        worksheet.CreateCell(rowIndex, 5, "Precio Bruto", ActionHeader);
        worksheet.CreateCell(rowIndex, 6, "Precio de venta", ActionHeader);
        worksheet.CreateCell(rowIndex, 7, "Proveedores", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var row in configuration.Items)
        {
            rowIndex++;
            var rowStart = rowIndex;

            worksheet.CreateCell(rowIndex, 1, row.LogicalIdNumber);
            worksheet.CreateCell(rowIndex, 2, row.Name);
            worksheet.CreateCell(rowIndex, 3, unitOfTypes.GetUnitOfSymbolDisplayName(row.UnitOf, row.UnitSymbol));
            worksheet.CreateCellCurrency(rowIndex, 4, row.UnitPrice, row.Round, ActionCurrency);
            worksheet.CreateCellCurrency(rowIndex, 5, row.GrossPrice, row.Round, ActionCurrency);
            worksheet.CreateCellCurrency(rowIndex, 6, row.SalePrice, row.Round, ActionCurrency);
            worksheet.CreateCell(rowIndex, 7, row.SupplierCount);

            if (row.Discounts.Any())
            {
                rowIndex += 2;
                worksheet.CreateCell(rowIndex, 3, "Desde", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 4, "Hasta", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 5, "Descuento", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 6, "Precio", ActionHeaderSecondHeader);

                foreach (var discount in row.Discounts)
                {
                    rowIndex++;
                    worksheet.CreateCell(rowIndex, 3, discount.FromQuantity);
                    if (discount.ToQuantity is null)
                        worksheet.CreateCell(rowIndex, 4, "∞", cell => cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right);
                    else
                        worksheet.CreateCell(rowIndex, 4, discount.ToQuantity.Value);

                    worksheet.CreateCellPercentage(rowIndex, 5, discount.Discount.ToType<decimal>());
                    worksheet.CreateCellCurrency(rowIndex, 6, discount.Price, row.Round, ActionCurrency);
                }

                rowIndex++;
                worksheet.CreateCell(rowIndex, 1, " ");
                var start = rowIndex - row.Discounts.Count - 2;
                worksheet.Rows(start, rowIndex).Group();
                worksheet.Rows(start, rowIndex).Collapse();
            }

            worksheet.Range(rowStart, 1, rowIndex, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
        }

        AddStyleToSheet(worksheet);
    }

    #endregion

    #region Suppliers

    private void CreateWorkSheetForSuppliers(ExportSheet<Supplier> configuration, XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add(configuration.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Nombre", ActionHeader);
        worksheet.CreateCell(rowIndex, 2, "Desde", ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Hasta", ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Días de la Semana", ActionHeader);
        worksheet.CreateCell(rowIndex, 5, "Descripción", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var row in configuration.Items)
        {
            rowIndex++;
            var rowStart = rowIndex;
            var selectedDays = row.DaysOfWeek?.Split(',').Select(d => (DayOfWeek)Enum.Parse(typeof(DayOfWeek), d.Trim())) ?? [];

            worksheet.CreateCell(rowIndex, 1, row.Name, ActionTop);
            worksheet.CreateCell(rowIndex, 2, row.StartWorkingHours.FormatTimeSpan(), ActionTop);
            worksheet.CreateCell(rowIndex, 3, row.EndWorkingHours.FormatTimeSpan(), ActionTop);
            worksheet.CreateCell(rowIndex, 4, string.Join(", ", selectedDays), ActionTop);
            worksheet.CreateCell(rowIndex, 5, row.Description ?? "", ActionTop);

            if (row.SupplierContact.Any())
            {
                rowIndex += 2;
                worksheet.CreateCell(rowIndex, 2, "Nombre", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 3, "Email", ActionHeaderSecondHeader);
                worksheet.CreateCell(rowIndex, 4, "Teléfono", ActionHeaderSecondHeader);

                foreach (var contact in row.SupplierContact)
                {
                    rowIndex++;
                    worksheet.CreateCell(rowIndex, 2, contact.Name);
                    worksheet.CreateCell(rowIndex, 3, contact.Email);
                    worksheet.CreateCell(rowIndex, 4, contact.Phone);
                }

                rowIndex++;
                worksheet.CreateCell(rowIndex, 1, " ");
                var start = rowIndex - row.SupplierContact.Count - 2;
                worksheet.Rows(start, rowIndex).Group();
                worksheet.Rows(start, rowIndex).Collapse();
            }

            worksheet.Range(rowStart, 1, rowIndex, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
        }

        AddStyleToSheet(worksheet);
    }

    private void CreateWorkSheetForSupplierAndItems(
        ExportSheet<SupplierInfo> configuration, XLWorkbook workbook, string entityLabel)
    {
        var worksheet = workbook.Worksheets.Add(configuration.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Codigo",      ActionHeader);
        AddCodigoTooltip(worksheet.Cell(rowIndex, 1), entityLabel.ToLower() + "s");
        worksheet.CreateCell(rowIndex, 2, entityLabel,   ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Proveedores", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var group in configuration.Items.GroupBy(p => p.LogicalIdNumber))
        {
            rowIndex++;
            var rowStart = rowIndex;
            worksheet.CreateCell(rowIndex, 1, group.Key);
            worksheet.CreateCell(rowIndex, 2, group.First().Name);
            worksheet.CreateCell(rowIndex, 3, group.Count());

            rowIndex += 2;
            worksheet.CreateCell(rowIndex, 2, "Proveedor", ActionHeaderSecondHeader);

            foreach (var item in group)
            {
                rowIndex++;
                worksheet.CreateCell(rowIndex, 2, item.SupplierName);
            }

            rowIndex++;
            worksheet.CreateCell(rowIndex, 1, " ");
            var start = rowIndex - group.Count() - 2;
            worksheet.Rows(start, rowIndex).Group();
            worksheet.Rows(start, rowIndex).Collapse();

            worksheet.Range(rowStart, 1, rowIndex, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thick;
        }

        AddStyleToSheet(worksheet);
    }

    #endregion

    #region Materials

    private void CreateWorkSheetForMaterials(ExportSheet<Material> configuration, XLWorkbook workbook)
    {
        var unitTypes = unitOfTypes.GetUnitTypes();
        var worksheet = workbook.Worksheets.Add(configuration.Name);
        var rowIndex = 1;

        worksheet.CreateCell(rowIndex, 1, "Codigo", ActionHeader);
        AddCodigoTooltip(worksheet.Cell(rowIndex, 1), "materiales");
        worksheet.CreateCell(rowIndex, 2, "Nombre", ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Presentación", ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Cantidad", ActionHeader);
        worksheet.CreateCell(rowIndex, 5, "Precio de venta", ActionHeader);
        worksheet.CreateCell(rowIndex, 6, "Proveedores", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var row in configuration.Items)
        {
            rowIndex++;
            worksheet.CreateCell(rowIndex, 1, row.LogicalIdNumber);
            worksheet.CreateCell(rowIndex, 2, row.Name);
            worksheet.CreateCell(rowIndex, 3, unitTypes.GetValueOrDefault(row.UnitOf) ?? "");
            worksheet.CreateCell(rowIndex, 4, $"{row.Amount} {unitOfTypes.GetUnitOfSymbolDisplayName(row.UnitOf, row.UnitSymbol)}");
            worksheet.CreateCellCurrency(rowIndex, 5, row.Price, ActionCurrency);
            worksheet.CreateCell(rowIndex, 6, row.SupplierCount);
        }

        AddStyleToSheet(worksheet);
    }

    private void CreateWorkSheetForPackings(List<Packing> packings, XLWorkbook workbook)
    {
        var worksheet = workbook.Worksheets.Add("Empaques");
        var rowIndex  = 1;

        worksheet.CreateCell(rowIndex, 1, "Codigo",      ActionHeader);
        AddCodigoTooltip(worksheet.Cell(rowIndex, 1), "empaques");
        worksheet.CreateCell(rowIndex, 2, "Nombre",      ActionHeader);
        worksheet.CreateCell(rowIndex, 3, "Tipo",        ActionHeader);
        worksheet.CreateCell(rowIndex, 4, "Capacidad",   ActionHeader);
        worksheet.CreateCell(rowIndex, 5, "Precio",      ActionHeader);
        worksheet.CreateCell(rowIndex, 6, "Proveedores", ActionHeader);
        worksheet.SheetView.FreezeRows(1);

        foreach (var row in packings)
        {
            rowIndex++;
            worksheet.CreateCell(rowIndex, 1, row.LogicalIdNumber);
            worksheet.CreateCell(rowIndex, 2, row.Name);
            worksheet.CreateCell(rowIndex, 3, unitOfTypes.GetUnitTypes().GetValueOrDefault(row.UnitOf, row.UnitOf));
            worksheet.CreateCell(rowIndex, 4, $"{row.Capacidad} {unitOfTypes.GetUnitOfSymbolDisplayName(row.UnitOf, row.UnitSymbol)}");
            worksheet.CreateCellCurrency(rowIndex, 5, row.Price, ActionCurrency);
            worksheet.CreateCell(rowIndex, 6, row.SupplierCount);
        }

        AddStyleToSheet(worksheet);
    }

    #endregion

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static void AssignLogicalIds<T>(List<T> items, List<SupplierInfo> supplierInfos)
        where T : class
    {
        var idProp  = typeof(T).GetProperty("Id");
        var numProp = typeof(T).GetProperty("LogicalIdNumber");
        if (idProp is null || numProp is null) return;

        for (var i = 0; i < items.Count; i++)
            numProp.SetValue(items[i], i + 1);

        var lookup = items.ToDictionary(
            item => (Guid)idProp.GetValue(item)!,
            item => (int)numProp.GetValue(item)!);

        foreach (var sup in supplierInfos)
        {
            if (lookup.TryGetValue(sup.Id, out var num))
                sup.LogicalIdNumber = num;
        }
    }

    private static void AddCodigoTooltip(IXLCell cell, string entityName)
    {
        var dv = cell.AsRange().CreateDataValidation();
        dv.InputTitle       = "Codigo";
        dv.InputMessage     = $"Código temporal — úselo para relacionar esta fila con su hoja de proveedores de {entityName}.";
        dv.ShowInputMessage = true;
    }

    private static byte[] ToBytes(XLWorkbook workbook)
    {
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
