// Decompiled with JetBrains decompiler
// Type: FMEditorLive.frmStadium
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

public class frmStadium : Form
{
  private Stadium cStadium;
  private IContainer components;
  private TableLayoutPanel tblInformation;
  private Label lblStadiumName;
  private Label lblStadiumID;
  private Label label1;
  private Label label2;
  private TextBox txtStadiumName;
  private TextBox txtStadiumID;
  private Label label3;
  private Label label4;
  private Label label5;
  private Label label6;
  private Label label7;
  private NumericUpDown numCapacity;
  private NumericUpDown numSeatingCapacity;
  private NumericUpDown numExpansionCapacity;
  private NumericUpDown numPitchCondition;
  private DateTimePicker datBuildDate;
  private Button btnSaveChanges;
  private Button btnRefresh;

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.tblInformation = new TableLayoutPanel();
    this.lblStadiumName = new Label();
    this.lblStadiumID = new Label();
    this.label1 = new Label();
    this.label2 = new Label();
    this.txtStadiumName = new TextBox();
    this.txtStadiumID = new TextBox();
    this.label3 = new Label();
    this.label4 = new Label();
    this.label5 = new Label();
    this.label6 = new Label();
    this.label7 = new Label();
    this.numCapacity = new NumericUpDown();
    this.numSeatingCapacity = new NumericUpDown();
    this.numExpansionCapacity = new NumericUpDown();
    this.numPitchCondition = new NumericUpDown();
    this.datBuildDate = new DateTimePicker();
    this.btnSaveChanges = new Button();
    this.btnRefresh = new Button();
    this.tblInformation.SuspendLayout();
    this.numCapacity.BeginInit();
    this.numSeatingCapacity.BeginInit();
    this.numExpansionCapacity.BeginInit();
    this.numPitchCondition.BeginInit();
    this.SuspendLayout();

    // tblInformation
    this.tblInformation.ColumnCount = 2;
    this.tblInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
    this.tblInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tblInformation.Controls.Add(this.label1, 0, 0);
    this.tblInformation.Controls.Add(this.txtStadiumID, 1, 0);
    this.tblInformation.Controls.Add(this.label2, 0, 1);
    this.tblInformation.Controls.Add(this.txtStadiumName, 1, 1);
    this.tblInformation.Controls.Add(this.label3, 0, 2);
    this.tblInformation.Controls.Add(this.numCapacity, 1, 2);
    this.tblInformation.Controls.Add(this.label4, 0, 3);
    this.tblInformation.Controls.Add(this.numSeatingCapacity, 1, 3);
    this.tblInformation.Controls.Add(this.label5, 0, 4);
    this.tblInformation.Controls.Add(this.numExpansionCapacity, 1, 4);
    this.tblInformation.Controls.Add(this.label6, 0, 5);
    this.tblInformation.Controls.Add(this.numPitchCondition, 1, 5);
    this.tblInformation.Controls.Add(this.label7, 0, 6);
    this.tblInformation.Controls.Add(this.datBuildDate, 1, 6);
    this.tblInformation.Dock = DockStyle.Fill;
    this.tblInformation.Location = new Point(12, 70);
    this.tblInformation.Name = "tblInformation";
    this.tblInformation.RowCount = 7;
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
    this.tblInformation.Size = new Size(360, 210);
    this.tblInformation.TabIndex = 0;

