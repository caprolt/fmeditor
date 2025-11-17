// Decompiled with JetBrains decompiler
// Type: FMEditorLive.frmAdvancedSearch
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.FMObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace FMEditorLive;

public class frmAdvancedSearch : Form
{
  public Dictionary<string, object> Filters;
  private IContainer components;
  private TabControl tabMain;
  private TabPage tabPage1;
  private TabPage tabPage2;
  private Button btnOK;
  private Button btnCancel;
  private TextBox txtName;
  private GroupBox grpGeneral;
  private Label lblClub;
  private TextBox txtClub;
  private Label lblNation;
  private Label lblName;
  private ComboBox cmbNationality;
  private ComboBox cmbPersonType;
  private Label label1;

  public frmAdvancedSearch()
  {
    this.InitializeComponent();
    foreach (GenericObject nation in MainProcess.Nations)
      this.cmbNationality.Items.Add((object) nation.Name);
    this.cmbPersonType.Items.Add((object) PersonType.Player.ToString());
    this.cmbPersonType.Items.Add((object) PersonType.Staff.ToString());
    this.cmbPersonType.Items.Add((object) PersonType.Human.ToString());
  }

  private void btnOK_Click(object sender, EventArgs e)
  {
    this.Filters = new Dictionary<string, object>();
    if (this.txtName.Text != string.Empty)
      this.Filters.Add("DisplayName", (object) this.txtName.Text);
    if (this.cmbNationality.Text != string.Empty)
      this.Filters.Add("Nationality.Name", (object) this.cmbNationality.Text);
    if (this.txtClub.Text != string.Empty)
      this.Filters.Add("CurrentClub.Name", (object) this.txtClub.Text);
    if (this.cmbPersonType.Text != string.Empty)
      this.Filters.Add("Type", (object) this.cmbPersonType.Text);
    this.DialogResult = DialogResult.OK;
    this.Close();
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.tabMain = new TabControl();
    this.tabPage1 = new TabPage();
    this.tabPage2 = new TabPage();
    this.btnOK = new Button();
    this.btnCancel = new Button();
    this.txtName = new TextBox();
    this.grpGeneral = new GroupBox();
    this.lblName = new Label();
    this.lblNation = new Label();
    this.lblClub = new Label();
    this.txtClub = new TextBox();
    this.cmbNationality = new ComboBox();
    this.cmbPersonType = new ComboBox();
    this.label1 = new Label();
    this.tabMain.SuspendLayout();
    this.tabPage2.SuspendLayout();
    this.grpGeneral.SuspendLayout();
    this.SuspendLayout();
    this.tabMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.tabMain.Controls.Add((Control) this.tabPage1);
    this.tabMain.Controls.Add((Control) this.tabPage2);
    this.tabMain.Location = new Point(12, 12);
    this.tabMain.Name = "tabMain";
    this.tabMain.SelectedIndex = 0;
    this.tabMain.Size = new Size(684, 330);
    this.tabMain.TabIndex = 0;
    this.tabPage1.Location = new Point(4, 22);
    this.tabPage1.Name = "tabPage1";
    this.tabPage1.Padding = new Padding(3);
    this.tabPage1.Size = new Size(676, 373);
    this.tabPage1.TabIndex = 0;
    this.tabPage1.Text = "Teams";
    this.tabPage1.UseVisualStyleBackColor = true;
    this.tabPage2.Controls.Add((Control) this.grpGeneral);
    this.tabPage2.Location = new Point(4, 22);
    this.tabPage2.Name = "tabPage2";
    this.tabPage2.Padding = new Padding(3);
    this.tabPage2.Size = new Size(676, 304);
    this.tabPage2.TabIndex = 1;
    this.tabPage2.Text = "Persons";
    this.tabPage2.UseVisualStyleBackColor = true;
    this.btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
    this.btnOK.Location = new Point(505, 348);
    this.btnOK.Name = "btnOK";
    this.btnOK.Size = new Size(89, 25);
    this.btnOK.TabIndex = 1;
    this.btnOK.Text = "OK";
    this.btnOK.UseVisualStyleBackColor = true;
    this.btnOK.Click += new EventHandler(this.btnOK_Click);
    this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
    this.btnCancel.Location = new Point(600, 348);
    this.btnCancel.Name = "btnCancel";
    this.btnCancel.Size = new Size(89, 25);
    this.btnCancel.TabIndex = 2;
    this.btnCancel.Text = "Cancel";
    this.btnCancel.UseVisualStyleBackColor = true;
    this.txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.txtName.Location = new Point(97, 19);
    this.txtName.Name = "txtName";
    this.txtName.Size = new Size(195, 20);
    this.txtName.TabIndex = 0;
    this.grpGeneral.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
    this.grpGeneral.Controls.Add((Control) this.cmbPersonType);
    this.grpGeneral.Controls.Add((Control) this.label1);
    this.grpGeneral.Controls.Add((Control) this.cmbNationality);
    this.grpGeneral.Controls.Add((Control) this.lblClub);
    this.grpGeneral.Controls.Add((Control) this.txtClub);
    this.grpGeneral.Controls.Add((Control) this.lblNation);
    this.grpGeneral.Controls.Add((Control) this.lblName);
    this.grpGeneral.Controls.Add((Control) this.txtName);
    this.grpGeneral.Location = new Point(6, 6);
    this.grpGeneral.Name = "grpGeneral";
    this.grpGeneral.Size = new Size(298, 292);
    this.grpGeneral.TabIndex = 1;
    this.grpGeneral.TabStop = false;
    this.grpGeneral.Text = "General";
    this.lblName.AutoSize = true;
    this.lblName.Location = new Point(6, 22);
    this.lblName.Name = "lblName";
    this.lblName.Size = new Size(38, 13);
    this.lblName.TabIndex = 1;
    this.lblName.Text = "Name:";
    this.lblNation.AutoSize = true;
    this.lblNation.Location = new Point(6, 48 /*0x30*/);
    this.lblNation.Name = "lblNation";
    this.lblNation.Size = new Size(59, 13);
    this.lblNation.TabIndex = 3;
    this.lblNation.Text = "Nationality:";
    this.lblClub.AutoSize = true;
    this.lblClub.Location = new Point(6, 74);
    this.lblClub.Name = "lblClub";
    this.lblClub.Size = new Size(64 /*0x40*/, 13);
    this.lblClub.TabIndex = 5;
    this.lblClub.Text = "Based Club:";
    this.txtClub.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.txtClub.Location = new Point(97, 71);
    this.txtClub.Name = "txtClub";
    this.txtClub.Size = new Size(195, 20);
    this.txtClub.TabIndex = 4;
    this.cmbNationality.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.cmbNationality.FormattingEnabled = true;
    this.cmbNationality.Location = new Point(97, 45);
    this.cmbNationality.Name = "cmbNationality";
    this.cmbNationality.Size = new Size(195, 21);
    this.cmbNationality.TabIndex = 8;
    this.cmbPersonType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.cmbPersonType.DropDownStyle = ComboBoxStyle.DropDownList;
    this.cmbPersonType.FormattingEnabled = true;
    this.cmbPersonType.Location = new Point(97, 97);
    this.cmbPersonType.Name = "cmbPersonType";
    this.cmbPersonType.Size = new Size(195, 21);
    this.cmbPersonType.TabIndex = 10;
    this.label1.AutoSize = true;
    this.label1.Location = new Point(6, 100);
    this.label1.Name = "label1";
    this.label1.Size = new Size(34, 13);
    this.label1.TabIndex = 9;
    this.label1.Text = "Type:";
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(708, 385);
    this.Controls.Add((Control) this.btnOK);
    this.Controls.Add((Control) this.btnCancel);
    this.Controls.Add((Control) this.tabMain);
    this.FormBorderStyle = FormBorderStyle.FixedDialog;
    this.Name = nameof (frmAdvancedSearch);
    this.Text = "Advanced Search";
    this.tabMain.ResumeLayout(false);
    this.tabPage2.ResumeLayout(false);
    this.grpGeneral.ResumeLayout(false);
    this.grpGeneral.PerformLayout();
    this.ResumeLayout(false);
  }
}
