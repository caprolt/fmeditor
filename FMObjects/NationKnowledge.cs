// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.NationKnowledge
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (ExpandableObjectConverter))]
public class NationKnowledge
{
  private const short offNation = 4;
  private const short offAmount = 20;
  private int memAddress;

  public NationKnowledge(int MemoryAddress) => this.memAddress = MemoryAddress;

  public Nation Nation => new Nation(MainProcess.ReadInt(this.memAddress + 4));

  public int NationAddress
  {
    get => MainProcess.ReadInt(this.memAddress + 4);
    set => MainProcess.WriteInt(this.memAddress + 4, value);
  }

  public short Amount
  {
    get => MainProcess.ReadShort(this.memAddress + 20);
    set => MainProcess.WriteShort(this.memAddress + 20, value);
  }
}
