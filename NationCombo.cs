// Decompiled with JetBrains decompiler
// Type: FMEditorLive.NationCombo
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

#nullable disable
namespace FMEditorLive;

public class NationCombo
{
  private string Name;

  public int ID { get; set; }

  public NationCombo(int ID, string Name)
  {
    this.ID = ID;
    this.Name = Name;
  }

  public override string ToString() => this.Name;
}
