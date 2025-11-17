// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.PlayingAttributes
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;
using System.Collections.Generic;
using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (ExpandableObjectConverter))]
public class PlayingAttributes
{
  private const short offGK = 0;
  private const short offSW = 1;
  private const short offDL = 2;
  private const short offDC = 3;
  private const short offDR = 4;
  private const short offDM = 5;
  private const short offML = 6;
  private const short offMC = 7;
  private const short offMR = 8;
  private const short offAML = 9;
  private const short offAMC = 10;
  private const short offAMR = 11;
  private const short offFC = 12;
  private const short offWBL = 13;
  private const short offWBR = 14;
  private const short offCrossing = 15;
  private const short offDribbling = 16 /*0x10*/;
  private const short offFinishing = 17;
  private const short offHeading = 18;
  private const short offLongShots = 19;
  private const short offMarking = 20;
  private const short offOffTheBall = 21;
  private const short offPassing = 22;
  private const short offPenaltyTaking = 23;
  private const short offTackling = 24;
  private const short offCreativity = 25;
  private const short offHandling = 26;
  private const short offAerialAbility = 27;
  private const short offCommandOfArea = 28;
  private const short offCommunication = 29;
  private const short offKicking = 30;
  private const short offThrowing = 31 /*0x1F*/;
  private const short offAnticipation = 32 /*0x20*/;
  private const short offDecisions = 33;
  private const short offOneOnOnes = 34;
  private const short offPositioning = 35;
  private const short offReflexes = 36;
  private const short offFirstTouch = 37;
  private const short offTechnique = 38;
  private const short offLeftFoot = 39;
  private const short offRightFoot = 40;
  private const short offFlair = 41;
  private const short offCorners = 42;
  private const short offTeamwork = 43;
  private const short offWorkRate = 44;
  private const short offLongThrows = 45;
  private const short offEccentricity = 46;
  private const short offRushingOut = 47;
  private const short offTendencyToPunch = 48 /*0x30*/;
  private const short offAcceleration = 49;
  private const short offFreeKickTaking = 50;
  private const short offStrength = 51;
  private const short offStamina = 52;
  private const short offPace = 53;
  private const short offJumping = 54;
  private const short offInfluence = 55;
  private const short offDirtiness = 56;
  private const short offBalance = 57;
  private const short offBravery = 58;
  private const short offConsistency = 59;
  private const short offAggresion = 60;
  private const short offAgility = 61;
  private const short offImportantMatches = 62;
  private const short offInjuryProneness = 63 /*0x3F*/;
  private const short offVersatility = 64 /*0x40*/;
  private const short offNaturalFitness = 65;
  private const short offDetermination = 66;
  private const short offComposure = 67;
  private const short offConcentration = 68;
  private int memAddress;

  public PlayingAttributes(int MemoryAddress) => this.memAddress = MemoryAddress;

