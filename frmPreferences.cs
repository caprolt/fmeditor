// Decompiled with JetBrains decompiler
// Type: FMEditorLive.frmPreferences
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.FMObjects;
using FMEditorLive.Framework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace FMEditorLive;

public class frmPreferences : Form
{
  private IContainer components;
  private GroupBox groupBox1;
  private ComboBox cmbCurrency;
  private GroupBox groupBox2;
  private ComboBox cmbSalary;
  private Button btnSave;

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (frmPreferences));
    this.groupBox1 = new GroupBox();
    this.cmbCurrency = new ComboBox();
    this.groupBox2 = new GroupBox();
    this.cmbSalary = new ComboBox();
    this.btnSave = new Button();
    this.groupBox1.SuspendLayout();
    this.groupBox2.SuspendLayout();
    this.SuspendLayout();
    this.groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.groupBox1.Controls.Add((Control) this.cmbCurrency);
    this.groupBox1.Location = new Point(12, 12);
    this.groupBox1.Name = "groupBox1";
    this.groupBox1.Size = new Size(219, 54);
    this.groupBox1.TabIndex = 0;
    this.groupBox1.TabStop = false;
    this.groupBox1.Text = "Currency";
    this.cmbCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
    this.cmbCurrency.FormattingEnabled = true;
    this.cmbCurrency.Location = new Point(6, 20);
    this.cmbCurrency.Name = "cmbCurrency";
    this.cmbCurrency.Size = new Size(207, 21);
    this.cmbCurrency.TabIndex = 0;
    this.groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.groupBox2.Controls.Add((Control) this.cmbSalary);
    this.groupBox2.Location = new Point(12, 72);
    this.groupBox2.Name = "groupBox2";
    this.groupBox2.Size = new Size(219, 54);
    this.groupBox2.TabIndex = 1;
    this.groupBox2.TabStop = false;
    this.groupBox2.Text = "Salary";
    this.cmbSalary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.cmbSalary.DropDownStyle = ComboBoxStyle.DropDownList;
    this.cmbSalary.FormattingEnabled = true;
    this.cmbSalary.Location = new Point(6, 20);
    this.cmbSalary.Name = "cmbSalary";
    this.cmbSalary.Size = new Size(207, 21);
    this.cmbSalary.TabIndex = 0;
    this.btnSave.Location = new Point(51, 132);
    this.btnSave.Name = "btnSave";
    this.btnSave.Size = new Size(135, 31 /*0x1F*/);
    this.btnSave.TabIndex = 2;
    this.btnSave.Text = "Save";
    this.btnSave.UseVisualStyleBackColor = true;
    this.btnSave.Click += new EventHandler(this.btnSave_Click);
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(243, 188);
    this.Controls.Add((Control) this.btnSave);
    this.Controls.Add((Control) this.groupBox2);
    this.Controls.Add((Control) this.groupBox1);
    this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 161);
    this.FormBorderStyle = FormBorderStyle.FixedDialog;
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.MaximizeBox = false;
    this.MinimizeBox = false;
    this.Name = nameof (frmPreferences);
    this.Text = "Preferences";
    this.Load += new EventHandler(this.frmPreferences_Load);
    this.groupBox1.ResumeLayout(false);
    this.groupBox2.ResumeLayout(false);
    this.ResumeLayout(false);
  }

  public frmPreferences() => this.InitializeComponent();

  private void frmPreferences_Load(object sender, EventArgs e)
  {
    for (int index = 0; index < MainProcess.CurrencyManager.AvailableCurrencies.Count; ++index)
      this.cmbCurrency.Items.Add((object) MainProcess.CurrencyManager.AvailableCurrencies[index].CurrencyName);
    this.cmbCurrency.Text = MainProcess.CurrencyManager.SelectedCurrency.CurrencyName;
    this.cmbSalary.Items.Add((object) "Weekly");
    this.cmbSalary.Items.Add((object) "Monthly");
    this.cmbSalary.Items.Add((object) "Yearly");
    this.cmbSalary.SelectedIndex = (int) MainProcess.CurrencyManager.SelectedSalaryView;
  }

  private void btnSave_Click(object sender, EventArgs e)
  {
    MainProcess.CurrencyManager.SetCurrency(this.cmbCurrency.Text);
    MainProcess.CurrencyManager.SetSalaryView((SalaryView) this.cmbSalary.SelectedIndex);
    this.Close();
  }
}
