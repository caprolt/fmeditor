// Decompiled with JetBrains decompiler
// Type: FMEditorLive.Properties.Settings
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.CodeDom.Compiler;
using System.Collections.Specialized;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

#nullable disable
namespace FMEditorLive.Properties;

[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "10.0.0.0")]
[CompilerGenerated]
internal sealed class Settings : ApplicationSettingsBase
{
  private static Settings defaultInstance = (Settings) SettingsBase.Synchronized((SettingsBase) new Settings());

  public static Settings Default => Settings.defaultInstance;

  [DebuggerNonUserCode]
  [UserScopedSetting]
  [DefaultSettingValue("Euro")]
  public string SelectedCurrency
  {
    get => (string) this[nameof (SelectedCurrency)];
    set => this[nameof (SelectedCurrency)] = (object) value;
  }

  [DefaultSettingValue("2")]
  [UserScopedSetting]
  [DebuggerNonUserCode]
  public int SelectedSalaryView
  {
    get => (int) this[nameof (SelectedSalaryView)];
    set => this[nameof (SelectedSalaryView)] = (object) value;
  }

  [DebuggerNonUserCode]
  [UserScopedSetting]
  [DefaultSettingValue("<?xml version=\"1.0\" encoding=\"utf-16\"?>\r\n<ArrayOfString xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\r\n  <string>ID</string>\r\n  <string>DisplayName</string>\r\n  <string>Type</string>\r\n  <string>CurrentClub</string>\r\n</ArrayOfString>")]
  public StringCollection VisiblePersonColumns
  {
    get => (StringCollection) this[nameof (VisiblePersonColumns)];
    set => this[nameof (VisiblePersonColumns)] = (object) value;
  }

  [UserScopedSetting]
  [DebuggerNonUserCode]
  [DefaultSettingValue("<?xml version=\"1.0\" encoding=\"utf-16\"?>\r\n<ArrayOfString xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\r\n  <string>ID</string>\r\n  <string>Name</string>\r\n  <string>Balance</string>\r\n  <string>Reputation</string>\r\n</ArrayOfString>")]
  public StringCollection VisibleClubColumns
  {
    get => (StringCollection) this[nameof (VisibleClubColumns)];
    set => this[nameof (VisibleClubColumns)] = (object) value;
  }

  [UserScopedSetting]
  [DebuggerNonUserCode]
  [DefaultSettingValue("True")]
  public bool EnableSuperFit
  {
    get => (bool) this[nameof (EnableSuperFit)];
    set => this[nameof (EnableSuperFit)] = (object) value;
  }
}
