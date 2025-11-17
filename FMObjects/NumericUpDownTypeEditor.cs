// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.NumericUpDownTypeEditor
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

#nullable disable
namespace FMEditorLive.FMObjects;

public class NumericUpDownTypeEditor : UITypeEditor
{
  public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
  {
    if (context == null || context.Instance == null)
      return base.GetEditStyle(context);
    return !context.PropertyDescriptor.IsReadOnly ? UITypeEditorEditStyle.DropDown : UITypeEditorEditStyle.None;
  }

  public override object EditValue(
    ITypeDescriptorContext context,
    IServiceProvider provider,
    object value)
  {
    try
    {
      if (context == null || context.Instance == null || provider == null)
        return value;
      IWindowsFormsEditorService service = (IWindowsFormsEditorService) provider.GetService(typeof (IWindowsFormsEditorService));
      if (service == null)
        return value;
      MinMaxAttribute attribute = (MinMaxAttribute) context.PropertyDescriptor.Attributes[typeof (MinMaxAttribute)];
      if (attribute != null)
      {
        NumericUpDown numericUpDown1 = new NumericUpDown();
        numericUpDown1.Size = new Size(60, 120);
        numericUpDown1.Minimum = attribute.Min;
        numericUpDown1.Maximum = attribute.Max;
        numericUpDown1.Increment = attribute.Increment;
        numericUpDown1.DecimalPlaces = attribute.DecimalPlaces;
        numericUpDown1.Value = attribute.PutInRange(value);
        NumericUpDown numericUpDown2 = numericUpDown1;
        service.DropDownControl((Control) numericUpDown2);
        context.OnComponentChanged();
        return Convert.ChangeType((object) numericUpDown2.Value, context.PropertyDescriptor.PropertyType);
      }
    }
    catch
    {
    }
    return value;
  }
}
