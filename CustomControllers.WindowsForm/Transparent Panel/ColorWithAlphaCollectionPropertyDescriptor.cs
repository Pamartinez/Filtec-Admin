using System;
using System.ComponentModel;

internal class ColorWithAlphaCollectionPropertyDescriptor : PropertyDescriptor
{

    private readonly ColorWithAlphaCollection _collection;

    private readonly int _index = -1;
    public ColorWithAlphaCollectionPropertyDescriptor(ColorWithAlphaCollection collection, int index)
        : base("#" + index, null)
    {
        _collection = collection;
        _index = index;
    }

    public override bool CanResetValue(object component)
    {
        return true;
    }

    public override Type ComponentType
    {
        get { return _collection.GetType(); }
    }

    public override object GetValue(object component)
    {
        return _collection[_index];
    }

    public override bool IsReadOnly
    {
        get { return false; }
    }

    public override Type PropertyType
    {
        get { return _collection[_index].GetType(); }
    }


    public override void ResetValue(object component)
    {
    }


    public override void SetValue(object component, object value)
    {
    }

    public override bool ShouldSerializeValue(object component)
    {
        return true;
    }

    public override AttributeCollection Attributes
    {
        get { return new AttributeCollection(null); }
    }

    public override string DisplayName
    {
        get
        {
            return "Color " + _index;
        }
    }

    public override string Description
    {
        get { return "Defines a color with an alpha level (0-255). 0 being transparent and 255 being full opaque"; }
    }

    public override string Name
    {
        get { return "#" + _index; }
    }

}