    // lblStadiumName
    this.lblStadiumName.AutoSize = true;
    this.lblStadiumName.Font = new Font("Microsoft Sans Serif", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte)0);
    this.lblStadiumName.Location = new Point(12, 9);
    this.lblStadiumName.Name = "lblStadiumName";
    this.lblStadiumName.Size = new Size(120, 24);
    this.lblStadiumName.TabIndex = 1;
    this.lblStadiumName.Text = "Stadium Name";

    // lblStadiumID
    this.lblStadiumID.AutoSize = true;
    this.lblStadiumID.Location = new Point(138, 18);
    this.lblStadiumID.Name = "lblStadiumID";
    this.lblStadiumID.Size = new Size(25, 13);
    this.lblStadiumID.TabIndex = 2;
    this.lblStadiumID.Text = "(ID)";

    // label1
    this.label1.Anchor = AnchorStyles.Left;
    this.label1.AutoSize = true;
    this.label1.Location = new Point(3, 7);
    this.label1.Name = "label1";
    this.label1.Size = new Size(18, 13);
    this.label1.TabIndex = 3;
    this.label1.Text = "ID";

    // label2
    this.label2.Anchor = AnchorStyles.Left;
    this.label2.AutoSize = true;
    this.label2.Location = new Point(3, 37);
    this.label2.Name = "label2";
    this.label2.Size = new Size(34, 13);
    this.label2.TabIndex = 4;
    this.label2.Text = "Name";

    // txtStadiumName
    this.txtStadiumName.Location = new Point(153, 34);
    this.txtStadiumName.Name = "txtStadiumName";
    this.txtStadiumName.ReadOnly = true;
    this.txtStadiumName.Size = new Size(190, 20);
    this.txtStadiumName.TabIndex = 5;

    // txtStadiumID
    this.txtStadiumID.Location = new Point(153, 4);
    this.txtStadiumID.Name = "txtStadiumID";
    this.txtStadiumID.ReadOnly = true;
    this.txtStadiumID.Size = new Size(109, 20);
    this.txtStadiumID.TabIndex = 6;

    // label3
    this.label3.Anchor = AnchorStyles.Left;
    this.label3.AutoSize = true;
    this.label3.Location = new Point(3, 67);
    this.label3.Name = "label3";
    this.label3.Size = new Size(52, 13);
    this.label3.TabIndex = 7;
    this.label3.Text = "Capacity";

    // label4
    this.label4.Anchor = AnchorStyles.Left;
    this.label4.AutoSize = true;
    this.label4.Location = new Point(3, 97);
    this.label4.Name = "label4";
    this.label4.Size = new Size(95, 13);
    this.label4.TabIndex = 8;
    this.label4.Text = "Seating Capacity";

    // label5
    this.label5.Anchor = AnchorStyles.Left;
    this.label5.AutoSize = true;
    this.label5.Location = new Point(3, 127);
    this.label5.Name = "label5";
    this.label5.Size = new Size(108, 13);
    this.label5.TabIndex = 9;
    this.label5.Text = "Expansion Capacity";

    // label6
    this.label6.Anchor = AnchorStyles.Left;
    this.label6.AutoSize = true;
    this.label6.Location = new Point(3, 157);
    this.label6.Name = "label6";
    this.label6.Size = new Size(85, 13);
    this.label6.TabIndex = 10;
    this.label6.Text = "Pitch Condition";

    // numCapacity
    this.numCapacity.Location = new Point(153, 64);
    this.numCapacity.Maximum = new Decimal(new int[4] { 100000, 0, 0, 0 });
    this.numCapacity.Minimum = new Decimal(new int[4] { 1, 0, 0, 0 });
    this.numCapacity.Name = "numCapacity";
    this.numCapacity.Size = new Size(120, 20);
    this.numCapacity.TabIndex = 11;

    // numSeatingCapacity
    this.numSeatingCapacity.Location = new Point(153, 94);
    this.numSeatingCapacity.Maximum = new Decimal(new int[4] { 100000, 0, 0, 0 });
    this.numSeatingCapacity.Minimum = new Decimal(new int[4] { 1, 0, 0, 0 });
    this.numSeatingCapacity.Name = "numSeatingCapacity";
    this.numSeatingCapacity.Size = new Size(120, 20);
    this.numSeatingCapacity.TabIndex = 12;

    // numExpansionCapacity
    this.numExpansionCapacity.Location = new Point(153, 124);
    this.numExpansionCapacity.Maximum = new Decimal(new int[4] { 100000, 0, 0, 0 });
    this.numExpansionCapacity.Minimum = new Decimal(new int[4] { 1, 0, 0, 0 });
    this.numExpansionCapacity.Name = "numExpansionCapacity";
    this.numExpansionCapacity.Size = new Size(120, 20);
    this.numExpansionCapacity.TabIndex = 13;

    // numPitchCondition
    this.numPitchCondition.Location = new Point(153, 154);
    this.numPitchCondition.Maximum = new Decimal(new int[4] { 255, 0, 0, 0 });
    this.numPitchCondition.Minimum = new Decimal(new int[4] { 0, 0, 0, 0 });
    this.numPitchCondition.Name = "numPitchCondition";
    this.numPitchCondition.Size = new Size(120, 20);
    this.numPitchCondition.TabIndex = 14;

    // label7
    this.label7.Anchor = AnchorStyles.Left;
    this.label7.AutoSize = true;
    this.label7.Location = new Point(3, 187);
    this.label7.Name = "label7";
    this.label7.Size = new Size(60, 13);
    this.label7.TabIndex = 15;
    this.label7.Text = "Build Date";

    // datBuildDate
    this.datBuildDate.Location = new Point(153, 184);
    this.datBuildDate.Name = "datBuildDate";
    this.datBuildDate.Size = new Size(200, 20);
    this.datBuildDate.TabIndex = 16;

    // btnSaveChanges
    this.btnSaveChanges.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
    this.btnSaveChanges.Location = new Point(297, 286);
    this.btnSaveChanges.Name = "btnSaveChanges";
    this.btnSaveChanges.Size = new Size(75, 23);
    this.btnSaveChanges.TabIndex = 17;
    this.btnSaveChanges.Text = "Save";
    this.btnSaveChanges.UseVisualStyleBackColor = true;
    this.btnSaveChanges.Click += new EventHandler(this.btnSaveChanges_Click);

    // btnRefresh
    this.btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
    this.btnRefresh.Location = new Point(216, 286);
    this.btnRefresh.Name = "btnRefresh";
    this.btnRefresh.Size = new Size(75, 23);
    this.btnRefresh.TabIndex = 18;
    this.btnRefresh.Text = "Refresh";
    this.btnRefresh.UseVisualStyleBackColor = true;
    this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);

    // frmStadium
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(384, 321);
    this.Controls.Add(this.btnRefresh);
    this.Controls.Add(this.btnSaveChanges);
    this.Controls.Add(this.lblStadiumID);
    this.Controls.Add(this.lblStadiumName);
    this.Controls.Add(this.tblInformation);
    this.Name = "frmStadium";
    this.Text = "Stadium Information";
    this.tblInformation.ResumeLayout(false);
    this.tblInformation.PerformLayout();
    this.numCapacity.EndInit();
    this.numSeatingCapacity.EndInit();
    this.numExpansionCapacity.EndInit();
    this.numPitchCondition.EndInit();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  public frmStadium(Stadium stadium)
  {
    this.InitializeComponent();
    this.cStadium = stadium;
    this.RefreshControls();
  }

  private void RefreshControls()
  {
    this.lblStadiumName.Text = this.cStadium.Name;
    this.lblStadiumID.Text = $"(ID: {this.cStadium.ID.ToString()})";
    this.txtStadiumID.Text = this.cStadium.ID.ToString();
    this.txtStadiumName.Text = this.cStadium.Name;
    this.numCapacity.Value = (Decimal)this.cStadium.Capacity;
    this.numSeatingCapacity.Value = (Decimal)this.cStadium.SeatingCapacity;
    this.numExpansionCapacity.Value = (Decimal)this.cStadium.ExpansionCapacity;
    this.numPitchCondition.Value = (Decimal)this.cStadium.PitchCondition;
    this.datBuildDate.Value = this.cStadium.BuildDate;
  }

  private void btnSaveChanges_Click(object sender, EventArgs e)
  {
    this.cStadium.Capacity = (int)this.numCapacity.Value;
    this.cStadium.SeatingCapacity = (int)this.numSeatingCapacity.Value;
    this.cStadium.ExpansionCapacity = (int)this.numExpansionCapacity.Value;
    this.cStadium.PitchCondition = (byte)this.numPitchCondition.Value;
    this.cStadium.BuildDate = this.datBuildDate.Value;
  }

  private void btnRefresh_Click(object sender, EventArgs e)
  {
    this.RefreshControls();
  }
}
