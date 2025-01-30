namespace Services.Interface
{
    public interface IFormulasService : IBaseService<Models.Formula>
    {
        List<Models.Formula> GetListWithPrices(HashSet<string> tags);
    }
}