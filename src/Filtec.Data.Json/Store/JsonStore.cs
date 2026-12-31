using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Text.Unicode;
using Filtec.Models;
using Filtec.Models.BaseItems;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Json.Store;

/// <summary>
/// The only code that touches the data files. Every operation reads from disk under one lock, so callers
/// always get fresh copies (as they would from SQL). The lock is per process: one app instance per folder.
/// </summary>
internal sealed class JsonStore(string folder, ILogger<JsonStore> logger)
{
    private static readonly Dictionary<Type, string> Files = new()
    {
        [typeof(SearchTag)]    = "searchtags.json",
        [typeof(Supplier)]     = "suppliers.json",
        [typeof(Material)]     = "materiales.json",
        [typeof(Formula)]      = "formulas.json",
        [typeof(Product)]      = "productos.json",
        [typeof(Packing)]      = "empaques.json",
        [typeof(Presentacion)] = "presentaciones.json",
        [typeof(Employee)]     = "empleados.json",
        [typeof(UserAccount)]  = "useraccounts.json",
        [typeof(Ausencia)]     = "ausencias.json",
    };

    // What SQL has no column for. Persisting these would make the two backends answer differently,
    // and Employee.Account would copy a password into the employee file.
    private static readonly Dictionary<Type, string[]> NotStored = new()
    {
        [typeof(Employee)]        = [nameof(Employee.Name), nameof(Employee.Account)],
        [typeof(Ausencia)]        = [nameof(Ausencia.EmployeeName)],
        [typeof(Material)]        = [nameof(Material.LogicalIdNumber)],
        [typeof(Packing)]         = [nameof(Packing.LogicalIdNumber)],
        [typeof(Product)]         = [nameof(Product.LogicalIdNumber), nameof(Product.SalePrice), nameof(Product.UnitPrice)],
        [typeof(MaterialItem)]    = [nameof(MaterialItem.Price), nameof(MaterialItem.Name), nameof(MaterialItem.UnitOf)],
        [typeof(DiscountItem)]    = [nameof(DiscountItem.Price)],
        [typeof(SupplierContact)] = [nameof(SupplierContact.IsUpdate)],
        [typeof(Presentacion)]    =
        [
            nameof(Presentacion.CostoFormula), nameof(Presentacion.CostoEmpaque), nameof(Presentacion.SalePrice),
            nameof(Presentacion.FormulaNombre), nameof(Presentacion.PackingDisplay), nameof(Presentacion.CostingError),
        ],
    };

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { StripNotStored } },
    };

    private readonly Lock _gate = new();

    /// <summary>Throws when a file cannot be read: an empty list would be overwritten by the next save.</summary>
    public TResult Read<TResult>(Func<JsonSession, TResult> query)
    {
        lock (_gate)
        {
            try
            {
                return query(new JsonSession(this));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Reading the JSON store in {Folder} failed", folder);
                throw;
            }
        }
    }

    public List<T> Load<T>() where T : BaseItem => Read(session => session.Table<T>());

    /// <summary>Saves the tables the change marked as modified. Returns false on failure, like the SQL handlers.</summary>
    public bool Write(Action<JsonSession> change)
    {
        lock (_gate)
        {
            try
            {
                var session = new JsonSession(this);
                change(session);
                session.Commit();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Writing the JSON store in {Folder} failed", folder);
                return false;
            }
        }
    }

    internal string PathOf(Type type) => Path.Combine(folder, Files[type]);

    internal List<T> ReadFile<T>()
    {
        var path = PathOf(typeof(T));
        return File.Exists(path)
            ? JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), Options)
                ?? throw new InvalidDataException($"{path} does not contain a list.")
            : [];
    }

    internal static string Serialize<T>(List<T> items) => JsonSerializer.Serialize(items, Options);

    private static void StripNotStored(JsonTypeInfo info)
    {
        var names = NotStored.GetValueOrDefault(info.Type, []);

        for (var i = info.Properties.Count - 1; i >= 0; i--)
        {
            // Get-only properties are computed from the stored ones.
            var property = info.Properties[i];
            if (property.Set is null || names.Contains(property.Name)) info.Properties.RemoveAt(i);
        }
    }
}
