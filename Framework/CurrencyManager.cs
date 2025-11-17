// Decompiled with JetBrains decompiler
// Type: FMEditorLive.Framework.CurrencyManager
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.Properties;
using System;
using System.Collections.Generic;

#nullable disable
namespace FMEditorLive.Framework;

public class CurrencyManager
{
  public CurrencyManager()
  {
    this.AvailableCurrencies = new List<Currency>();
    this.AvailableCurrencies.Add(new Currency("UK Pound", "£", 1f));
    this.AvailableCurrencies.Add(new Currency("Euro", "€", 1.15f));
    this.AvailableCurrencies.Add(new Currency("US Dollar", "$", 1.65f));
  }

  public Currency GetCurrency(string CurrencyName)
  {
    for (int index = 0; index < this.AvailableCurrencies.Count; ++index)
    {
      if (this.AvailableCurrencies[index].CurrencyName == CurrencyName)
        return this.AvailableCurrencies[index];
    }
    return this.AvailableCurrencies[0];
  }

  public void SetCurrency(string CurrencyName)
  {
    Settings.Default.SelectedCurrency = CurrencyName;
    Settings.Default.Save();
  }

  public Currency SelectedCurrency
  {
    get
    {
      try
      {
        return this.GetCurrency(Settings.Default.SelectedCurrency);
      }
      catch
      {
        return this.AvailableCurrencies[0];
      }
    }
  }

  public SalaryView SelectedSalaryView
  {
    get
    {
      try
      {
        return (SalaryView) Settings.Default.SelectedSalaryView;
      }
      catch
      {
        return SalaryView.Weekly;
      }
    }
  }

  public void SetSalaryView(SalaryView sView)
  {
    Settings.Default.SelectedSalaryView = (int) sView;
    Settings.Default.Save();
  }

  public List<Currency> AvailableCurrencies { get; private set; }

  public int ToCurrency(int AmountInUKP)
  {
    return (int) Math.Round((double) AmountInUKP * (double) this.SelectedCurrency.FactorToUKP, 0);
  }

  public int FromCurrency(int AmountInCurrency)
  {
    return (int) Math.Round((double) AmountInCurrency / (double) this.SelectedCurrency.FactorToUKP, 0);
  }

  public int ToSalaryView(int WeeklyAmount)
  {
    if (this.SelectedSalaryView == SalaryView.Monthly)
      return (int) Math.Round((double) WeeklyAmount * 4.33334493637085, 0);
    return this.SelectedSalaryView == SalaryView.Yearly ? (int) Math.Round((double) WeeklyAmount * 52.0, 0) : WeeklyAmount;
  }

  public int FromSalaryView(int ViewAmount)
  {
    if (this.SelectedSalaryView == SalaryView.Monthly)
      return (int) Math.Round((double) ViewAmount / 4.33334493637085, 0);
    return this.SelectedSalaryView == SalaryView.Yearly ? (int) Math.Round((double) ViewAmount / 52.0, 0) : ViewAmount;
  }
}
