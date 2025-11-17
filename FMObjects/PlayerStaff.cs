// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.PlayerStaff
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (PersonConverter))]
public class PlayerStaff(int MemoryAddress) : Player(MemoryAddress, MemoryAddress + 464)
{
  public static PlayerStaff FromPerson(Person person)
  {
    return new PlayerStaff(person.PersonMemoryAddress - 464);
  }
}
