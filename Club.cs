// Decompiled with JetBrains decompiler
// Type: FMEditorLive.Club
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.FMObjects;
using System.ComponentModel;

#nullable disable
namespace FMEditorLive;

public class Club(int MemoryAddress) : GenericClub(MemoryAddress)
{
  private const short offNationality = 56;
  private const short offYouthFacilities = 187;
  private const short offYouthRecruitment = 189;
  private const short offFinances = 176 /*0xB0*/;
  private const short offChairmanStatus = 170;
  private const short offTrainingFacilities = 172;
  private const short offYearFounded = 184;
  private const short offClubMorale = 173;
  private const short offClubDetail = 100;
  private const short offClubDetailSecond = 132;

  [DisplayName("Chairman Status")]
  [Category("Details")]
  public short ChairmanStatus
  {
    get => MainProcess.ReadShort(MainProcess.ReadInt(this.memAddress + 132) + 170);
    set => MainProcess.WriteShort(MainProcess.ReadInt(this.memAddress + 132) + 170, value);
  }

  public Nation Nationality => new Nation(MainProcess.ReadInt(this.memAddress + 56));

  [DisplayName("Youth Facilities")]
  public sbyte YouthFacilities
  {
    get => (sbyte) MainProcess.ReadByte(MainProcess.ReadInt(this.memAddress + 132) + 187);
    set => MainProcess.WriteByte(MainProcess.ReadInt(this.memAddress + 132) + 187, (byte) value);
  }

  [DisplayName("Youth Recruitment Network")]
  public sbyte YouthRecruitment
  {
    get => (sbyte) MainProcess.ReadByte(MainProcess.ReadInt(this.memAddress + 132) + 189);
    set => MainProcess.WriteByte(MainProcess.ReadInt(this.memAddress + 132) + 189, (byte) value);
  }

  [DisplayName("Training Facilities")]
  public sbyte TrainingFacilities
  {
    get => (sbyte) MainProcess.ReadByte(MainProcess.ReadInt(this.memAddress + 132) + 172);
    set => MainProcess.WriteByte(MainProcess.ReadInt(this.memAddress + 132) + 172, (byte) value);
  }

  [DisplayName("Year Founded")]
  public short YearFounded
  {
    get => MainProcess.ReadShort(MainProcess.ReadInt(this.memAddress + 132) + 184);
    set => MainProcess.WriteShort(MainProcess.ReadInt(this.memAddress + 132) + 184, value);
  }

  [DisplayName("Club Morale")]
  public byte ClubMorale
  {
    get => MainProcess.ReadByte(MainProcess.ReadInt(this.memAddress + 132) + 173);
    set => MainProcess.WriteByte(MainProcess.ReadInt(this.memAddress + 132) + 173, value);
  }

  public int Balance
  {
    get
    {
      try
      {
        return this.Finances.Balance;
      }
      catch
      {
        return 0;
      }
    }
  }

  [Category("Finances")]
  public Finances Finances => new Finances(MainProcess.ReadInt(this.memAddress + 176 /*0xB0*/));
}
