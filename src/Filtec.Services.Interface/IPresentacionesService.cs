using Filtec.Models;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Services.Interface;

/// <summary>
/// Adds nothing to <see cref="IBaseServiceWitTags{T}"/> on purpose. It used to declare a
/// <c>GetEnrichedAsync</c>, but <c>PresentacionesService</c> overrides <c>GetAsync</c> to run the same
/// price math, so the two were one operation under two names. The interface remains as the named
/// contract this module is registered and injected by.
/// </summary>
public interface IPresentacionesService : IBaseServiceWitTags<Presentacion>;
