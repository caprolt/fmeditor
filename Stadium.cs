// Decompiled with JetBrains decompiler
// Type: FMEditorLive.Stadium
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.FMObjects;
using System;

#nullable disable
namespace FMEditorLive;

public class Stadium : GenericObject
{
  private const short offName = 36;
  private const short offCapacity = 64 /*0x40*/;
  private const short offSeatingCapacity = 68;
  private const short offExpansionCapacity = 80 /*0x50*/;
  private const short offPitchCondition = 102;
  private const short offBuildDate = 24;

  public Stadium(int MemoryAddress)
    : base(MemoryAddress)
  {
    this.memAddress = MemoryAddress;
  }

  public override string Name => MainProcess.ReadString(MainProcess.ReadInt(this.memAddress + 36));

  public void ChangeName(string newName)
  {
    MainProcess.WriteString(MainProcess.ReadInt(this.memAddress + 36), newName);
  }

  public int Capacity
  {
    get => MainProcess.ReadCapacity(this.memAddress + 64 /*0x40*/);
    set => MainProcess.WriteCapacity(this.memAddress + 64 /*0x40*/, value);
  }

  public int SeatingCapacity
  {
    get => MainProcess.ReadCapacity(this.memAddress + 68);
    set => MainProcess.WriteCapacity(this.memAddress + 68, value);
  }

  public int ExpansionCapacity
  {
    get => MainProcess.ReadCapacity(this.memAddress + 80 /*0x50*/);
    set => MainProcess.WriteCapacity(this.memAddress + 80 /*0x50*/, value);
  }

  public byte PitchCondition
  {
    get => MainProcess.ReadByte(this.memAddress + 102);
    set => MainProcess.WriteByte(this.memAddress + 102, value);
  }

  public DateTime BuildDate
  {
    get => MainProcess.ReadDate(this.memAddress + 24);
    set => MainProcess.WriteDate(this.memAddress + 24, value);
  }

  public override string ToString() => this.Name;
}
