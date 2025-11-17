// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.MinMaxAttribute
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;

#nullable disable
namespace FMEditorLive.FMObjects;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class MinMaxAttribute : Attribute
{
  public Decimal Min { get; private set; }

  public Decimal Max { get; private set; }

  public Decimal Increment { get; private set; }

  public int DecimalPlaces { get; private set; }

  public MinMaxAttribute(int min, int max, int increment, int decimalPlaces)
  {
    this.Min = (Decimal) min;
    this.Max = (Decimal) max;
    this.Increment = (Decimal) increment;
    this.DecimalPlaces = decimalPlaces;
  }

  public bool IsInRange(object value)
  {
    Decimal num = (Decimal) Convert.ChangeType(value, typeof (Decimal));
    return num <= this.Max && num >= this.Min;
  }

  public Decimal PutInRange(object value)
  {
    Decimal num = (Decimal) Convert.ChangeType(value, typeof (Decimal));
    if (num > this.Max)
      num = this.Max;
    else if (num < this.Min)
      num = this.Min;
    return num;
  }
}
