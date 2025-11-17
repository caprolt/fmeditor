// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.NumericUpDownTypeConverter
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;
using System.ComponentModel;
using System.Globalization;

#nullable disable
namespace FMEditorLive.FMObjects;

public class NumericUpDownTypeConverter : TypeConverter
{
  public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) => true;

  public override object ConvertFrom(
    ITypeDescriptorContext context,
    CultureInfo culture,
    object value)
  {
    try
    {
      Decimal result;
      if (!Decimal.TryParse(value is string ? value as string : Convert.ChangeType(value, context.PropertyDescriptor.PropertyType).ToString(), out result))
        result = 1M;
      MinMaxAttribute attribute = (MinMaxAttribute) context.PropertyDescriptor.Attributes[typeof (MinMaxAttribute)];
      if (attribute != null)
        result = attribute.PutInRange((object) result);
      return Convert.ChangeType((object) result, context.PropertyDescriptor.PropertyType);
    }
    catch
    {
      return base.ConvertFrom(context, culture, value);
    }
  }

  public override object ConvertTo(
    ITypeDescriptorContext context,
    CultureInfo culture,
    object value,
    Type destinationType)
  {
    try
    {
      return destinationType == typeof (string) ? (object) Convert.ChangeType(value, context.PropertyDescriptor.PropertyType).ToString() : Convert.ChangeType(value, destinationType);
    }
    catch
    {
    }
    return base.ConvertTo(context, culture, value, destinationType);
  }
}
