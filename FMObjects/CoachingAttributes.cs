// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.CoachingAttributes
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;
using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (ExpandableObjectConverter))]
public class CoachingAttributes
{
  private const short offAttacking = 34;
  private const short offDefending = 35;
  private const short offFitness = 36;
  private const short offGoalkeepers = 27;
  private const short offManManagement = 30;
  private const short offMental = 37;
  private const short offPlayer = 26;
  private const short offTactical = 39;
  private const short offTechnical = 38;
  private const short offWorkingWithYoungsters = 40;
  private const short offBuyingPlayers = 14;
  private const short offHardnessOfTraining = 22;
  private const short offMindGames = 15;
  private const short offSquadRotation = 23;
  private const short offAdaptability = 2;
  private const short offDetermination = 13;
  private const short offJudgingPlayerAbility = 28;
  private const short offJudgingPlayerPotential = 29;
  private const short offLevelOfDiscipline = 4;
  private const short offMotivating = 31 /*0x1F*/;
  private const short offPhysiotherapy = 32 /*0x20*/;
  private const short offTacticalKnowledge = 33;
  private const short offBusiness = 1;
  private const short offInterference = 6;
  private const short offPatience = 9;
  private const short offResources = 11;
  private int memAddress;

  public CoachingAttributes(int MemoryAddress) => this.memAddress = MemoryAddress;

  [Category("Coaching Attribute")]
  [DisplayName("Attacking")]
  public sbyte Attacking
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 34) / 5.0), 1.0);
    }
  }

  [Category("Coaching Attribute")]
  [DisplayName("Defending")]
  public sbyte Defending
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 35) / 5.0), 1.0);
    }
  }

  [Category("Coaching Attribute")]
  [DisplayName("Fitness")]
  public sbyte Fitness
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 36) / 5.0), 1.0);
    }
  }

  [DisplayName("Goalkeepers")]
  [Category("Coaching Attribute")]
  public sbyte Goalkeepers
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 27) / 5.0), 1.0);
    }
  }

  [DisplayName("ManManagement")]
  [Category("Coaching Attribute")]
  public sbyte ManManagement
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 30) / 5.0), 1.0);
    }
  }

  [Category("Coaching Attribute")]
  [DisplayName("Mental")]
  public sbyte Mental
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 37) / 5.0), 1.0);
    }
  }

  [DisplayName("Player")]
  [Category("Coaching Attribute")]
  public sbyte Player
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 26) / 5.0), 1.0);
    }
  }

  [DisplayName("Tactical")]
  [Category("Coaching Attribute")]
  public sbyte Tactical
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 39) / 5.0), 1.0);
    }
  }

  [Category("Coaching Attribute")]
  [DisplayName("Technical")]
  public sbyte Technical
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 38) / 5.0), 1.0);
    }
  }

  [DisplayName("WorkingWithYoungsters")]
  [Category("Coaching Attribute")]
  public sbyte WorkingWithYoungsters
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 40) / 5.0), 1.0);
    }
  }

  [DisplayName("Buying Players")]
  [Category("Non Tatical Attribute")]
  public sbyte BuyingPlayer
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 14) / 5.0), 1.0);
    }
  }

  [DisplayName("Training Hardness")]
  [Category("Non Tatical Attribute")]
  public sbyte TrainingHardness
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 22) / 5.0), 1.0);
    }
  }

  [Category("Non Tatical Attribute")]
  [DisplayName("Mind Games")]
  public sbyte MindGames
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 15) / 5.0), 1.0);
    }
  }

  [Category("Non Tatical Attribute")]
  [DisplayName("Squad Rotation")]
  public sbyte SquadRotation
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 23) / 5.0), 1.0);
    }
  }

  [Category("Mental")]
  [DisplayName("Adaptability")]
  public sbyte Adaptability
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 2) / 5.0), 1.0);
    }
  }

  [DisplayName("Determination")]
  [Category("Mental")]
  public sbyte Determination
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 13) / 5.0), 1.0);
    }
  }

  [Category("Mental")]
  [DisplayName("JudgingPlayerAbility")]
  public sbyte JudgingPlayerAbility
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 28) / 5.0), 1.0);
    }
  }

  [Category("Mental")]
  [DisplayName("JudgingPlayerPotential")]
  public sbyte JudgingPlayerPotential
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 29) / 5.0), 1.0);
    }
  }

  [Category("Mental")]
  [DisplayName("LevelOfDiscipline")]
  public sbyte LevelOfDiscipline
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 4) / 5.0), 1.0);
    }
  }

  [DisplayName("Motivating")]
  [Category("Mental")]
  public sbyte Motivating
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 31 /*0x1F*/) / 5.0), 1.0);
    }
  }

  [DisplayName("Physiotherapy")]
  [Category("Mental")]
  public sbyte Physiotherapy
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 32 /*0x20*/) / 5.0), 1.0);
    }
  }

  [DisplayName("TacticalKnowledge")]
  [Category("Mental")]
  public sbyte TacticalKnowledge
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 33) / 5.0), 1.0);
    }
  }

  [Category("Chairman")]
  [DisplayName("Business")]
  public sbyte Business
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 1) / 5.0), 1.0);
    }
  }

  [DisplayName("Interference")]
  [Category("Chairman")]
  public sbyte Interference
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 6) / 5.0), 1.0);
    }
  }

  [Category("Chairman")]
  [DisplayName("Patience")]
  public sbyte Patience
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 9) / 5.0), 1.0);
    }
  }

  [Category("Chairman")]
  [DisplayName("Resources")]
  public sbyte Resources
  {
    get
    {
      return (sbyte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 11) / 5.0), 1.0);
    }
  }
}
