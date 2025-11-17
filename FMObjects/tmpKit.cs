// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.tmpKit
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;

#nullable disable
namespace FMEditorLive.FMObjects;

public class tmpKit
{
  private Color tForeground;
  private Color tBackground;
  private Color tOutline;
  private Color tNumberColor;
  private Color tOutlineNumColor;
  private byte tStyle;
  private KitType tKitType;
  private bool tOutfield;
  private KitRecordType tRecordType;

  public tmpKit(Kit OriginalKit)
  {
    this.tForeground = OriginalKit.Foreground;
    this.tBackground = OriginalKit.Background;
    this.tOutline = OriginalKit.Outline;
    this.tNumberColor = OriginalKit.NumberColor;
    this.tOutlineNumColor = OriginalKit.OutlineNumberColor;
    this.tStyle = OriginalKit.Style;
    this.tKitType = OriginalKit.KitType;
    this.tOutfield = OriginalKit.OutfieldPlayer;
    this.tRecordType = OriginalKit.RecordType;
  }

  public void ApplyToKit(Kit OriginalKit)
  {
    OriginalKit.Foreground = this.tForeground;
    OriginalKit.Background = this.tBackground;
    OriginalKit.Outline = this.tOutline;
    OriginalKit.NumberColor = this.tNumberColor;
    OriginalKit.OutlineNumberColor = this.tOutlineNumColor;
    OriginalKit.Style = this.tStyle;
  }

  [Category("Colors")]
  public Color Background
  {
    get => this.tBackground;
    set => this.tBackground = value;
  }

  [Category("Colors")]
  public Color Foreground
  {
    get => this.tForeground;
    set => this.tForeground = value;
  }

  [Category("Colors")]
  public Color Outline
  {
    get => this.tOutline;
    set => this.tOutline = value;
  }

  [Category("Colors")]
  public Color NumberColor
  {
    get => this.tNumberColor;
    set => this.tNumberColor = value;
  }

  [Category("Colors")]
  public Color OutlineNumberColor
  {
    get => this.tOutlineNumColor;
    set => this.tOutlineNumColor = value;
  }

  [Category("Information")]
  public bool OutfieldPlayer => this.tOutfield;

  [Category("Information")]
  public KitType KitType => this.tKitType;

  [TypeConverter(typeof (NumericUpDownTypeConverter))]
  [Category("Colors")]
  [Editor(typeof (NumericUpDownTypeEditor), typeof (UITypeEditor))]
  [MinMax(0, 55, 1, 0)]
  public byte Style
  {
    get => this.tStyle;
    set => this.tStyle = value;
  }

  [Category("Information")]
  public KitRecordType RecordType => this.tRecordType;
}
