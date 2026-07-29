using Filtec.Models;

namespace Filtec.Services;

/// <summary>
/// Pure payroll ("Planilla") math for a date range, in days. Kept free of ClosedXML/UI so it can
/// be unit-tested directly. The Admin export layer turns these rows into a worksheet with live
/// Excel formulas.
/// </summary>
public static class PlanillaCalculator
{
    /// <summary>Standard CCSS worker deduction (10.83%).</summary>
    public const decimal StandardCcssRate = 0.1083m;

    /// <summary>Reduced CCSS worker deduction (6.5%).</summary>
    public const decimal ReducedCcssRate = 0.065m;

    /// <summary>One employee's payroll inputs for the period.</summary>
    public sealed record PlanillaRow(
        string Name,
        string? Cedula,
        string? Celular,
        DateTime? HireDate,
        decimal Salary,
        decimal AbsenceDays,
        decimal WorkedDays,
        bool ReducedCcss)
    {
        /// <summary>The CCSS rate applied to this employee.</summary>
        public decimal CcssRate => ReducedCcss ? ReducedCcssRate : StandardCcssRate;
    }

    /// <summary>Total calendar days in the inclusive range (all days, weekends included).</summary>
    public static int CountDays(DateTime from, DateTime to)
    {
        if (to.Date < from.Date) return 0;
        return (to.Date - from.Date).Days + 1;
    }

    /// <summary>
    /// Builds one row per employee who was employed during any part of the period, ordered by name.
    /// Inclusion and <see cref="PlanillaRow.WorkedDays"/> are driven by the employee's hire/exit
    /// window (not the <c>IsActive</c> flag): an employee who left mid-period is still pulled in,
    /// with worked days prorated to the days actually worked (period start → exit date). Likewise a
    /// mid-period hire counts only from the hire date. Absences are summed within that same window.
    /// </summary>
    public static List<PlanillaRow> BuildRows(
        IEnumerable<Employee> employees, IEnumerable<Ausencia> ausencias, DateTime from, DateTime to)
    {
        var absencesByEmployee = ausencias
            .GroupBy(a => a.EmployeeId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var rows = new List<PlanillaRow>();

        foreach (var e in employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName))
        {
            // An inactive employee with no exit date can't be placed in time → treat as gone.
            if (!e.IsActive && e.ExitDate is null) continue;

            // Effective employment window clamped to the pay period.
            var windowStart = e.HireDate is { } hire && hire.Date > from.Date ? hire.Date : from.Date;
            var windowEnd   = e.ExitDate is { } exit && exit.Date < to.Date   ? exit.Date : to.Date;

            var periodDays = CountDays(windowStart, windowEnd);
            if (periodDays == 0) continue; // not employed during the period (left before / hired after)

            var absenceDays = absencesByEmployee.TryGetValue(e.Id, out var list)
                ? list.Where(a => a.Date.Date >= windowStart && a.Date.Date <= windowEnd).Sum(a => a.Days)
                : 0m;

            rows.Add(new PlanillaRow(
                e.ComposeName(),
                e.Cedula,
                e.Celular,
                e.HireDate,
                e.Salary,
                absenceDays,
                periodDays - absenceDays,
                e.ReducedCcss));
        }

        return rows;
    }
}
