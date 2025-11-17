// Decompiled with JetBrains decompiler
// Type: FMEditorLive.Framework.Currency
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

#nullable disable
namespace FMEditorLive.Framework;

public class Currency
{
  public string CurrencyName { get; private set; }

  public string CurrencySymbol { get; private set; }

  public float FactorToUKP { get; private set; }

  public Currency(string CurrencyName, string CurrencySymbol, float FactorToUKP)
  {
    this.CurrencyName = CurrencyName;
    this.CurrencySymbol = CurrencySymbol;
    this.FactorToUKP = FactorToUKP;
  }
}
