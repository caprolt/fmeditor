// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.Kit
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.ComponentModel;
using System.Drawing;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (ExpandableObjectConverter))]
public class Kit
{
  private const short offForeground = 4;
  private const short offBackground = 8;
  private const short offOutline = 12;
  private const short offNumberColor = 16 /*0x10*/;
  private const short offOutlineNumColor = 20;
  private const short offStyle = 24;
  private const short offKitType = 38;
  private const short offOutfield = 41;
  private const short offRecordType = 39;
  private int memAddress;

  public Kit(int MemoryAddress) => this.memAddress = MemoryAddress;

  [Category("Colors")]
  public Color Background
  {
    get => this.memAddress == 0 ? Color.Black : MainProcess.ReadColor(this.memAddress + 8);
    set => MainProcess.WriteColor(this.memAddress + 8, value);
  }

  [Category("Colors")]
  public Color Foreground
  {
    get => this.memAddress == 0 ? Color.White : MainProcess.ReadColor(this.memAddress + 4);
    set => MainProcess.WriteColor(this.memAddress + 4, value);
  }

  [Category("Colors")]
  public Color Outline
  {
    get => this.memAddress == 0 ? Color.White : MainProcess.ReadColor(this.memAddress + 12);
    set => MainProcess.WriteColor(this.memAddress + 12, value);
  }

  [Category("Colors")]
  public Color NumberColor
  {
    get
    {
      return this.memAddress == 0 ? Color.White : MainProcess.ReadColor(this.memAddress + 16 /*0x10*/);
    }
    set => MainProcess.WriteColor(this.memAddress + 16 /*0x10*/, value);
  }

  [Category("Colors")]
  public Color OutlineNumberColor
  {
    get => this.memAddress == 0 ? Color.White : MainProcess.ReadColor(this.memAddress + 20);
    set => MainProcess.WriteColor(this.memAddress + 20, value);
  }

  [Category("Information")]
  public bool OutfieldPlayer => MainProcess.ReadByte(this.memAddress + 41) == (byte) 1;

  [Category("Information")]
  public KitType KitType => (KitType) MainProcess.ReadByte(this.memAddress + 38);

  [Category("Colors")]
  public byte Style
  {
    get => MainProcess.ReadByte(this.memAddress + 24);
    set => MainProcess.WriteByte(this.memAddress + 24, value);
  }

  [Category("Information")]
  public KitRecordType RecordType => (KitRecordType) MainProcess.ReadByte(this.memAddress + 39);
}
