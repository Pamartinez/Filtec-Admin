using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.Interface;
using Services.BaseServices;

namespace Filtec.Services;

internal class SuppliersServices(ISuppliersHandler handler)
    : BaseServiceWitTags<Supplier, ISuppliersHandler>(handler), ISuppliersServices
{
}