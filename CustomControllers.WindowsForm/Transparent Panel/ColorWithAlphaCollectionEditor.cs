using System;
using System.ComponentModel;
using System.ComponentModel.Design;

internal class ColorWithAlphaCollectionEditor : CollectionEditor
{

    private CollectionForm _cfForm;
    public ColorWithAlphaCollectionEditor(Type type)
        : base(type)
    {
    }

    protected override CollectionForm CreateCollectionForm()
    {
        _cfForm = base.CreateCollectionForm();
        return _cfForm;
    }

    public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
    {
        if ((_cfForm is not null) && _cfForm.Visible)
        {
            return new ColorWithAlphaCollectionEditor(CollectionType);
        }
        return base.EditValue(context, provider, value);
    }
}