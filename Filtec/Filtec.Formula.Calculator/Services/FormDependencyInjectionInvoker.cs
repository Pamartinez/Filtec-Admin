using Microsoft.Extensions.DependencyInjection;

namespace Filtec.Formula.Calculator.Services
{
    public interface IFormDependencyInjectionInvoker
    {
        T GetForm<T>() where T : Form;
    }

    internal class FormDependencyInjectionInvoker(IServiceProvider serviceProvider) : IFormDependencyInjectionInvoker
    {
        public T GetForm<T>() where T : Form
        {
            var form = serviceProvider.GetRequiredService<T>();
            return form;
        }
    }
}
