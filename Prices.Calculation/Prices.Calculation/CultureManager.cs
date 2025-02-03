using System.ComponentModel;

namespace Prices.Calculation
{
    public static class CultureManager
    {
        public static void ChangeCulture(Form form)
        {
            var resources = new ComponentResourceManager(form.GetType());
            ChangeCulture(resources, form.Controls);
            resources.ApplyResources(form, "$this");
        }

        private static void ChangeCulture(ComponentResourceManager resources, Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                resources.ApplyResources(control, control.Name);
                if (control.Controls.Count > 0)
                {
                    ChangeCulture(resources, control.Controls);
                }

                if (control is Form form)
                {
                    ChangeCulture(form);
                }

                if (control is DataGridView grid)
                {
                    foreach (DataGridViewColumn column in grid.Columns)
                    {
                        resources.ApplyResources(column, column.Name);
                    }
                }
            }
        }
    }
}
