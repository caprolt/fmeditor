// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.Finances
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (ExpandableObjectConverter))]
public class Finances
{
  private const short offClassType = 0;
  private const short offBalance = 12;
  private const short offFinancesType = 16 /*0x10*/;
  private const short offTransferBudget = 64 /*0x40*/;
  private const short offTransferBudgetRemaining = 60;
  private const short offCorpFacilities = 1177;
  private const short offPayrollBudget = 112 /*0x70*/;
  private const short offMaxWage = 116;
  private int memAddress;

  public Finances(int MemoryAddress) => this.memAddress = MemoryAddress;

  public int ClassType => (int) MainProcess.ReadShort(this.memAddress);

  public int Balance
  {
    get => MainProcess.CurrencyManager.ToCurrency(MainProcess.ReadBalance(this.memAddress + 12));
    set
    {
      MainProcess.WriteBalance(this.memAddress + 12, MainProcess.CurrencyManager.FromCurrency(value));
    }
  }

  public bool ActiveFinances => true;

  public int TransferBudget
  {
    get
    {
      return this.ActiveFinances ? MainProcess.CurrencyManager.ToCurrency(MainProcess.ReadInt(this.memAddress + 64 /*0x40*/)) : 0;
    }
    set
    {
      if (!this.ActiveFinances)
        return;
      MainProcess.WriteInt(this.memAddress + 64 /*0x40*/, MainProcess.CurrencyManager.FromCurrency(value));
    }
  }

  public int TransferBudgetRemain
  {
    get
    {
      return this.ActiveFinances ? MainProcess.CurrencyManager.ToCurrency(MainProcess.ReadInt(this.memAddress + 60)) : 0;
    }
    set
    {
      if (!this.ActiveFinances)
        return;
      MainProcess.WriteInt(this.memAddress + 60, MainProcess.CurrencyManager.FromCurrency(value));
    }
  }

  public int PayrollBudget
  {
    get
    {
      return !this.ActiveFinances ? 0 : MainProcess.CurrencyManager.ToSalaryView(MainProcess.CurrencyManager.ToCurrency(MainProcess.ReadInt(this.memAddress + 112 /*0x70*/)));
    }
    set
    {
      if (!this.ActiveFinances)
        return;
      MainProcess.WriteInt(this.memAddress + 112 /*0x70*/, MainProcess.CurrencyManager.FromSalaryView(MainProcess.CurrencyManager.FromCurrency(value)));
    }
  }

  public int MaxWage
  {
    get
    {
      return !this.ActiveFinances ? 0 : MainProcess.CurrencyManager.ToSalaryView(MainProcess.CurrencyManager.ToCurrency(MainProcess.ReadInt(this.memAddress + 116)));
    }
    set
    {
      if (!this.ActiveFinances)
        return;
      MainProcess.WriteInt(this.memAddress + 116, MainProcess.CurrencyManager.FromSalaryView(MainProcess.CurrencyManager.FromCurrency(value)));
    }
  }

  public byte CorpFacilities
  {
    get => MainProcess.ReadByte(this.memAddress + 1177);
    set => MainProcess.WriteByte(this.memAddress + 1177, value);
  }
}
