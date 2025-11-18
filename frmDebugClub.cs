// Decompiled with JetBrains decompiler
// Type: FMEditorLive.frmDebugClub
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.FMObjects;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace FMEditorLive;

public class frmDebugClub : Form
{
  private IContainer components;
  private NumericUpDown numAddress;
  private TextBox txtValue;
  private DataGridView dgvValues;
  private DataGridViewTextBoxColumn clmOffset;
  private DataGridViewTextBoxColumn clmValue;
  private DataGridViewTextBoxColumn clmValueHex;
  private CheckBox chkIsShort;
  private PropertyGrid propertyGrid1;
  private Club CClub;

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    DataGridViewCellStyle gridViewCellStyle = new DataGridViewCellStyle();
    this.numAddress = new NumericUpDown();
    this.txtValue = new TextBox();
    this.dgvValues = new DataGridView();
    this.clmOffset = new DataGridViewTextBoxColumn();
    this.clmValue = new DataGridViewTextBoxColumn();
    this.clmValueHex = new DataGridViewTextBoxColumn();
    this.chkIsShort = new CheckBox();
    this.propertyGrid1 = new PropertyGrid();
    this.numAddress.BeginInit();
    ((ISupportInitialize) this.dgvValues).BeginInit();
    this.SuspendLayout();
    this.numAddress.Location = new Point(12, 12);
    this.numAddress.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numAddress.Name = "numAddress";
    this.numAddress.Size = new Size(107, 21);
    this.numAddress.TabIndex = 0;
    this.numAddress.ValueChanged += new EventHandler(this.numAddress_ValueChanged);
    this.txtValue.Location = new Point(125, 11);
    this.txtValue.Name = "txtValue";
    this.txtValue.Size = new Size(100, 21);
    this.txtValue.TabIndex = 2;
    this.dgvValues.AllowUserToAddRows = false;
    this.dgvValues.AllowUserToDeleteRows = false;
    this.dgvValues.AllowUserToResizeRows = false;
    this.dgvValues.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
    this.dgvValues.BackgroundColor = SystemColors.Control;
    this.dgvValues.BorderStyle = BorderStyle.Fixed3D;
    this.dgvValues.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    this.dgvValues.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvValues.Columns.AddRange((DataGridViewColumn) this.clmOffset, (DataGridViewColumn) this.clmValue, (DataGridViewColumn) this.clmValueHex);
    this.dgvValues.GridColor = SystemColors.Control;
    this.dgvValues.Location = new Point(12, 38);
    this.dgvValues.Margin = new Padding(2, 3, 2, 3);
    this.dgvValues.MultiSelect = false;
    this.dgvValues.Name = "dgvValues";
    this.dgvValues.ReadOnly = true;
    this.dgvValues.RowHeadersVisible = false;
    this.dgvValues.RowTemplate.Height = 20;
    this.dgvValues.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    this.dgvValues.Size = new Size(268, 212);
    this.dgvValues.TabIndex = 3;
    gridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    this.clmOffset.DefaultCellStyle = gridViewCellStyle;
    this.clmOffset.HeaderText = "Offset";
    this.clmOffset.Name = "clmOffset";
    this.clmOffset.ReadOnly = true;
    this.clmOffset.Width = 50;
    this.clmValue.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.clmValue.HeaderText = "Value";
    this.clmValue.Name = "clmValue";
    this.clmValue.ReadOnly = true;
    this.clmValueHex.HeaderText = "ValueHex";
    this.clmValueHex.Name = "clmValueHex";
    this.clmValueHex.ReadOnly = true;
    this.chkIsShort.AutoSize = true;
    this.chkIsShort.Location = new Point(231, 15);
    this.chkIsShort.Name = "chkIsShort";
    this.chkIsShort.Size = new Size(51, 17);
    this.chkIsShort.TabIndex = 4;
    this.chkIsShort.Text = "short";
    this.chkIsShort.UseVisualStyleBackColor = true;
    this.propertyGrid1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.propertyGrid1.Location = new Point(286, 11);
    this.propertyGrid1.Name = "propertyGrid1";
    this.propertyGrid1.Size = new Size(252, 239);
    this.propertyGrid1.TabIndex = 5;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(550, 262);
    this.Controls.Add((Control) this.propertyGrid1);
    this.Controls.Add((Control) this.chkIsShort);
    this.Controls.Add((Control) this.dgvValues);
    this.Controls.Add((Control) this.txtValue);
    this.Controls.Add((Control) this.numAddress);
    this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 161);
    this.Name = nameof (frmDebugClub);
    this.Text = "frmResearchClub";
    this.numAddress.EndInit();
    ((ISupportInitialize) this.dgvValues).EndInit();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  public frmDebugClub(Club club)
  {
    this.InitializeComponent();
    
    // Handle DataError events when FM process closes
    this.dgvValues.DataError += DataGridView_DataError;
    
    this.CClub = club;
    this.propertyGrid1.SelectedObject = (object) this.CClub;
    this.dgvValues.Rows.Add((object) "Clubs", (object) MainProcess.ReadInt(MainProcess.GimmeArray(24)).ToString("x"));
    this.dgvValues.Rows.Add((object) "Persons", (object) MainProcess.ReadInt(MainProcess.GimmeArray(112 /*0x70*/)).ToString("x"));
    for (int offset = 0; offset < 244; offset += 8)
    {
      string str = offset.ToString("x");
      if (offset == 24)
        str = "Clubs";
      else if (offset == 112 /*0x70*/)
        str = "Persons";
      int num = MainProcess.ReadArraySize(MainProcess.GimmeArray(offset));
      this.dgvValues.Rows.Add((object) str, (object) MainProcess.ReadInt(MainProcess.GimmeArray(offset)).ToString("X8"), (object) num);
    }
  }

  private void DataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
  {
    // Suppress the error when FM2014 closes - just show empty/default values
    e.ThrowException = false;
  }

  private void numAddress_ValueChanged(object sender, EventArgs e)
  {
    if (this.chkIsShort.Checked)
      this.txtValue.Text = (this.CClub.WhatIsHere((int) this.numAddress.Value) & (int) ushort.MaxValue).ToString();
    else
      this.txtValue.Text = this.CClub.WhatIsHere((int) this.numAddress.Value).ToString();
  }
}
