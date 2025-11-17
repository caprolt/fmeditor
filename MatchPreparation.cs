// Decompiled with JetBrains decompiler
// Type: FMEditorLive.MatchPreparation
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.FMObjects;

#nullable disable
namespace FMEditorLive;

public class MatchPreparation
{
  private const short offFormation = 36;
  private const short offMentality = 40;
  private const short offPassingStyle = 44;
  private const short offCreativeFreedom = 48 /*0x30*/;
  private const short offClosingDown = 52;
  private const short offMarking = 56;
  private const short offTempo = 60;
  private const short offWidth = 64 /*0x40*/;
  private int memAddress;

  public MatchPreparation(int MemoryAddress) => this.memAddress = MemoryAddress;

  public int MemoryAddress => this.memAddress;

  public byte Formation
  {
    get => MainProcess.ReadByte(this.memAddress + 36);
    set
    {
    }
  }

  public byte Mentality
  {
    get => MainProcess.ReadByte(this.memAddress + 40);
    set
    {
    }
  }

  public byte PassingStyle
  {
    get => MainProcess.ReadByte(this.memAddress + 44);
    set
    {
    }
  }

  public byte CreativeFreedom
  {
    get => MainProcess.ReadByte(this.memAddress + 48 /*0x30*/);
    set
    {
    }
  }

  public byte ClosingDown
  {
    get => MainProcess.ReadByte(this.memAddress + 52);
    set
    {
    }
  }

  public byte Marking
  {
    get => MainProcess.ReadByte(this.memAddress + 56);
    set
    {
    }
  }

  public byte Tempo
  {
    get => MainProcess.ReadByte(this.memAddress + 60);
    set
    {
    }
  }

  public byte Width
  {
    get => MainProcess.ReadByte(this.memAddress + 64 /*0x40*/);
    set
    {
    }
  }
}
