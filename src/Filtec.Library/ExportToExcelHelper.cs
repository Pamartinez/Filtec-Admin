using System.Globalization;
using ClosedXML.Excel;

namespace Filtec.Library;

public static class ExportToExcelHelper
{
    public static void CreateCell(this IXLWorksheet worksheet, int row, int column, string value, Action<IXLCell> action = null)
    {
        var cell = worksheet.Cell(row, column);
        cell.Value = value;
        action?.Invoke(cell);
    }

    public static void CreateCell(this IXLWorksheet worksheet, int row, int column, int value, Action<IXLCell> action = null)
    {
        var cell = worksheet.Cell(row, column);
        cell.Value = value;
        action?.Invoke(cell);
    }
    public static void CreateCell(this IXLWorksheet worksheet, int row, int column, decimal value, Action<IXLCell> action = null)
    {
        var cell = worksheet.Cell(row, column);
        cell.Value = value;
        action?.Invoke(cell);
    }
    public static void CreateCell(this IXLWorksheet worksheet, int row, int column, double value, Action<IXLCell> action = null)
    {
        var cell = worksheet.Cell(row, column);
        cell.Value = value;
        action?.Invoke(cell);
    }

    public static void CreateCellCurrency(this IXLWorksheet worksheet, int row, int column, double value, Action<IXLCell> action = null)
    {
        var decimalValue = (decimal)value;
        var decimalPlaces = GetDecimalPlaces(decimalValue);
        worksheet.CreateCellCurrency(row, column, decimalValue, decimalPlaces, action);
    }

    public static void CreateCellCurrency(this IXLWorksheet worksheet, int row, int column, double value, int numberOfDecimals, Action<IXLCell> action = null)
    {
        var currencySymbol = Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencySymbol;

        var cell = worksheet.Cell(row, column);
        cell.Value = value;
        var format = "#,##" + (numberOfDecimals == 0 ? "0" : $"0.{new string('0', numberOfDecimals)} ");
        cell.Style.NumberFormat.Format = $"\"{currencySymbol}\"{format}";  // Apply percentage format
        action?.Invoke(cell);
    }

    public static void CreateCellCurrency(this IXLWorksheet worksheet, int row, int column, decimal value, int numberOfDecimals, Action<IXLCell> action = null)
    {
        var currencySymbol = Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencySymbol;

        var cell = worksheet.Cell(row, column);
        cell.Value = value;
        var format = "#,##" + (numberOfDecimals == 0 ? "0" : $"0.{new string('0', numberOfDecimals)} ");
        cell.Style.NumberFormat.Format = $"\"{currencySymbol}\"{format}"  ;  // Apply percentage format
        action?.Invoke(cell);
    }

    /// <summary>
    /// Writes a live Excel formula (A1 style, e.g. "=B5/D5") into a cell so the workbook
    /// recalculates when the user edits inputs. Pass a currency/number/percentage action to style it.
    /// </summary>
    public static void CreateCellFormula(this IXLWorksheet worksheet, int row, int column, string formulaA1, Action<IXLCell> action = null)
    {
        var cell = worksheet.Cell(row, column);
        cell.FormulaA1 = formulaA1;
        action?.Invoke(cell);
    }

    /// <summary>Writes a live Excel formula and applies the current culture's currency number format.</summary>
    public static void CreateCellFormulaCurrency(this IXLWorksheet worksheet, int row, int column, string formulaA1, int numberOfDecimals = 2, Action<IXLCell> action = null)
    {
        var currencySymbol = Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencySymbol;
        var cell = worksheet.Cell(row, column);
        cell.FormulaA1 = formulaA1;
        var format = "#,##" + (numberOfDecimals == 0 ? "0" : $"0.{new string('0', numberOfDecimals)} ");
        cell.Style.NumberFormat.Format = $"\"{currencySymbol}\"{format}";
        action?.Invoke(cell);
    }

    public static void CreateCellPercentage(this IXLWorksheet worksheet, int row, int column, decimal value, Action<IXLCell> action = null)
    {
        var decimalPlaces = GetDecimalPlaces(value);
        var cell = worksheet.Cell(row, column);
        cell.Value = value / 100;  // Convert 1% to 0.01
        cell.Style.NumberFormat.Format = decimalPlaces == 0 ? "0%" : $"0.{new string('0', decimalPlaces)}%";  // Apply percentage format
        action?.Invoke(cell);
    }

    private static int GetDecimalPlaces(decimal value)
    {
        var valueStr = value.ToString(CultureInfo.InvariantCulture);
        if (valueStr.Contains("."))
            return valueStr.Split('.')[1].Length; // Count digits after decimal point
        return 0; // No decimal placessdasdasdasdasdasd
        // 
    }
}

public class ExportBase
{
    protected Action<IXLCell> ActionHeaderSecondHeader = cell =>
    {
        cell.Style.Font.Bold = true;
        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
    };

    protected Action<IXLCell> ActionHeader = cell =>
    {
        cell.Style.Font.Bold = true;
        cell.Style.Font.Italic = true;
        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
    };


    protected Action<IXLCell> ActionCurrency = cell => { cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right; };
    protected Action<IXLCell> ActionTop = cell => { cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top; };
    protected void AddStyleToSheet(IXLWorksheet worksheet)
    {
        // Remove manual AutoFilter before creating a table
        var range = worksheet.RangeUsed(); // Detects the used range
        range.SetAutoFilter(false); // Disables existing AutoFilter

        // Apply Table Formatting
        var table = range.CreateTable(); // Converts range into a table
        table.Theme = XLTableTheme.TableStyleMedium9; // Apply a predefined Excel table style
        table.ShowAutoFilter = false; // Enable filtering in the table
        table.ShowRowStripes = true; // Enable alternating row colors for readability

        // Set outline summary row above the detail rows
        worksheet.Outline.SummaryVLocation = XLOutlineSummaryVLocation.Top;
        // worksheet.Outline.SummaryHLocation = XLOutlineSummaryHLocation.Right;

        // Adjust column widths for better visibility
        worksheet.Columns().AdjustToContents();

        worksheet.Protect("LeonardoPaniagua")
            .AllowElement(XLSheetProtectionElements.FormatColumns)
            .AllowElement(XLSheetProtectionElements.FormatRows)
            .AllowElement(XLSheetProtectionElements.SelectEverything)
            .AllowElement(XLSheetProtectionElements.Sort)
            .AllowElement(XLSheetProtectionElements.AutoFilter);
    }

    protected void Export(string savePath, Action<XLWorkbook> action)
    {
        using (var workbook = new XLWorkbook())
        {
            action.Invoke(workbook);
            workbook.SaveAs(savePath);
        }
    }
}