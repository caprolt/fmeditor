// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.GenericClub
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (GenericClubConverter))]
public class GenericClub(int MemoryAddress) : GenericObject(MemoryAddress)
{
  private const short offName = 104;
  private const short offKits = 100;
  private const short offTeams = 16 /*0x10*/;
  private const short offJuniorCoaching = 188;
  private const short offClubDetail = 100;
  private const short offClubDetailSecond = 132;
  private const short offMaxAttendance = 64 /*0x40*/;
  private const short offMinAttendance = 60;
  private const short offAvgAttendance = 56;

  [DisplayName("Club Name")]
  [Category("Information")]
  public override string Name
  {
    get
    {
      try
      {
        return MainProcess.ReadString(MainProcess.ReadInt(this.memAddress + 104));
      }
      catch
      {
        return "[Game Closed]";
      }
    }
  }

  [Category("Details")]
  public short Reputation
  {
    get => this.Teams.Length > 0 ? this.Teams[0].Reputation : (short) 0;
    set
    {
      if (this.Teams.Length <= 0)
        return;
      this.Teams[0].Reputation = value;
    }
  }

  [DisplayName("Junior Coaching")]
  public sbyte JuniorCoaching
  {
    get => (sbyte) MainProcess.ReadByte(MainProcess.ReadInt(this.memAddress + 132) + 188);
    set => MainProcess.WriteByte(MainProcess.ReadInt(this.memAddress + 132) + 188, (byte) value);
  }

  [DisplayName("Attendance")]
  public int MaxAttendance
  {
    get => MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + 100) + 64 /*0x40*/);
    set => MainProcess.WriteInt(MainProcess.ReadInt(this.memAddress + 100) + 64 /*0x40*/, value);
  }

  [DisplayName("Attendance")]
  public int MinAttendance
  {
    get => MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + 100) + 60);
    set => MainProcess.WriteInt(MainProcess.ReadInt(this.memAddress + 100) + 60, value);
  }

  [DisplayName("Attendance")]
  public int AvgAttendance
  {
    get => MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + 100) + 56);
    set => MainProcess.WriteInt(MainProcess.ReadInt(this.memAddress + 100) + 56, value);
  }

  [Category("Teams")]
  public Team[] Teams
  {
    get
    {
      int length = (MainProcess.ReadInt(this.memAddress + 16 /*0x10*/ + 4) - MainProcess.ReadInt(this.memAddress + 16 /*0x10*/)) / 4;
      Team[] teams = new Team[length];
      for (int index = 0; index < length; ++index)
        teams[index] = new Team(MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + 16 /*0x10*/) + index * 4));
      return teams;
    }
  }

  public int WhatIsHere(int offset) => MainProcess.ReadInt(this.memAddress + offset);

  [Category("Appearance")]
  public Kit[] Kits
  {
    get
    {
      int num = MainProcess.ReadInt(this.memAddress + 100);
      int length = (MainProcess.ReadInt(num + 100 + 4) - MainProcess.ReadInt(num + 100)) / 4;
      Kit[] kits = new Kit[length];
      for (int index = 0; index < length; ++index)
        kits[index] = new Kit(MainProcess.ReadInt(MainProcess.ReadInt(num + 100) + index * 4));
      return kits;
    }
  }

  [Category("Appearance")]
  public Kit MainKit
  {
    get
    {
      Kit kit = (Kit) null;
      for (int index = 0; index < this.Kits.Length; ++index)
      {
        if (this.Kits[index].KitType == KitType.Home && this.Kits[index].RecordType == KitRecordType.Shirt && this.Kits[index].OutfieldPlayer)
          kit = this.Kits[index];
      }
      return kit ?? new Kit(0);
    }
  }

  [Category("Appearance")]
  public Kit TextKit
  {
    get
    {
      for (int index = 0; index < this.Kits.Length; ++index)
      {
        if (this.Kits[index].KitType == KitType.Home && this.Kits[index].RecordType == KitRecordType.Text)
          return this.Kits[index];
      }
      return this.MainKit;
    }
  }

  public override string ToString() => this.Name;
}
