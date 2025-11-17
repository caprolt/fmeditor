// Decompiled with JetBrains decompiler
// Type: FMEditorLive.frmDebugPerson
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.FMObjects;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace FMEditorLive;

public class frmDebugPerson : Form
{
  private Person cPerson;
  private IContainer components;
  private PropertyGrid prtPerson;

  public frmDebugPerson(Person person)
  {
    this.InitializeComponent();
    this.cPerson = person;
    if (person.Type == PersonType.PlayerStaff)
      this.prtPerson.SelectedObject = (object) PlayerStaff.FromPerson(this.cPerson);
    else if (person.Type == PersonType.Player)
      this.prtPerson.SelectedObject = (object) Player.FromPerson(this.cPerson);
    else if (person.Type == PersonType.Staff)
      this.prtPerson.SelectedObject = (object) Staff.FromPerson(this.cPerson);
    else if (person.Type == PersonType.Human)
      this.prtPerson.SelectedObject = (object) Staff.FromPerson(this.cPerson);
    else
      this.prtPerson.SelectedObject = (object) this.cPerson;
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.components = (IContainer) new System.ComponentModel.Container();
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (frmDebugPerson));
    this.prtPerson = new PropertyGrid();
    this.SuspendLayout();
    this.prtPerson.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.prtPerson.Location = new Point(12, 12);
    this.prtPerson.Name = "prtPerson";
    this.prtPerson.Size = new Size(522, 321);
    this.prtPerson.TabIndex = 0;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(546, 345);
    this.Controls.Add((Control) this.prtPerson);
    this.Name = nameof (frmDebugPerson);
    this.Text = nameof (frmDebugPerson);
    this.ResumeLayout(false);
  }
}
