// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.StaffRoles
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;
using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (ExpandableObjectConverter))]
public class StaffRoles
{
  private const short offAssistantManager = 1;
  private const short offCoach = 2;
  private const short offFitnessCoach = 6;
  private const short offGoalkeepingCoach = 5;
  private const short offManager = 0;
  private const short offPhysio = 3;
  private const short offScout = 4;
  private const short offChairman = 7;
  private const short offDirectorOfFootball = 8;
  private const short offHeadOfYouthDevelopment = 9;
  private int memAddress;

  public StaffRoles(int MemoryAddress) => this.memAddress = MemoryAddress;

  [Category("Staff Roles")]
  [DisplayName("AssistantManager")]
  public sbyte AssistantManager
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 1) / 5.0), 1.0);
    }
  }

  [Category("Staff Roles")]
  [DisplayName("Coach")]
  public sbyte Coach
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 2) / 5.0), 1.0);
    }
  }

  [DisplayName("FitnessCoach")]
  [Category("Staff Roles")]
  public sbyte FitnessCoach
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 6) / 5.0), 1.0);
    }
  }

  [Category("Staff Roles")]
  [DisplayName("GoalkeepingCoach")]
  public sbyte GoalkeepingCoach
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 5) / 5.0), 1.0);
    }
  }

  [Category("Staff Roles")]
  [DisplayName("Manager")]
  public sbyte Manager
  {
    get => (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress) / 5.0), 1.0);
  }

  [Category("Staff Roles")]
  [DisplayName("Physio")]
  public sbyte Physio
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 3) / 5.0), 1.0);
    }
  }

  [Category("Staff Roles")]
  [DisplayName("Scout")]
  public sbyte Scout
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 4) / 5.0), 1.0);
    }
  }

  [Category("Staff Roles")]
  [DisplayName("Chairman")]
  public sbyte Chairman
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 7) / 5.0), 1.0);
    }
  }

  [DisplayName("DirectorOfFootball")]
  [Category("Staff Roles")]
  public sbyte DirectorOfFootball
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 8) / 5.0), 1.0);
    }
  }

  [DisplayName("HeadOfYouthDevelopment")]
  [Category("Staff Roles")]
  public sbyte HeadOfYouthDevelopment
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 9) / 5.0), 1.0);
    }
  }
}
