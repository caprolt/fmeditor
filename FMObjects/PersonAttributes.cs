// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.PersonAttributes
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (ExpandableObjectConverter))]
public class PersonAttributes
{
  public const short offAdaptability = 0;
  public const short offAmbition = 1;
  public const short offLoyalty = 2;
  public const short offPressure = 3;
  public const short offProfessionalism = 4;
  public const short offSportsmanship = 5;
  public const short offTemperament = 6;
  public const short offControversy = 7;
  private int memAddress;

  public PersonAttributes(int MemoryAddress) => this.memAddress = MemoryAddress;

  public sbyte Adaptability
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress);
    set => MainProcess.WriteByte(this.memAddress, (byte) value);
  }

  public sbyte Ambition
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 1);
    set => MainProcess.WriteByte(this.memAddress + 1, (byte) value);
  }

  public sbyte Loyalty
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 2);
    set => MainProcess.WriteByte(this.memAddress + 2, (byte) value);
  }

  public sbyte Pressure
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 3);
    set => MainProcess.WriteByte(this.memAddress + 3, (byte) value);
  }

  public sbyte Professionalism
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 4);
    set => MainProcess.WriteByte(this.memAddress + 4, (byte) value);
  }

  public sbyte Sportsmanship
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 5);
    set => MainProcess.WriteByte(this.memAddress + 5, (byte) value);
  }

  public sbyte Temperament
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 6);
    set => MainProcess.WriteByte(this.memAddress + 6, (byte) value);
  }

  public sbyte Controversy
  {
    get => (sbyte) MainProcess.ReadByte(this.memAddress + 7);
    set => MainProcess.WriteByte(this.memAddress + 7, (byte) value);
  }
}
