// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.PersonType
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

#nullable disable
namespace FMEditorLive.FMObjects;

public class PersonType
{
  private ushort value;
  public static PersonType Player;
  public static PersonType PlayerStaff;
  public static PersonType Staff;
  public static PersonType Human;
  public static PersonType Unknown1;
  public static PersonType Unknown2;
  public static PersonType Unknown3;
  public static PersonType Unknown4;
  public static PersonType Unknown5;
  public static PersonType Unknown6;
  public static PersonType Unknown7;
  public static PersonType Unknown8;
  public static PersonType Unknown9;
  public static PersonType Unknown10;

  public PersonType(ushort flag) => this.value = flag;

  public static implicit operator PersonType(ushort flag) => new PersonType(flag);

  public static implicit operator ushort(PersonType flag) => flag.value;

  public static bool operator ==(PersonType p1, PersonType p2) => (int) p1.value == (int) p2.value;

  public static bool operator !=(PersonType p1, PersonType p2) => (int) p1.value != (int) p2.value;

  public static bool IsUnknown(ushort flag)
  {
    return (PersonType) flag != PersonType.Player && (PersonType) flag != PersonType.PlayerStaff && (PersonType) flag != PersonType.Human && (PersonType) flag != PersonType.Staff;
  }

  public static bool IsUnknown(PersonType flag)
  {
    return flag != PersonType.Player && flag != PersonType.PlayerStaff && flag != PersonType.Human && flag != PersonType.Staff;
  }

  public override string ToString()
  {
    if ((PersonType) this.value == PersonType.Player)
      return "Player";
    if ((PersonType) this.value == PersonType.PlayerStaff)
      return "Player/Staff";
    if ((PersonType) this.value == PersonType.Staff)
      return "Staff";
    if ((PersonType) this.value == PersonType.Human)
      return "Human";
    if ((PersonType) this.value == PersonType.Unknown1)
      return "Unknown1";
    if ((PersonType) this.value == PersonType.Unknown2)
      return "Unknown2";
    if ((PersonType) this.value == PersonType.Unknown3)
      return "Unknown3";
    if ((PersonType) this.value == PersonType.Unknown4)
      return "Unknown4";
    if ((PersonType) this.value == PersonType.Unknown5)
      return "Unknown5";
    if ((PersonType) this.value == PersonType.Unknown6)
      return "Unknown6";
    if ((PersonType) this.value == PersonType.Unknown7)
      return "Unknown7";
    if ((PersonType) this.value == PersonType.Unknown8)
      return "Unknown8";
    if ((PersonType) this.value == PersonType.Unknown9)
      return "Unknown9";
    return (PersonType) this.value == PersonType.Unknown10 ? "Unknown10" : "Unknown";
  }
}
