// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.Contract
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;
using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (ExpandableObjectConverter))]
public class Contract
{
  private const short offTeam = 8;
  private const short offWage = 20;
  private const short offEndDate = 36;
  private const short offHappiness = 51;
  private const short offTeamStatus = 48 /*0x30*/;
  private const short offSquadNumber = 53;
  private int memAddress;

  public Contract(int MemoryAddress) => this.memAddress = MemoryAddress;

  public int Wage
  {
    get
    {
      return MainProcess.CurrencyManager.ToCurrency(MainProcess.CurrencyManager.ToSalaryView(MainProcess.ReadInt(this.memAddress + 20)));
    }
    set
    {
      MainProcess.WriteInt(this.memAddress + 20, MainProcess.CurrencyManager.FromCurrency(MainProcess.CurrencyManager.FromSalaryView(value)));
    }
  }

  public sbyte Happiness
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 51);
    set => MainProcess.WriteByte(this.memAddress + 51, (byte) value);
  }

  public DateTime EndDate
  {
    get => MainProcess.ReadDate(this.memAddress + 36);
    set => MainProcess.WriteDate(this.memAddress + 36, value);
  }

  public Team Team
  {
    get => new Team(MainProcess.ReadInt(this.memAddress + 8));
    set => MainProcess.WriteInt(this.memAddress + 8, value.MemoryAddress);
  }

  public Contract.TeamStatus TeamStat
  {
    get => (Contract.TeamStatus) MainProcess.ReadByte(this.memAddress + 48 /*0x30*/);
  }

  public byte teamStatus
  {
    set => MainProcess.WriteByte(this.memAddress + 48 /*0x30*/, value);
  }

  public sbyte SquadNumber
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 53);
    set => MainProcess.WriteByte(this.memAddress + 53, (byte) value);
  }

  public void Happy() => this.Happiness = (sbyte) 100;

  public enum TeamStatus
  {
    Null = -1, // 0xFFFFFFFF
    Indispensable = 1,
    FirstTeam = 2,
    SquadRotation = 3,
    Backup = 4,
    HotProspect = 5,
    DecentYoung = 6,
    NotNeeded = 7,
  }
}
