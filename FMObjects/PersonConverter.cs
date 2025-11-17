// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.PersonConverter
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;
using System.ComponentModel;
using System.Globalization;

#nullable disable
namespace FMEditorLive.FMObjects;

public class PersonConverter : ExpandableObjectConverter
{
  public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
  {
    return destinationType == typeof (Person) || base.CanConvertTo(context, destinationType);
  }

  public override object ConvertTo(
    ITypeDescriptorContext context,
    CultureInfo culture,
    object value,
    Type destinationType)
  {
    if (!(destinationType == typeof (string)) || !(value is Person))
      return base.ConvertTo(context, culture, value, destinationType);
    Person person = (Person) value;
    return (object) $"{person.ID.ToString()}: {person.FirstName} {person.LastName}";
  }
}