  [DisplayName("Goalkeeper")]
  [Category("fmelPosition")]
  public sbyte GK
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress);
    set => MainProcess.WriteByte(this.memAddress, (byte) value);
  }

  [DisplayName("Sweeper")]
  [Category("fmelPosition")]
  public sbyte SW
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 1);
    set => MainProcess.WriteByte(this.memAddress + 1, (byte) value);
  }

  [Category("fmelPosition")]
  [DisplayName("Defender Left")]
  public sbyte DL
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 2);
    set => MainProcess.WriteByte(this.memAddress + 2, (byte) value);
  }

  [Category("fmelPosition")]
  [DisplayName("Defender Center")]
  public sbyte DC
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 3);
    set => MainProcess.WriteByte(this.memAddress + 3, (byte) value);
  }

  [DisplayName("Defender Right")]
  [Category("fmelPosition")]
  public sbyte DR
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 4);
    set => MainProcess.WriteByte(this.memAddress + 4, (byte) value);
  }

  [Category("fmelPosition")]
  [DisplayName("Defensive Midfielder")]
  public sbyte DM
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 5);
    set => MainProcess.WriteByte(this.memAddress + 5, (byte) value);
  }

  [Category("fmelPosition")]
  [DisplayName("Midfielder Left")]
  public sbyte ML
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 6);
    set => MainProcess.WriteByte(this.memAddress + 6, (byte) value);
  }

  [Category("fmelPosition")]
  [DisplayName("Midfielder Center")]
  public sbyte MC
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 7);
    set => MainProcess.WriteByte(this.memAddress + 7, (byte) value);
  }

  [DisplayName("Midfielder Right")]
  [Category("fmelPosition")]
  public sbyte MR
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 8);
    set => MainProcess.WriteByte(this.memAddress + 8, (byte) value);
  }

  [Category("fmelPosition")]
  [DisplayName("Attacking Midfielder Left")]
  public sbyte AML
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 9);
    set => MainProcess.WriteByte(this.memAddress + 9, (byte) value);
  }

  [Category("fmelPosition")]
  [DisplayName("Attacking Midfielder Center")]
  public sbyte AMC
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 10);
    set => MainProcess.WriteByte(this.memAddress + 10, (byte) value);
  }

  [DisplayName("Attacking Midfielder Right")]
  [Category("fmelPosition")]
  public sbyte AMR
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 11);
    set => MainProcess.WriteByte(this.memAddress + 11, (byte) value);
  }

  [Category("fmelPosition")]
  [DisplayName("Striker")]
  public sbyte ST
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 12);
    set => MainProcess.WriteByte(this.memAddress + 12, (byte) value);
  }

  [Category("fmelPosition")]
  [DisplayName("Wing Back Left")]
  public sbyte WBL
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 13);
    set => MainProcess.WriteByte(this.memAddress + 13, (byte) value);
  }

  [DisplayName("Wing Back Right")]
  [Category("fmelPosition")]
  public sbyte WBR
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 14);
    set => MainProcess.WriteByte(this.memAddress + 14, (byte) value);
  }

  public bool isGK => this.GK == (sbyte) 20;

  public string Position
  {
    get
    {
      List<string> stringList1 = new List<string>();
      List<string> stringList2 = new List<string>();
      foreach (PropertyDescriptor property in new ExpandableObjectConverter().GetProperties((object) this))
      {
        if (property.Category == "fmelPosition" && (sbyte) property.GetValue((object) this) == (sbyte) 20)
          stringList1.Add(property.DisplayName);
        else if (property.Category == "fmelPosition" && (sbyte) property.GetValue((object) this) >= (sbyte) 15)
          stringList2.Add(property.Name);
      }
      string position = stringList1[0];
      for (int index = 1; index < stringList1.Count; ++index)
        position = $"{position}, {stringList1[index]}";
      if (stringList2.Count > 0)
      {
        position = $"{position} / {stringList2[0]}";
        for (int index = 1; index < stringList2.Count; ++index)
          position = $"{position}, {stringList2[index]}";
      }
      return position;
    }
  }

  public string ShortPosition
  {
    get
    {
      List<string> stringList1 = new List<string>();
      List<string> stringList2 = new List<string>();
      foreach (PropertyDescriptor property in new ExpandableObjectConverter().GetProperties((object) this))
      {
        if (property.Category == "fmelPosition" && (sbyte) property.GetValue((object) this) == (sbyte) 20)
          stringList1.Add(property.Name);
        else if (property.Category == "fmelPosition" && (sbyte) property.GetValue((object) this) >= (sbyte) 15)
          stringList2.Add(property.Name);
      }
      string shortPosition = stringList1[0];
      for (int index = 1; index < stringList1.Count; ++index)
        shortPosition = $"{shortPosition}, {stringList1[index]}";
      if (stringList2.Count > 0)
      {
        shortPosition = $"{shortPosition} / {stringList2[0]}";
        for (int index = 1; index < stringList2.Count; ++index)
          shortPosition = $"{shortPosition}, {stringList2[index]}";
      }
      return shortPosition;
    }
  }

  [Category("Technical")]
  public byte Crossing
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 15) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 15, (byte)(value * 5));
  }

  [Category("Technical")]
  public byte Dribbling
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 16 /*0x10*/) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 16 /*0x10*/, (byte)(value * 5));
  }

  [Category("Technical")]
  public byte Finishing
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 17) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 17, (byte)(value * 5));
  }

  [Category("Technical")]
  public byte Heading
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 18) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 18, (byte)(value * 5));
  }

  [Category("Technical")]
  [DisplayName("Long Shots")]
  public byte LongShots
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 19) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 19, (byte)(value * 5));
  }

  [Category("Technical")]
  public byte Marking
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 20) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 20, (byte)(value * 5));
  }

  [DisplayName("Off The Ball")]
  [Category("Mental")]
  public byte OffTheBall
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 21) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 21, (byte)(value * 5));
  }

  [Category("Technical")]
  public byte Passing
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 22) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 22, (byte)(value * 5));
  }

  [Category("Technical")]
  [DisplayName("Penalty Taking")]
  public byte PenaltyTaking
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 23) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 23, (byte)(value * 5));
  }

  [Category("Technical")]
  public byte Tackling
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 24) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 24, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Creativity
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 25) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 25, (byte)(value * 5));
  }

  [Category("Goalkeeping")]
  public byte Handling
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 26) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 26, (byte)(value * 5));
  }

  [Category("Goalkeeping")]
  public byte AerialAbility
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 27) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 27, (byte)(value * 5));
  }

  [Category("Goalkeeping")]
  [DisplayName("Command Of Area")]
  public byte CommandOfArea
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 28) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 28, (byte)(value * 5));
  }

  [Category("Goalkeeping")]
  public byte Communication
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 29) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 29, (byte)(value * 5));
  }

  [Category("Goalkeeping")]
  public byte Kicking
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 30) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 30, (byte)(value * 5));
  }

  [Category("Goalkeeping")]
  public byte Throwing
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 31 /*0x1F*/) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 31 /*0x1F*/, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Anticipation
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 32 /*0x20*/) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 32 /*0x20*/, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Decisions
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 33) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 33, (byte)(value * 5));
  }

  [Category("Goalkeeping")]
  [DisplayName("One On Ones")]
  public byte OneOnOnes
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 34) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 34, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Positioning
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 35) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 35, (byte)(value * 5));
  }

  [Category("Goalkeeping")]
  public byte Reflexes
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 36) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 36, (byte)(value * 5));
  }

  [DisplayName("First Touch")]
  [Category("Technical")]
  public byte FirstTouch
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 37) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 37, (byte)(value * 5));
  }

  [Category("Technical")]
  public byte Technique
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 38) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 38, (byte)(value * 5));
  }

  [DisplayName("Left Foot")]
  [Category("Foot")]
  public byte LeftFoot
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 39) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 39, (byte)(value * 5));
  }

  [Category("Foot")]
  [DisplayName("Right Foot")]
  public byte RightFoot
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 40) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 40, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Flair
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 41) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 41, (byte)(value * 5));
  }

  [Category("Technical")]
  public byte Corners
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 42) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 42, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Teamwork
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 43) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 43, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte WorkRate
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 44) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 44, (byte)(value * 5));
  }

  [Category("Technical")]
  [DisplayName("Long Throws")]
  public byte LongThrows
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 45) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 45, (byte)(value * 5));
  }

  [Category("Goalkeeping")]
  public byte Eccentricity
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 46) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 46, (byte)(value * 5));
  }

  [Category("Goalkeeping")]
  [DisplayName("Rushing Out")]
  public byte RushingOut
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 47) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 47, (byte)(value * 5));
  }

  [DisplayName("Tendency To Punch")]
  [Category("Goalkeeping")]
  public byte TendencyToPunch
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 48 /*0x30*/) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 48 /*0x30*/, (byte)(value * 5));
  }

  [Category("Physical")]
  public byte Acceleration
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 49) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 49, (byte)(value * 5));
  }

  [Category("Technical")]
  [DisplayName("Free Kick Taking")]
  public byte FreeKickTaking
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 50) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 50, (byte)(value * 5));
  }

  [Category("Physical")]
  public byte Strength
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 51) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 51, (byte)(value * 5));
  }

  [Category("Physical")]
  public byte Stamina
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 52) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 52, (byte)(value * 5));
  }

  [Category("Physical")]
  public byte Pace
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 53) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 53, (byte)(value * 5));
  }

  [Category("Physical")]
  public byte Jumping
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 54) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 54, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Influence
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 55) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 55, (byte)(value * 5));
  }

  [Category("Hidden")]
  public byte Dirtiness
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 56) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 56, (byte)(value * 5));
  }

  [Category("Physical")]
  public byte Balance
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 57) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 57, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Bravery
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 58) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 58, (byte)(value * 5));
  }

  [Category("Hidden")]
  public byte Consistency
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 59) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 59, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Aggression
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 60) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 60, (byte)(value * 5));
  }

  [Category("Physical")]
  public byte Agility
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 61) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 61, (byte)(value * 5));
  }

  [Category("Hidden")]
  [DisplayName("Important Matches")]
  public byte ImportantMatches
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 62) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 62, (byte)(value * 5));
  }

  [Category("Hidden")]
  public byte InjuryProneness
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 63 /*0x3F*/) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 63 /*0x3F*/, (byte)(value * 5));
  }

  [Category("Hidden")]
  public byte Versatility
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 64 /*0x40*/) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 64 /*0x40*/, (byte)(value * 5));
  }

  [DisplayName("Natural Fitness")]
  [Category("Physical")]
  public byte NaturalFitness
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 65) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 65, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Determination
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 66) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 66, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Composure
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 67) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 67, (byte)(value * 5));
  }

  [Category("Mental")]
  public byte Concentration
  {
    get
    {
      return (byte) Math.Max(Math.Round((double) MainProcess.ReadByte(this.memAddress + 68) / 5.0), 1.0);
    }
    set => MainProcess.WriteByte(this.memAddress + 68, (byte)(value * 5));
  }
}
