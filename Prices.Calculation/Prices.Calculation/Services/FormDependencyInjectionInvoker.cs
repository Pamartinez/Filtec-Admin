using Microsoft.Extensions.DependencyInjection;

namespace Prices.Calculation.Services
{
    public interface IFormDependencyInjectionInvoker
    {
        T GetForm<T>() where T : Form;
    }

    internal class FormDependencyInjectionInvoker(IServiceProvider serviceProvider, IIconSetUp iconSetUp) : IFormDependencyInjectionInvoker
    {
        public T GetForm<T>() where T : Form
        {
            var form = serviceProvider.GetRequiredService<T>();
            var icon = iconSetUp.GetIcon();
            if (icon is not null)
            {
                form.Icon = icon;
            }

            return form;
        }
    }
}
