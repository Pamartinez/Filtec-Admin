using System;
using System.ComponentModel;

internal class ColorWithAlphaTypeConverter : ExpandableObjectConverter
{

    public override bool CanConvertTo(ITypeDescriptorContext context, Type destType)
    {
        return ReferenceEquals(destType, typeof(string)) || base.CanConvertTo(context, destType);
    }

    public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destType)
    {
        return ReferenceEquals(destType, typeof(string)) ? "My color" : base.ConvertTo(context, culture, value, destType);
    }
}