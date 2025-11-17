// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.GenericObject
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (ExpandableObjectConverter))]
public abstract class GenericObject
{
  private const short offID = 8;
  protected int memAddress;

  public GenericObject(int MemoryAddress) => this.memAddress = MemoryAddress;

  [Category("Data")]
  public int ID => MainProcess.ReadInt(this.memAddress + 8);

  public int MemoryAddress => this.memAddress;

  public abstract string Name { get; }

  public abstract override string ToString();
}
