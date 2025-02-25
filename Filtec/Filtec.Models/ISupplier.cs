namespace Filtec.Models;

public interface ISupplier
{
    string Name { get; set; }
    string LogicalId { get; }
    int LogicalIdNumber { get; set; }
}