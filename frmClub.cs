// Decompiled with JetBrains decompiler
// Type: FMEditorLive.frmClub
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.FMObjects;
using FMEditorLive.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;

#nullable disable
namespace FMEditorLive;

public class frmClub : Form
{
  private IContainer components;
  private TabControl tabControl1;
  private TabPage tabInformation;
  private TabPage tabFinances;
  private TabPage tabPage3;
  private PictureBox picClubLogo;
  private Label lblClubName;
  private Label lblClubID;
  private TableLayoutPanel tblInformation;
  private Label label1;
  private Label label2;
  private TableLayoutPanel tableLayoutPanel2;
  private Label lblBalance;
  private Label lblTransferBudget;
  private Label lblWageBudget;
  private Label label3;
  private Label label4;
  private TextBox txtClubName;
  private TextBox txtClubID;
  private NumericUpDown numChairmanStatus;
  private Label label8;
  private Label label9;
  private NumericUpDown numReputation;
  private NumericUpDown numTeamBalance;
  private NumericUpDown numTransferBudget;
  private NumericUpDown numWageBudget;
  private DataGridView dgvKitRecords;
  private DataGridViewTextBoxColumn clmIndex;
  private DataGridViewTextBoxColumn clmKitType;
  private DataGridViewTextBoxColumn clmRecord;
  private GroupBox groupBox1;
  private PictureBox picKitPreview;
  private Button btnSaveChanges;
  private PropertyGrid prtKitProperties;
  private Button btnRefresh;
  private Button btnStyleUp;
  private Button btnStyleDown;
  private TabPage tabTeams;
  private Label label5;
  private Label label6;
  private NumericUpDown numTrainingFacilities;
  private NumericUpDown numYouthFacilities;
  private ComboBox cmbTeamsList;
  private DataGridView dgvPlayerList;
  private Button btnHealAll;
  private Button btnSuperfit;
  private Button btnSupermax;
  private Label label7;
  private NumericUpDown numYouthRecruitment;
  private Label lblMaxWage;
  private NumericUpDown numMaxWage;
  private Label label10;
  private NumericUpDown numJuniorCoaching;
  private Button button1;
  private Label label13;
  private LinkLabel linkLblMainStadium;
  private Label label14;
  private LinkLabel linkLblReserveStadium;
  private Label lblTransferBudgetRemaining;
  private NumericUpDown numTransferBudgetRemain;
  private Label lblClubYearFounded;
  private Label lblClubMorale;
  private NumericUpDown numClubMorale;
  private NumericUpDown numYearFounded;
  private DataGridViewTextBoxColumn clmTeamPlayerID;
  private DataGridViewTextBoxColumn clmName;
  private DataGridViewTextBoxColumn clmAge;
  private DataGridViewTextBoxColumn clmPosition;
  private DataGridViewTextBoxColumn clmCA;
  private DataGridViewTextBoxColumn clmPA;
  private DataGridViewTextBoxColumn clmCurrentRep;
  private DataGridViewTextBoxColumn clmHomeRep;
  private DataGridViewTextBoxColumn clmWorldRep;
  private DataGridViewTextBoxColumn clmMatchFitness;
  private DataGridViewTextBoxColumn clmFitness;
  private DataGridViewTextBoxColumn clmJade;
  private DataGridViewTextBoxColumn clmType;
  private DataGridViewCheckBoxColumn clmInjured;
  private Button butInspireHappinessAll;
  private NumericUpDown numAvgAttend;
  private NumericUpDown numMinAttend;
  private NumericUpDown numMaxAttend;
  private Label lblAvgAttend;
  private Label lblMinAttend;
  private Label lblMaxAttend;
  private Club cClub;
  private Image imgLogo;
  private Image imgKitPreview;

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    DataGridViewCellStyle gridViewCellStyle1 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle2 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle3 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle4 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle5 = new DataGridViewCellStyle();
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (frmClub));
    this.tabControl1 = new TabControl();
    this.tabInformation = new TabPage();
    this.tblInformation = new TableLayoutPanel();
    this.numAvgAttend = new NumericUpDown();
    this.numMinAttend = new NumericUpDown();
    this.numMaxAttend = new NumericUpDown();
    this.numChairmanStatus = new NumericUpDown();
    this.label8 = new Label();
    this.txtClubName = new TextBox();
    this.label1 = new Label();
    this.label2 = new Label();
    this.txtClubID = new TextBox();
    this.label9 = new Label();
    this.numReputation = new NumericUpDown();
    this.label5 = new Label();
    this.label6 = new Label();
    this.numTrainingFacilities = new NumericUpDown();
    this.numYouthFacilities = new NumericUpDown();
    this.label7 = new Label();
    this.label10 = new Label();
    this.numYouthRecruitment = new NumericUpDown();
    this.numJuniorCoaching = new NumericUpDown();
    this.lblClubYearFounded = new Label();
    this.lblClubMorale = new Label();
    this.numClubMorale = new NumericUpDown();
    this.numYearFounded = new NumericUpDown();
    this.label14 = new Label();
    this.linkLblReserveStadium = new LinkLabel();
    this.label13 = new Label();
    this.linkLblMainStadium = new LinkLabel();
    this.lblAvgAttend = new Label();
    this.lblMinAttend = new Label();
    this.lblMaxAttend = new Label();
    this.tabFinances = new TabPage();
    this.tableLayoutPanel2 = new TableLayoutPanel();
    this.lblBalance = new Label();
    this.lblTransferBudget = new Label();
    this.lblWageBudget = new Label();
    this.numTeamBalance = new NumericUpDown();
    this.numTransferBudget = new NumericUpDown();
    this.numWageBudget = new NumericUpDown();
    this.lblMaxWage = new Label();
    this.numMaxWage = new NumericUpDown();
    this.lblTransferBudgetRemaining = new Label();
    this.numTransferBudgetRemain = new NumericUpDown();
    this.tabPage3 = new TabPage();
    this.btnStyleUp = new Button();
    this.btnStyleDown = new Button();
    this.groupBox1 = new GroupBox();
    this.picKitPreview = new PictureBox();
    this.prtKitProperties = new PropertyGrid();
    this.dgvKitRecords = new DataGridView();
    this.clmIndex = new DataGridViewTextBoxColumn();
    this.clmKitType = new DataGridViewTextBoxColumn();
    this.clmRecord = new DataGridViewTextBoxColumn();
    this.tabTeams = new TabPage();
    this.button1 = new Button();
    this.btnHealAll = new Button();
    this.dgvPlayerList = new DataGridView();
    this.clmTeamPlayerID = new DataGridViewTextBoxColumn();
    this.clmName = new DataGridViewTextBoxColumn();
    this.clmAge = new DataGridViewTextBoxColumn();
    this.clmPosition = new DataGridViewTextBoxColumn();
    this.clmCA = new DataGridViewTextBoxColumn();
    this.clmPA = new DataGridViewTextBoxColumn();
    this.clmCurrentRep = new DataGridViewTextBoxColumn();
    this.clmHomeRep = new DataGridViewTextBoxColumn();
    this.clmWorldRep = new DataGridViewTextBoxColumn();
    this.clmMatchFitness = new DataGridViewTextBoxColumn();
    this.clmFitness = new DataGridViewTextBoxColumn();
    this.clmJade = new DataGridViewTextBoxColumn();
    this.clmType = new DataGridViewTextBoxColumn();
    this.clmInjured = new DataGridViewCheckBoxColumn();
    this.cmbTeamsList = new ComboBox();
    this.lblClubName = new Label();
    this.lblClubID = new Label();
    this.label3 = new Label();
    this.label4 = new Label();
    this.btnSaveChanges = new Button();
    this.btnRefresh = new Button();
    this.picClubLogo = new PictureBox();
    this.butInspireHappinessAll = new Button();
    this.btnSuperfit = new Button();
    this.btnSupermax = new Button();
    this.tabControl1.SuspendLayout();
    this.tabInformation.SuspendLayout();
    this.tblInformation.SuspendLayout();
    this.numAvgAttend.BeginInit();
    this.numMinAttend.BeginInit();
    this.numMaxAttend.BeginInit();
    this.numChairmanStatus.BeginInit();
    this.numReputation.BeginInit();
    this.numTrainingFacilities.BeginInit();
    this.numYouthFacilities.BeginInit();
    this.numYouthRecruitment.BeginInit();
    this.numJuniorCoaching.BeginInit();
    this.numClubMorale.BeginInit();
    this.numYearFounded.BeginInit();
    this.tabFinances.SuspendLayout();
    this.tableLayoutPanel2.SuspendLayout();
    this.numTeamBalance.BeginInit();
    this.numTransferBudget.BeginInit();
    this.numWageBudget.BeginInit();
    this.numMaxWage.BeginInit();
    this.numTransferBudgetRemain.BeginInit();
    this.tabPage3.SuspendLayout();
    this.groupBox1.SuspendLayout();
    ((ISupportInitialize) this.picKitPreview).BeginInit();
    ((ISupportInitialize) this.dgvKitRecords).BeginInit();
    this.tabTeams.SuspendLayout();
    ((ISupportInitialize) this.dgvPlayerList).BeginInit();
    ((ISupportInitialize) this.picClubLogo).BeginInit();
    this.SuspendLayout();
    this.tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.tabControl1.Controls.Add((Control) this.tabInformation);
    this.tabControl1.Controls.Add((Control) this.tabFinances);
    this.tabControl1.Controls.Add((Control) this.tabPage3);
    this.tabControl1.Controls.Add((Control) this.tabTeams);
    this.tabControl1.Location = new Point(12, 82);
    this.tabControl1.Name = "tabControl1";
    this.tabControl1.SelectedIndex = 0;
    this.tabControl1.Size = new Size(842, 398);
    this.tabControl1.SizeMode = TabSizeMode.Fixed;
    this.tabControl1.TabIndex = 0;
    this.tabInformation.BackColor = Color.White;
    this.tabInformation.Controls.Add((Control) this.tblInformation);
    this.tabInformation.ForeColor = Color.Black;
    this.tabInformation.Location = new Point(4, 22);
    this.tabInformation.Name = "tabInformation";
    this.tabInformation.Padding = new Padding(3);
    this.tabInformation.Size = new Size(834, 372);
    this.tabInformation.TabIndex = 0;
    this.tabInformation.Text = "Information";
    this.tblInformation.ColumnCount = 2;
    this.tblInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
    this.tblInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tblInformation.Controls.Add((Control) this.numAvgAttend, 1, 12);
    this.tblInformation.Controls.Add((Control) this.numMinAttend, 1, 11);
    this.tblInformation.Controls.Add((Control) this.numMaxAttend, 1, 10);
    this.tblInformation.Controls.Add((Control) this.numChairmanStatus, 1, 3);
    this.tblInformation.Controls.Add((Control) this.label8, 0, 2);
    this.tblInformation.Controls.Add((Control) this.txtClubName, 1, 1);
    this.tblInformation.Controls.Add((Control) this.label1, 0, 0);
    this.tblInformation.Controls.Add((Control) this.label2, 0, 1);
    this.tblInformation.Controls.Add((Control) this.txtClubID, 1, 0);
    this.tblInformation.Controls.Add((Control) this.label9, 0, 3);
    this.tblInformation.Controls.Add((Control) this.numReputation, 1, 2);
    this.tblInformation.Controls.Add((Control) this.label5, 0, 4);
    this.tblInformation.Controls.Add((Control) this.label6, 0, 5);
    this.tblInformation.Controls.Add((Control) this.numTrainingFacilities, 1, 4);
    this.tblInformation.Controls.Add((Control) this.numYouthFacilities, 1, 5);
    this.tblInformation.Controls.Add((Control) this.label7, 0, 7);
    this.tblInformation.Controls.Add((Control) this.label10, 0, 6);
    this.tblInformation.Controls.Add((Control) this.numYouthRecruitment, 1, 7);
    this.tblInformation.Controls.Add((Control) this.numJuniorCoaching, 1, 6);
    this.tblInformation.Controls.Add((Control) this.lblClubYearFounded, 0, 8);
    this.tblInformation.Controls.Add((Control) this.lblClubMorale, 0, 9);
    this.tblInformation.Controls.Add((Control) this.numClubMorale, 1, 9);
    this.tblInformation.Controls.Add((Control) this.numYearFounded, 1, 8);
    this.tblInformation.Controls.Add((Control) this.label14, 0, 14);
    this.tblInformation.Controls.Add((Control) this.linkLblReserveStadium, 1, 14);
    this.tblInformation.Controls.Add((Control) this.label13, 0, 13);
    this.tblInformation.Controls.Add((Control) this.linkLblMainStadium, 1, 13);
    this.tblInformation.Controls.Add((Control) this.lblAvgAttend, 0, 10);
    this.tblInformation.Controls.Add((Control) this.lblMinAttend, 0, 11);
    this.tblInformation.Controls.Add((Control) this.lblMaxAttend, 0, 12);
    this.tblInformation.Dock = DockStyle.Fill;
    this.tblInformation.Location = new Point(3, 3);
    this.tblInformation.Name = "tblInformation";
    this.tblInformation.RowCount = 16 /*0x10*/;
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
    this.tblInformation.Size = new Size(828, 366);
    this.tblInformation.TabIndex = 0;
    this.numAvgAttend.Location = new Point(153, 291);
    this.numAvgAttend.Maximum = new Decimal(new int[4]
    {
      500000,
      0,
      0,
      0
    });
    this.numAvgAttend.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numAvgAttend.Name = "numAvgAttend";
    this.numAvgAttend.Size = new Size(97, 21);
    this.numAvgAttend.TabIndex = 10;
    this.numAvgAttend.Value = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numMinAttend.Location = new Point(153, 267);
    this.numMinAttend.Maximum = new Decimal(new int[4]
    {
      500000,
      0,
      0,
      0
    });
    this.numMinAttend.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numMinAttend.Name = "numMinAttend";
    this.numMinAttend.Size = new Size(97, 21);
    this.numMinAttend.TabIndex = 10;
    this.numMinAttend.Value = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numMaxAttend.Location = new Point(153, 243);
    this.numMaxAttend.Maximum = new Decimal(new int[4]
    {
      500000,
      0,
      0,
      0
    });
    this.numMaxAttend.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numMaxAttend.Name = "numMaxAttend";
    this.numMaxAttend.Size = new Size(97, 21);
    this.numMaxAttend.TabIndex = 10;
    this.numMaxAttend.Value = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numChairmanStatus.Location = new Point(153, 75);
    this.numChairmanStatus.Maximum = new Decimal(new int[4]
    {
      (int) short.MaxValue,
      0,
      0,
      0
    });
    this.numChairmanStatus.Name = "numChairmanStatus";
    this.numChairmanStatus.Size = new Size(97, 21);
    this.numChairmanStatus.TabIndex = 10;
    this.label8.Anchor = AnchorStyles.Left;
    this.label8.AutoSize = true;
    this.label8.Location = new Point(3, 53);
    this.label8.Name = "label8";
    this.label8.Size = new Size(60, 13);
    this.label8.TabIndex = 7;
    this.label8.Text = "Reputation";
    this.txtClubName.Location = new Point(153, 27);
    this.txtClubName.Name = "txtClubName";
    this.txtClubName.ReadOnly = true;
    this.txtClubName.Size = new Size(190, 21);
    this.txtClubName.TabIndex = 6;
    this.label1.Anchor = AnchorStyles.Left;
    this.label1.AutoSize = true;
    this.label1.Location = new Point(3, 5);
    this.label1.Name = "label1";
    this.label1.Size = new Size(18, 13);
    this.label1.TabIndex = 3;
    this.label1.Text = "ID";
    this.label2.Anchor = AnchorStyles.Left;
    this.label2.AutoSize = true;
    this.label2.Location = new Point(3, 29);
    this.label2.Name = "label2";
    this.label2.Size = new Size(34, 13);
    this.label2.TabIndex = 4;
    this.label2.Text = "Name";
    this.txtClubID.Location = new Point(153, 3);
    this.txtClubID.Name = "txtClubID";
    this.txtClubID.ReadOnly = true;
    this.txtClubID.Size = new Size(109, 21);
    this.txtClubID.TabIndex = 5;
    this.label9.Anchor = AnchorStyles.Left;
    this.label9.AutoSize = true;
    this.label9.Location = new Point(3, 77);
    this.label9.Name = "label9";
    this.label9.Size = new Size(86, 13);
    this.label9.TabIndex = 8;
    this.label9.Text = "Chairman Status";
    this.numReputation.Location = new Point(153, 51);
    this.numReputation.Maximum = new Decimal(new int[4]
    {
      (int) short.MaxValue,
      0,
      0,
      0
    });
    this.numReputation.Name = "numReputation";
    this.numReputation.Size = new Size(97, 21);
    this.numReputation.TabIndex = 9;
    this.label5.Anchor = AnchorStyles.Left;
    this.label5.AutoSize = true;
    this.label5.Location = new Point(3, 101);
    this.label5.Name = "label5";
    this.label5.Size = new Size(88, 13);
    this.label5.TabIndex = 11;
    this.label5.Text = "Training Facilities";
    this.label6.Anchor = AnchorStyles.Left;
    this.label6.AutoSize = true;
    this.label6.Location = new Point(3, 125);
    this.label6.Name = "label6";
    this.label6.Size = new Size(78, 13);
    this.label6.TabIndex = 12;
    this.label6.Text = "Youth Facilities";
    this.numTrainingFacilities.Location = new Point(153, 99);
    this.numTrainingFacilities.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numTrainingFacilities.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      int.MinValue
    });
    this.numTrainingFacilities.Name = "numTrainingFacilities";
    this.numTrainingFacilities.Size = new Size(97, 21);
    this.numTrainingFacilities.TabIndex = 13;
    this.numYouthFacilities.Location = new Point(153, 123);
    this.numYouthFacilities.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numYouthFacilities.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      int.MinValue
    });
    this.numYouthFacilities.Name = "numYouthFacilities";
    this.numYouthFacilities.Size = new Size(97, 21);
    this.numYouthFacilities.TabIndex = 14;
    this.label7.Anchor = AnchorStyles.Left;
    this.label7.AutoSize = true;
    this.label7.Location = new Point(3, 173);
    this.label7.Name = "label7";
    this.label7.Size = new Size(139, 13);
    this.label7.TabIndex = 15;
    this.label7.Text = "Youth Recruitment Network";
    this.label10.Anchor = AnchorStyles.Left;
    this.label10.AutoSize = true;
    this.label10.Location = new Point(3, 149);
    this.label10.Name = "label10";
    this.label10.Size = new Size(83, 13);
    this.label10.TabIndex = 18;
    this.label10.Text = "Junior Coaching";
    this.numYouthRecruitment.Location = new Point(153, 171);
    this.numYouthRecruitment.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numYouthRecruitment.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      int.MinValue
    });
    this.numYouthRecruitment.Name = "numYouthRecruitment";
    this.numYouthRecruitment.Size = new Size(97, 21);
    this.numYouthRecruitment.TabIndex = 16 /*0x10*/;
    this.numJuniorCoaching.Location = new Point(153, 147);
    this.numJuniorCoaching.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numJuniorCoaching.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      int.MinValue
    });
    this.numJuniorCoaching.Name = "numJuniorCoaching";
    this.numJuniorCoaching.Size = new Size(97, 21);
    this.numJuniorCoaching.TabIndex = 17;
    this.lblClubYearFounded.Anchor = AnchorStyles.Left;
    this.lblClubYearFounded.AutoSize = true;
    this.lblClubYearFounded.Location = new Point(3, 197);
    this.lblClubYearFounded.Name = "lblClubYearFounded";
    this.lblClubYearFounded.Size = new Size(74, 13);
    this.lblClubYearFounded.TabIndex = 27;
    this.lblClubYearFounded.Text = "Year Founded";
    this.lblClubMorale.Anchor = AnchorStyles.Left;
    this.lblClubMorale.AutoSize = true;
    this.lblClubMorale.Location = new Point(3, 221);
    this.lblClubMorale.Name = "lblClubMorale";
    this.lblClubMorale.Size = new Size(63 /*0x3F*/, 13);
    this.lblClubMorale.TabIndex = 28;
    this.lblClubMorale.Text = "Club Morale";
    this.numClubMorale.Location = new Point(153, 219);
    this.numClubMorale.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numClubMorale.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      int.MinValue
    });
    this.numClubMorale.Name = "numClubMorale";
    this.numClubMorale.Size = new Size(97, 21);
    this.numClubMorale.TabIndex = 30;
    this.numYearFounded.Location = new Point(153, 195);
    this.numYearFounded.Maximum = new Decimal(new int[4]
    {
      2013,
      0,
      0,
      0
    });
    this.numYearFounded.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      int.MinValue
    });
    this.numYearFounded.Name = "numYearFounded";
    this.numYearFounded.Size = new Size(97, 21);
    this.numYearFounded.TabIndex = 31 /*0x1F*/;
    this.numYearFounded.Value = new Decimal(new int[4]
    {
      1900,
      0,
      0,
      0
    });
    this.label14.Anchor = AnchorStyles.Left;
    this.label14.AutoSize = true;
    this.label14.Location = new Point(3, 341);
    this.label14.Name = "label14";
    this.label14.Size = new Size(88, 13);
    this.label14.TabIndex = 25;
    this.label14.Text = "Reserve Stadium";
    this.linkLblReserveStadium.Anchor = AnchorStyles.Left;
    this.linkLblReserveStadium.AutoSize = true;
    this.linkLblReserveStadium.Location = new Point(153, 341);
    this.linkLblReserveStadium.Name = "linkLblReserveStadium";
    this.linkLblReserveStadium.Size = new Size(69, 13);
    this.linkLblReserveStadium.TabIndex = 26;
    this.linkLblReserveStadium.TabStop = true;
    this.linkLblReserveStadium.Text = "ReserveStad";
    this.linkLblReserveStadium.Click += new EventHandler(this.linkLblGetReserveStadium);
    this.label13.Anchor = AnchorStyles.Left;
    this.label13.AutoSize = true;
    this.label13.Location = new Point(3, 317);
    this.label13.Name = "label13";
    this.label13.Size = new Size(70, 13);
    this.label13.TabIndex = 23;
    this.label13.Text = "Main Stadium";
    this.linkLblMainStadium.Anchor = AnchorStyles.Left;
    this.linkLblMainStadium.AutoSize = true;
    this.linkLblMainStadium.Location = new Point(153, 317);
    this.linkLblMainStadium.Name = "linkLblMainStadium";
    this.linkLblMainStadium.Size = new Size(51, 13);
    this.linkLblMainStadium.TabIndex = 24;
    this.linkLblMainStadium.TabStop = true;
    this.linkLblMainStadium.Text = "MainStad";
    this.linkLblMainStadium.Click += new EventHandler(this.linkLblGetMainStadium);
    this.lblAvgAttend.Anchor = AnchorStyles.Left;
    this.lblAvgAttend.AutoSize = true;
    this.lblAvgAttend.Location = new Point(3, 245);
    this.lblAvgAttend.Name = "lblAvgAttend";
    this.lblAvgAttend.Size = new Size(107, 13);
    this.lblAvgAttend.TabIndex = 32 /*0x20*/;
    this.lblAvgAttend.Text = "Average Attendance";
    this.lblMinAttend.Anchor = AnchorStyles.Left;
    this.lblMinAttend.AutoSize = true;
    this.lblMinAttend.Location = new Point(3, 269);
    this.lblMinAttend.Name = "lblMinAttend";
    this.lblMinAttend.Size = new Size(106, 13);
    this.lblMinAttend.TabIndex = 33;
    this.lblMinAttend.Text = "Minimum Attendance";
    this.lblMaxAttend.Anchor = AnchorStyles.Left;
    this.lblMaxAttend.AutoSize = true;
    this.lblMaxAttend.Location = new Point(3, 293);
    this.lblMaxAttend.Name = "lblMaxAttend";
    this.lblMaxAttend.Size = new Size(107, 13);
    this.lblMaxAttend.TabIndex = 34;
    this.lblMaxAttend.Text = "Average Attendance";
    this.tabFinances.BackColor = Color.White;
    this.tabFinances.Controls.Add((Control) this.tableLayoutPanel2);
    this.tabFinances.ForeColor = Color.Black;
    this.tabFinances.Location = new Point(4, 22);
    this.tabFinances.Name = "tabFinances";
    this.tabFinances.Padding = new Padding(3);
    this.tabFinances.Size = new Size(834, 372);
    this.tabFinances.TabIndex = 1;
    this.tabFinances.Text = "Finances";
    this.tableLayoutPanel2.ColumnCount = 2;
    this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
    this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tableLayoutPanel2.Controls.Add((Control) this.lblBalance, 0, 0);
    this.tableLayoutPanel2.Controls.Add((Control) this.lblTransferBudget, 0, 1);
    this.tableLayoutPanel2.Controls.Add((Control) this.lblWageBudget, 0, 3);
    this.tableLayoutPanel2.Controls.Add((Control) this.numTeamBalance, 1, 0);
    this.tableLayoutPanel2.Controls.Add((Control) this.numTransferBudget, 1, 1);
    this.tableLayoutPanel2.Controls.Add((Control) this.numWageBudget, 1, 3);
    this.tableLayoutPanel2.Controls.Add((Control) this.lblMaxWage, 0, 4);
    this.tableLayoutPanel2.Controls.Add((Control) this.numMaxWage, 1, 4);
    this.tableLayoutPanel2.Controls.Add((Control) this.lblTransferBudgetRemaining, 0, 2);
    this.tableLayoutPanel2.Controls.Add((Control) this.numTransferBudgetRemain, 1, 2);
    this.tableLayoutPanel2.Dock = DockStyle.Fill;
    this.tableLayoutPanel2.Location = new Point(3, 3);
    this.tableLayoutPanel2.Name = "tableLayoutPanel2";
    this.tableLayoutPanel2.RowCount = 6;
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
    this.tableLayoutPanel2.Size = new Size(828, 366);
    this.tableLayoutPanel2.TabIndex = 1;
    this.lblBalance.Anchor = AnchorStyles.Left;
    this.lblBalance.AutoSize = true;
    this.lblBalance.Location = new Point(3, 5);
    this.lblBalance.Name = "lblBalance";
    this.lblBalance.Size = new Size(61, 13);
    this.lblBalance.TabIndex = 3;
    this.lblBalance.Text = "Balance (£)";
    this.lblTransferBudget.Anchor = AnchorStyles.Left;
    this.lblTransferBudget.AutoSize = true;
    this.lblTransferBudget.Location = new Point(3, 29);
    this.lblTransferBudget.Name = "lblTransferBudget";
    this.lblTransferBudget.Size = new Size(102, 13);
    this.lblTransferBudget.TabIndex = 4;
    this.lblTransferBudget.Text = "Transfer Budget (£)";
    this.lblWageBudget.Anchor = AnchorStyles.Left;
    this.lblWageBudget.AutoSize = true;
    this.lblWageBudget.Location = new Point(3, 77);
    this.lblWageBudget.Name = "lblWageBudget";
    this.lblWageBudget.Size = new Size(118, 13);
    this.lblWageBudget.TabIndex = 5;
    this.lblWageBudget.Text = "Wage Budget (£/week)";
    this.numTeamBalance.Anchor = AnchorStyles.Left;
    this.numTeamBalance.Increment = new Decimal(new int[4]
    {
      50000,
      0,
      0,
      0
    });
    this.numTeamBalance.Location = new Point(153, 3);
    this.numTeamBalance.Maximum = new Decimal(new int[4]
    {
      1410065408,
      2,
      0,
      0
    });
    this.numTeamBalance.Minimum = new Decimal(new int[4]
    {
      1410065408,
      2,
      0,
      int.MinValue
    });
    this.numTeamBalance.Name = "numTeamBalance";
    this.numTeamBalance.Size = new Size(165, 21);
    this.numTeamBalance.TabIndex = 8;
    this.numTeamBalance.TextAlign = HorizontalAlignment.Right;
    this.numTeamBalance.ThousandsSeparator = true;
    this.numTransferBudget.Anchor = AnchorStyles.Left;
    this.numTransferBudget.Increment = new Decimal(new int[4]
    {
      50000,
      0,
      0,
      0
    });
    this.numTransferBudget.Location = new Point(153, 27);
    this.numTransferBudget.Maximum = new Decimal(new int[4]
    {
      1410065408,
      2,
      0,
      0
    });
    this.numTransferBudget.Minimum = new Decimal(new int[4]
    {
      1410065408,
      2,
      0,
      int.MinValue
    });
    this.numTransferBudget.Name = "numTransferBudget";
    this.numTransferBudget.Size = new Size(165, 21);
    this.numTransferBudget.TabIndex = 9;
    this.numTransferBudget.TextAlign = HorizontalAlignment.Right;
    this.numTransferBudget.ThousandsSeparator = true;
    this.numWageBudget.Anchor = AnchorStyles.Left;
    this.numWageBudget.Increment = new Decimal(new int[4]
    {
      50000,
      0,
      0,
      0
    });
    this.numWageBudget.Location = new Point(153, 75);
    this.numWageBudget.Maximum = new Decimal(new int[4]
    {
      1410065408,
      2,
      0,
      0
    });
    this.numWageBudget.Minimum = new Decimal(new int[4]
    {
      1410065408,
      2,
      0,
      int.MinValue
    });
    this.numWageBudget.Name = "numWageBudget";
    this.numWageBudget.Size = new Size(165, 21);
    this.numWageBudget.TabIndex = 10;
    this.numWageBudget.TextAlign = HorizontalAlignment.Right;
    this.numWageBudget.ThousandsSeparator = true;
    this.lblMaxWage.Anchor = AnchorStyles.Left;
    this.lblMaxWage.AutoSize = true;
    this.lblMaxWage.Location = new Point(3, 101);
    this.lblMaxWage.Name = "lblMaxWage";
    this.lblMaxWage.Size = new Size(128 /*0x80*/, 13);
    this.lblMaxWage.TabIndex = 11;
    this.lblMaxWage.Text = "Maximum Wage (£/week)";
    this.numMaxWage.Anchor = AnchorStyles.Left;
    this.numMaxWage.Increment = new Decimal(new int[4]
    {
      50000,
      0,
      0,
      0
    });
    this.numMaxWage.Location = new Point(153, 99);
    this.numMaxWage.Maximum = new Decimal(new int[4]
    {
      1410065408,
      2,
      0,
      0
    });
    this.numMaxWage.Minimum = new Decimal(new int[4]
    {
      1410065408,
      2,
      0,
      int.MinValue
    });
    this.numMaxWage.Name = "numMaxWage";
    this.numMaxWage.Size = new Size(165, 21);
    this.numMaxWage.TabIndex = 12;
    this.numMaxWage.TextAlign = HorizontalAlignment.Right;
    this.numMaxWage.ThousandsSeparator = true;
    this.lblTransferBudgetRemaining.Anchor = AnchorStyles.Left;
    this.lblTransferBudgetRemaining.AutoSize = true;
    this.lblTransferBudgetRemaining.Location = new Point(3, 53);
    this.lblTransferBudgetRemaining.Name = "lblTransferBudgetRemaining";
    this.lblTransferBudgetRemaining.Size = new Size(117, 13);
    this.lblTransferBudgetRemaining.TabIndex = 13;
    this.lblTransferBudgetRemaining.Text = "Transfer Remaining (£)";
    this.numTransferBudgetRemain.Anchor = AnchorStyles.Left;
    this.numTransferBudgetRemain.Increment = new Decimal(new int[4]
    {
      50000,
      0,
      0,
      0
    });
    this.numTransferBudgetRemain.Location = new Point(153, 51);
    this.numTransferBudgetRemain.Maximum = new Decimal(new int[4]
    {
      1410065408,
      2,
      0,
      0
    });
    this.numTransferBudgetRemain.Minimum = new Decimal(new int[4]
    {
      1410065408,
      2,
      0,
      int.MinValue
    });
    this.numTransferBudgetRemain.Name = "numTransferBudgetRemain";
    this.numTransferBudgetRemain.Size = new Size(165, 21);
    this.numTransferBudgetRemain.TabIndex = 14;
    this.numTransferBudgetRemain.TextAlign = HorizontalAlignment.Right;
    this.numTransferBudgetRemain.ThousandsSeparator = true;
    this.tabPage3.Controls.Add((Control) this.btnStyleUp);
    this.tabPage3.Controls.Add((Control) this.btnStyleDown);
    this.tabPage3.Controls.Add((Control) this.groupBox1);
    this.tabPage3.Controls.Add((Control) this.prtKitProperties);
    this.tabPage3.Controls.Add((Control) this.dgvKitRecords);
    this.tabPage3.ForeColor = Color.Black;
    this.tabPage3.Location = new Point(4, 22);
    this.tabPage3.Name = "tabPage3";
    this.tabPage3.Padding = new Padding(3);
    this.tabPage3.Size = new Size(834, 372);
    this.tabPage3.TabIndex = 2;
    this.tabPage3.Text = "Kits";
    this.tabPage3.UseVisualStyleBackColor = true;
    this.btnStyleUp.Location = new Point(720, 239);
    this.btnStyleUp.Name = "btnStyleUp";
    this.btnStyleUp.Size = new Size(31 /*0x1F*/, 28);
    this.btnStyleUp.TabIndex = 8;
    this.btnStyleUp.Text = ">";
    this.btnStyleUp.UseVisualStyleBackColor = true;
    this.btnStyleUp.Click += new EventHandler(this.btnStyleUp_Click);
    this.btnStyleDown.Location = new Point(683, 239);
    this.btnStyleDown.Name = "btnStyleDown";
    this.btnStyleDown.Size = new Size(31 /*0x1F*/, 28);
    this.btnStyleDown.TabIndex = 7;
    this.btnStyleDown.Text = "<";
    this.btnStyleDown.UseVisualStyleBackColor = true;
    this.btnStyleDown.Click += new EventHandler(this.btnStyleDown_Click);
    this.groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.groupBox1.Controls.Add((Control) this.picKitPreview);
    this.groupBox1.Location = new Point(601, 6);
    this.groupBox1.Name = "groupBox1";
    this.groupBox1.Size = new Size(227, 227);
    this.groupBox1.TabIndex = 6;
    this.groupBox1.TabStop = false;
    this.groupBox1.Text = "Preview";
    this.picKitPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.picKitPreview.Location = new Point(6, 20);
    this.picKitPreview.Name = "picKitPreview";
    this.picKitPreview.Size = new Size(215, 201);
    this.picKitPreview.TabIndex = 5;
    this.picKitPreview.TabStop = false;
    this.picKitPreview.Paint += new PaintEventHandler(this.picKitPreview_Paint);
    this.prtKitProperties.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.prtKitProperties.Location = new Point(294, 3);
    this.prtKitProperties.Name = "prtKitProperties";
    this.prtKitProperties.Size = new Size(301, 363);
    this.prtKitProperties.TabIndex = 4;
    this.prtKitProperties.ToolbarVisible = false;
    this.prtKitProperties.PropertyValueChanged += new PropertyValueChangedEventHandler(this.prtKitProperties_PropertyValueChanged);
    this.dgvKitRecords.AllowUserToAddRows = false;
    this.dgvKitRecords.AllowUserToDeleteRows = false;
    this.dgvKitRecords.AllowUserToResizeRows = false;
    this.dgvKitRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
    this.dgvKitRecords.BackgroundColor = SystemColors.Control;
    this.dgvKitRecords.BorderStyle = BorderStyle.Fixed3D;
    this.dgvKitRecords.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    this.dgvKitRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvKitRecords.Columns.AddRange((DataGridViewColumn) this.clmIndex, (DataGridViewColumn) this.clmKitType, (DataGridViewColumn) this.clmRecord);
    this.dgvKitRecords.GridColor = SystemColors.Control;
    this.dgvKitRecords.Location = new Point(2, 3);
    this.dgvKitRecords.Margin = new Padding(2, 3, 2, 3);
    this.dgvKitRecords.MultiSelect = false;
    this.dgvKitRecords.Name = "dgvKitRecords";
    this.dgvKitRecords.ReadOnly = true;
    this.dgvKitRecords.RowHeadersVisible = false;
    this.dgvKitRecords.RowTemplate.Height = 20;
    this.dgvKitRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    this.dgvKitRecords.Size = new Size(287, 363);
    this.dgvKitRecords.TabIndex = 3;
    this.dgvKitRecords.SelectionChanged += new EventHandler(this.dgvKitRecords_SelectionChanged);
    gridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
    this.clmIndex.DefaultCellStyle = gridViewCellStyle1;
    this.clmIndex.HeaderText = "Index";
    this.clmIndex.Name = "clmIndex";
    this.clmIndex.ReadOnly = true;
    this.clmIndex.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.clmIndex.Visible = false;
    this.clmKitType.HeaderText = "KitType";
    this.clmKitType.Name = "clmKitType";
    this.clmKitType.ReadOnly = true;
    this.clmKitType.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.clmRecord.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    gridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
    this.clmRecord.DefaultCellStyle = gridViewCellStyle2;
    this.clmRecord.HeaderText = "Record";
    this.clmRecord.Name = "clmRecord";
    this.clmRecord.ReadOnly = true;
    this.clmRecord.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.tabTeams.Controls.Add((Control) this.butInspireHappinessAll);
    this.tabTeams.Controls.Add((Control) this.button1);
    this.tabTeams.Controls.Add((Control) this.btnHealAll);
    this.tabTeams.Controls.Add((Control) this.dgvPlayerList);
    this.tabTeams.Controls.Add((Control) this.cmbTeamsList);
    this.tabTeams.Controls.Add((Control) this.btnSuperfit);
    this.tabTeams.Controls.Add((Control) this.btnSupermax);
    this.tabTeams.ForeColor = Color.Black;
    this.tabTeams.Location = new Point(4, 22);
    this.tabTeams.Name = "tabTeams";
    this.tabTeams.Padding = new Padding(3);
    this.tabTeams.Size = new Size(834, 372);
    this.tabTeams.TabIndex = 3;
    this.tabTeams.Text = "Teams";
    this.tabTeams.UseVisualStyleBackColor = true;
    this.button1.FlatStyle = FlatStyle.Flat;
    this.button1.Location = new Point(483, 6);
    this.button1.Name = "button1";
    this.button1.Size = new Size(111, 24);
    this.button1.TabIndex = 7;
    this.button1.Text = "Destroy Team";
    this.button1.UseVisualStyleBackColor = true;
    this.button1.Click += new EventHandler(this.btnDestroyAll_Click);
    this.btnHealAll.FlatStyle = FlatStyle.Flat;
    this.btnHealAll.Location = new Point(600, 6);
    this.btnHealAll.Name = "btnHealAll";
    this.btnHealAll.Size = new Size(111, 24);
    this.btnHealAll.TabIndex = 5;
    this.btnHealAll.Text = "Heal Team";
    this.btnHealAll.UseVisualStyleBackColor = true;
    this.btnHealAll.Click += new EventHandler(this.btnHealAll_Click);
    this.dgvPlayerList.AllowUserToAddRows = false;
    this.dgvPlayerList.AllowUserToDeleteRows = false;
    this.dgvPlayerList.AllowUserToResizeRows = false;
    this.dgvPlayerList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.dgvPlayerList.BackgroundColor = SystemColors.Control;
    this.dgvPlayerList.BorderStyle = BorderStyle.Fixed3D;
    this.dgvPlayerList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    this.dgvPlayerList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvPlayerList.Columns.AddRange((DataGridViewColumn) this.clmTeamPlayerID, (DataGridViewColumn) this.clmName, (DataGridViewColumn) this.clmAge, (DataGridViewColumn) this.clmPosition, (DataGridViewColumn) this.clmCA, (DataGridViewColumn) this.clmPA, (DataGridViewColumn) this.clmCurrentRep, (DataGridViewColumn) this.clmHomeRep, (DataGridViewColumn) this.clmWorldRep, (DataGridViewColumn) this.clmMatchFitness, (DataGridViewColumn) this.clmFitness, (DataGridViewColumn) this.clmJade, (DataGridViewColumn) this.clmType, (DataGridViewColumn) this.clmInjured);
    this.dgvPlayerList.GridColor = SystemColors.Control;
    this.dgvPlayerList.Location = new Point(5, 33);
    this.dgvPlayerList.Margin = new Padding(2, 3, 2, 3);
    this.dgvPlayerList.MultiSelect = false;
    this.dgvPlayerList.Name = "dgvPlayerList";
    this.dgvPlayerList.ReadOnly = true;
    this.dgvPlayerList.RowHeadersVisible = false;
    this.dgvPlayerList.RowTemplate.Height = 20;
    this.dgvPlayerList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    this.dgvPlayerList.Size = new Size(824, 333);
    this.dgvPlayerList.TabIndex = 4;
    this.dgvPlayerList.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvPlayerList_CellDoubleClick);
    gridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
    this.clmTeamPlayerID.DefaultCellStyle = gridViewCellStyle3;
    this.clmTeamPlayerID.HeaderText = "ID";
    this.clmTeamPlayerID.Name = "clmTeamPlayerID";
    this.clmTeamPlayerID.ReadOnly = true;
    this.clmTeamPlayerID.Width = 80 /*0x50*/;
    this.clmName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.clmName.HeaderText = "Name";
    this.clmName.MinimumWidth = 100;
    this.clmName.Name = "clmName";
    this.clmName.ReadOnly = true;
    this.clmAge.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.clmAge.FillWeight = 25f;
    this.clmAge.HeaderText = "Age";
    this.clmAge.MinimumWidth = 25;
    this.clmAge.Name = "clmAge";
    this.clmAge.ReadOnly = true;
    gridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
    this.clmPosition.DefaultCellStyle = gridViewCellStyle4;
    this.clmPosition.HeaderText = "Position";
    this.clmPosition.Name = "clmPosition";
    this.clmPosition.ReadOnly = true;
    this.clmPosition.Width = 70;
    this.clmCA.HeaderText = "CA";
    this.clmCA.Name = "clmCA";
    this.clmCA.ReadOnly = true;
    this.clmCA.Width = 30;
    this.clmPA.HeaderText = "PA";
    this.clmPA.Name = "clmPA";
    this.clmPA.ReadOnly = true;
    this.clmPA.Width = 30;
    this.clmCurrentRep.HeaderText = "Current Rep";
    this.clmCurrentRep.Name = "clmCurrentRep";
    this.clmCurrentRep.ReadOnly = true;
    this.clmCurrentRep.Visible = false;
    this.clmCurrentRep.Width = 90;
    this.clmHomeRep.HeaderText = "Home Rep";
    this.clmHomeRep.Name = "clmHomeRep";
    this.clmHomeRep.ReadOnly = true;
    this.clmHomeRep.Visible = false;
    this.clmHomeRep.Width = 85;
    this.clmWorldRep.HeaderText = "World Rep";
    this.clmWorldRep.Name = "clmWorldRep";
    this.clmWorldRep.ReadOnly = true;
    this.clmWorldRep.Visible = false;
    this.clmWorldRep.Width = 85;
    this.clmMatchFitness.HeaderText = "Match Fitness";
    this.clmMatchFitness.Name = "clmMatchFitness";
    this.clmMatchFitness.ReadOnly = true;
    this.clmMatchFitness.Visible = false;
    this.clmFitness.HeaderText = "Fitness";
    this.clmFitness.Name = "clmFitness";
    this.clmFitness.ReadOnly = true;
    this.clmFitness.Visible = false;
    this.clmFitness.Width = 80 /*0x50*/;
    this.clmJade.HeaderText = "Jadedness";
    this.clmJade.Name = "clmJade";
    this.clmJade.ReadOnly = true;
    this.clmJade.Visible = false;
    this.clmJade.Width = 85;
    gridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
    this.clmType.DefaultCellStyle = gridViewCellStyle5;
    this.clmType.HeaderText = "Condition";
    this.clmType.Name = "clmType";
    this.clmType.ReadOnly = true;
    this.clmType.Width = 80 /*0x50*/;
    this.clmInjured.FalseValue = (object) "0";
    this.clmInjured.HeaderText = "Injured";
    this.clmInjured.Name = "clmInjured";
    this.clmInjured.ReadOnly = true;
    this.clmInjured.Resizable = DataGridViewTriState.True;
    this.clmInjured.SortMode = DataGridViewColumnSortMode.Automatic;
    this.clmInjured.TrueValue = (object) "1";
    this.clmInjured.Width = 55;
    this.cmbTeamsList.DropDownStyle = ComboBoxStyle.DropDownList;
    this.cmbTeamsList.FormattingEnabled = true;
    this.cmbTeamsList.Location = new Point(6, 6);
    this.cmbTeamsList.Name = "cmbTeamsList";
    this.cmbTeamsList.Size = new Size(174, 21);
    this.cmbTeamsList.TabIndex = 0;
    this.cmbTeamsList.SelectedIndexChanged += new EventHandler(this.cmbTeamsList_SelectedIndexChanged);
    this.lblClubName.AutoSize = true;
    this.lblClubName.BackColor = Color.Transparent;
    this.lblClubName.Font = new Font("Tahoma", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 161);
    this.lblClubName.Location = new Point(82, 16 /*0x10*/);
    this.lblClubName.Name = "lblClubName";
    this.lblClubName.Size = new Size(114, 23);
    this.lblClubName.TabIndex = 1;
    this.lblClubName.Text = "Club Name";
    this.lblClubID.AutoSize = true;
    this.lblClubID.BackColor = Color.Transparent;
    this.lblClubID.Location = new Point(83, 39);
    this.lblClubID.Name = "lblClubID";
    this.lblClubID.Size = new Size(18, 13);
    this.lblClubID.TabIndex = 2;
    this.lblClubID.Text = "ID";
    this.label3.Anchor = AnchorStyles.Left;
    this.label3.AutoSize = true;
    this.label3.Location = new Point(3, 5);
    this.label3.Name = "label3";
    this.label3.Size = new Size(18, 13);
    this.label3.TabIndex = 3;
    this.label3.Text = "ID";
    this.label4.Anchor = AnchorStyles.Left;
    this.label4.AutoSize = true;
    this.label4.Location = new Point(3, 29);
    this.label4.Name = "label4";
    this.label4.Size = new Size(35, 13);
    this.label4.TabIndex = 4;
    this.label4.Text = "Name";
    this.btnSaveChanges.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.btnSaveChanges.FlatStyle = FlatStyle.Flat;
    this.btnSaveChanges.Location = new Point(743, 12);
    this.btnSaveChanges.Name = "btnSaveChanges";
    this.btnSaveChanges.Size = new Size(107, 36);
    this.btnSaveChanges.TabIndex = 3;
    this.btnSaveChanges.Text = "Save";
    this.btnSaveChanges.UseVisualStyleBackColor = true;
    this.btnSaveChanges.Click += new EventHandler(this.btnSaveChanges_Click);
    this.btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.btnRefresh.FlatStyle = FlatStyle.Flat;
    this.btnRefresh.Location = new Point(743, 54);
    this.btnRefresh.Name = "btnRefresh";
    this.btnRefresh.Size = new Size(107, 36);
    this.btnRefresh.TabIndex = 4;
    this.btnRefresh.Text = "Refresh";
    this.btnRefresh.UseVisualStyleBackColor = true;
    this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);
    this.picClubLogo.BackColor = Color.Transparent;
    this.picClubLogo.Location = new Point(12, 12);
    this.picClubLogo.Name = "picClubLogo";
    this.picClubLogo.Size = new Size(64 /*0x40*/, 64 /*0x40*/);
    this.picClubLogo.TabIndex = 0;
    this.picClubLogo.TabStop = false;
    this.picClubLogo.Paint += new PaintEventHandler(this.picClubLogo_Paint);
    this.butInspireHappinessAll.FlatStyle = FlatStyle.Flat;
    this.butInspireHappinessAll.Location = new Point(717, 6);
    this.butInspireHappinessAll.Name = "butInspireHappinessAll";
    this.butInspireHappinessAll.Size = new Size(111, 24);
    this.butInspireHappinessAll.TabIndex = 8;
    this.butInspireHappinessAll.Text = "Inspire Team";
    this.butInspireHappinessAll.UseVisualStyleBackColor = true;
    this.butInspireHappinessAll.Click += new EventHandler(this.butInspireHappinessAll_Click);
    this.btnSuperfit.DataBindings.Add(new Binding("Visible", (object) Settings.Default, "EnableSuperFit", true, DataSourceUpdateMode.OnPropertyChanged));
    this.btnSuperfit.FlatStyle = FlatStyle.Flat;
    this.btnSuperfit.Location = new Point(366, 6);
    this.btnSuperfit.Name = "btnSuperfit";
    this.btnSuperfit.Size = new Size(111, 24);
    this.btnSuperfit.TabIndex = 6;
    this.btnSuperfit.Text = "Superfit Team";
    this.btnSuperfit.UseVisualStyleBackColor = true;
    this.btnSuperfit.Visible = Settings.Default.EnableSuperFit;
    this.btnSuperfit.Click += new EventHandler(this.button1_Click);
    this.btnSupermax.FlatStyle = FlatStyle.Flat;
    this.btnSupermax.Location = new Point(245, 6);
    this.btnSupermax.Name = "btnSupermax";
    this.btnSupermax.Size = new Size(111, 24);
    this.btnSupermax.TabIndex = 9;
    this.btnSupermax.Text = "Supermax Team";
    this.btnSupermax.UseVisualStyleBackColor = true;
    this.btnSupermax.Click += new EventHandler(this.btnSupermax_Click);
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(866, 492);
    this.Controls.Add((Control) this.btnRefresh);
    this.Controls.Add((Control) this.btnSaveChanges);
    this.Controls.Add((Control) this.lblClubID);
    this.Controls.Add((Control) this.lblClubName);
    this.Controls.Add((Control) this.picClubLogo);
    this.Controls.Add((Control) this.tabControl1);
    this.DoubleBuffered = true;
    this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 161);
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.Name = nameof (frmClub);
    this.Text = "Club Information";
    this.Paint += new PaintEventHandler(this.frmClub_Paint);
    this.tabControl1.ResumeLayout(false);
    this.tabInformation.ResumeLayout(false);
    this.tblInformation.ResumeLayout(false);
    this.tblInformation.PerformLayout();
    this.numAvgAttend.EndInit();
    this.numMinAttend.EndInit();
    this.numMaxAttend.EndInit();
    this.numChairmanStatus.EndInit();
    this.numReputation.EndInit();
    this.numTrainingFacilities.EndInit();
    this.numYouthFacilities.EndInit();
    this.numYouthRecruitment.EndInit();
    this.numJuniorCoaching.EndInit();
    this.numClubMorale.EndInit();
    this.numYearFounded.EndInit();
    this.tabFinances.ResumeLayout(false);
    this.tableLayoutPanel2.ResumeLayout(false);
    this.tableLayoutPanel2.PerformLayout();
    this.numTeamBalance.EndInit();
    this.numTransferBudget.EndInit();
    this.numWageBudget.EndInit();
    this.numMaxWage.EndInit();
    this.numTransferBudgetRemain.EndInit();
    this.tabPage3.ResumeLayout(false);
    this.groupBox1.ResumeLayout(false);
    ((ISupportInitialize) this.picKitPreview).EndInit();
    ((ISupportInitialize) this.dgvKitRecords).EndInit();
    this.tabTeams.ResumeLayout(false);
    ((ISupportInitialize) this.dgvPlayerList).EndInit();
    ((ISupportInitialize) this.picClubLogo).EndInit();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  public frmClub(Club club)
  {
    this.InitializeComponent();
    this.cClub = club;
    
    // Handle DataError events when FM process closes
    this.dgvPlayerList.DataError += DataGridView_DataError;
    this.dgvKitRecords.DataError += DataGridView_DataError;
    
    this.RefreshControls();
    this.SquadContext();
    this.getStadium();
  }

  private void DataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
  {
    // Suppress the error when FM2014 closes - just show empty/default values
    e.ThrowException = false;
  }

  public void RefreshControls()
  {
    this.imgLogo = (Image) Resources.ResourceManager.GetObject("logo_" + this.cClub.MainKit.Style.ToString());
    if (this.imgLogo == null)
      this.imgLogo = (Image) Resources.logo_0;
    this.picClubLogo.Refresh();
    this.Text = this.cClub.Name + " Information";
    this.BackColor = this.cClub.TextKit.Background;
    this.ForeColor = this.cClub.TextKit.Foreground;
    this.lblBalance.Text = $"Balance ({MainProcess.CurrencyManager.SelectedCurrency.CurrencySymbol})";
    this.lblTransferBudget.Text = $"Transfer Budget ({MainProcess.CurrencyManager.SelectedCurrency.CurrencySymbol})";
    this.lblTransferBudgetRemaining.Text = $"Transfer Remaining ({MainProcess.CurrencyManager.SelectedCurrency.CurrencySymbol})";
    this.lblWageBudget.Text = $"Wage Budget ({MainProcess.CurrencyManager.SelectedCurrency.CurrencySymbol} {MainProcess.CurrencyManager.SelectedSalaryView.ToString()})";
    this.lblMaxWage.Text = $"Maximum Wage ({MainProcess.CurrencyManager.SelectedCurrency.CurrencySymbol} {MainProcess.CurrencyManager.SelectedSalaryView.ToString()})";
    this.lblClubName.Text = this.cClub.Name;
    this.lblClubID.Text = $"(ID: {this.cClub.ID.ToString()})";
    this.txtClubID.Text = this.cClub.ID.ToString();
    this.txtClubName.Text = this.cClub.Name;
    this.numReputation.Value = (Decimal) this.cClub.Reputation;
    this.numChairmanStatus.Value = (Decimal) this.cClub.ChairmanStatus;
    this.numTrainingFacilities.Value = (Decimal) this.cClub.TrainingFacilities;
    this.numYouthFacilities.Value = (Decimal) this.cClub.YouthFacilities;
    this.numJuniorCoaching.Value = (Decimal) this.cClub.JuniorCoaching;
    this.numYouthRecruitment.Value = (Decimal) this.cClub.YouthRecruitment;
    this.numClubMorale.Value = (Decimal) this.cClub.ClubMorale;
    this.numYearFounded.Value = (Decimal) this.cClub.YearFounded;
    this.numAvgAttend.Value = (Decimal) this.cClub.AvgAttendance;
    this.numMaxAttend.Value = (Decimal) this.cClub.MaxAttendance;
    this.numMinAttend.Value = (Decimal) this.cClub.MinAttendance;
    this.numTeamBalance.Value = (Decimal) this.cClub.Finances.Balance;
    if (this.cClub.Finances.ActiveFinances)
    {
      this.numTransferBudget.Value = (Decimal) this.cClub.Finances.TransferBudget;
      this.numTransferBudgetRemain.Value = (Decimal) this.cClub.Finances.TransferBudgetRemain;
      this.numWageBudget.Value = (Decimal) this.cClub.Finances.PayrollBudget;
      this.numMaxWage.Value = (Decimal) this.cClub.Finances.MaxWage;
    }
    else
    {
      this.numTransferBudget.Enabled = false;
      this.numTransferBudgetRemain.Enabled = false;
      this.numWageBudget.Enabled = false;
      this.numMaxWage.Enabled = false;
    }
    this.dgvKitRecords.Rows.Clear();
    for (int index = 0; index < this.cClub.Kits.Length; ++index)
      this.dgvKitRecords.Rows.Add((object) index, (object) this.cClub.Kits[index].KitType.ToString(), (object) this.cClub.Kits[index].RecordType.ToString());
    for (int index = 0; index < this.cClub.Teams.Length; ++index)
      this.cmbTeamsList.Items.Add((object) this.cClub.Teams[index].TeamType.ToString());
  }

  private void SquadContext()
  {
    ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
    contextMenuStrip.Items.Add("- Visible if checked -");
    for (int index = 0; index < this.dgvPlayerList.Columns.Count; ++index)
    {
      ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
      toolStripMenuItem.Tag = (object) index;
      toolStripMenuItem.Text = this.dgvPlayerList.Columns[index].HeaderText;
      toolStripMenuItem.Checked = true;
      toolStripMenuItem.Click += new EventHandler(this.playerListStripMenuItem_Click);
      contextMenuStrip.Items.Add((ToolStripItem) toolStripMenuItem);
      if (!this.dgvPlayerList.Columns[index].Visible)
        toolStripMenuItem.Checked = false;
    }
    this.dgvPlayerList.ContextMenuStrip = contextMenuStrip;
  }

  private void playerListStripMenuItem_Click(object sender, EventArgs e)
  {
    ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem) sender;
    toolStripMenuItem.Checked = !toolStripMenuItem.Checked;
    DataGridViewColumn column = this.dgvPlayerList.Columns[(int) toolStripMenuItem.Tag];
    column.Visible = !column.Visible;
  }

  private void picClubLogo_Paint(object sender, PaintEventArgs e)
  {
    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
    ImageAttributes imageAttr = new ImageAttributes();
    Kit mainKit = this.cClub.MainKit;
    ColorMatrix newColorMatrix = new ColorMatrix(new float[5][]
    {
      new float[5]
      {
        (float) mainKit.Background.R / (float) byte.MaxValue,
        (float) mainKit.Background.G / (float) byte.MaxValue,
        (float) mainKit.Background.B / (float) byte.MaxValue,
        0.0f,
        0.0f
      },
      new float[5]
      {
        (float) mainKit.Foreground.R / (float) byte.MaxValue,
        (float) mainKit.Foreground.G / (float) byte.MaxValue,
        (float) mainKit.Foreground.B / (float) byte.MaxValue,
        0.0f,
        0.0f
      },
      new float[5]
      {
        (float) mainKit.Outline.R / (float) byte.MaxValue,
        (float) mainKit.Outline.G / (float) byte.MaxValue,
        (float) mainKit.Outline.B / (float) byte.MaxValue,
        0.0f,
        0.0f
      },
      new float[5]{ 0.0f, 0.0f, 0.0f, 1f, 0.0f },
      new float[5]{ 0.0f, 0.0f, 0.0f, 0.0f, 1f }
    });
    imageAttr.SetColorMatrix(newColorMatrix, ColorMatrixFlag.Default);
    if (this.imgLogo == null)
      return;
    e.Graphics.DrawImage(this.imgLogo, new Rectangle(0, 0, this.picClubLogo.Width, this.picClubLogo.Height), 0, 0, this.imgLogo.Width, this.imgLogo.Height, GraphicsUnit.Pixel, imageAttr);
    e.Graphics.DrawImage((Image) Resources.logo_overlay, new Rectangle(0, 0, this.picClubLogo.Width, this.picClubLogo.Height), 0, 0, this.imgLogo.Width, this.imgLogo.Height, GraphicsUnit.Pixel);
  }

  private void dgvKitRecords_SelectionChanged(object sender, EventArgs e)
  {
    if (this.dgvKitRecords.SelectedRows.Count < 1)
      return;
    tmpKit tmpKit = new tmpKit(this.cClub.Kits[this.dgvKitRecords.SelectedRows[0].Index]);
    this.prtKitProperties.SelectedObject = (object) tmpKit;
    this.imgKitPreview = (Image) Resources.ResourceManager.GetObject($"{tmpKit.RecordType.ToString().ToLower()}_{tmpKit.Style.ToString()}");
    this.picKitPreview.Refresh();
  }

  private void picKitPreview_Paint(object sender, PaintEventArgs e)
  {
    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
    if (this.prtKitProperties.SelectedObject == null)
      return;
    ImageAttributes imageAttr = new ImageAttributes();
    tmpKit selectedObject = (tmpKit) this.prtKitProperties.SelectedObject;
    ColorMatrix newColorMatrix = new ColorMatrix(new float[5][]
    {
      new float[5]
      {
        (float) selectedObject.Background.R / (float) byte.MaxValue,
        (float) selectedObject.Background.G / (float) byte.MaxValue,
        (float) selectedObject.Background.B / (float) byte.MaxValue,
        0.0f,
        0.0f
      },
      new float[5]
      {
        (float) selectedObject.Foreground.R / (float) byte.MaxValue,
        (float) selectedObject.Foreground.G / (float) byte.MaxValue,
        (float) selectedObject.Foreground.B / (float) byte.MaxValue,
        0.0f,
        0.0f
      },
      new float[5]
      {
        (float) selectedObject.Outline.R / (float) byte.MaxValue,
        (float) selectedObject.Outline.G / (float) byte.MaxValue,
        (float) selectedObject.Outline.B / (float) byte.MaxValue,
        0.0f,
        0.0f
      },
      new float[5]{ 0.0f, 0.0f, 0.0f, 1f, 0.0f },
      new float[5]{ 0.0f, 0.0f, 0.0f, 0.0f, 1f }
    });
    imageAttr.SetColorMatrix(newColorMatrix, ColorMatrixFlag.Default);
    if (this.imgKitPreview == null)
      return;
    int x = (this.picKitPreview.Width - this.imgKitPreview.Width) / 2;
    int y = (this.picKitPreview.Height - this.imgKitPreview.Height) / 2;
    int width = this.imgKitPreview.Width;
    int height = this.imgKitPreview.Height;
    if (x < 0 || y < 0)
    {
      x = 0;
      y = 0;
      width = this.picKitPreview.Width;
      height = this.picKitPreview.Height;
    }
    e.Graphics.DrawImage(this.imgKitPreview, new Rectangle(x, y, width, height), 0, 0, this.imgKitPreview.Width, this.imgKitPreview.Height, GraphicsUnit.Pixel, imageAttr);
    if (selectedObject.RecordType != KitRecordType.Shirt)
      return;
    e.Graphics.DrawImage((Image) Resources.shirt_effect, new Rectangle(0, 0, this.picKitPreview.Width, this.picKitPreview.Height), 0, 0, this.imgKitPreview.Width, this.imgKitPreview.Height, GraphicsUnit.Pixel);
  }

  private void prtKitProperties_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
  {
    tmpKit selectedObject = (tmpKit) this.prtKitProperties.SelectedObject;
    this.imgKitPreview = (Image) Resources.ResourceManager.GetObject($"{selectedObject.RecordType.ToString().ToLower()}_{selectedObject.Style.ToString()}");
    this.picKitPreview.Refresh();
  }

  private void btnSaveChanges_Click(object sender, EventArgs e)
  {
    this.cClub.Reputation = (short) this.numReputation.Value;
    this.cClub.ChairmanStatus = (short) this.numChairmanStatus.Value;
    this.cClub.TrainingFacilities = (sbyte) this.numTrainingFacilities.Value;
    this.cClub.YouthFacilities = (sbyte) this.numYouthFacilities.Value;
    this.cClub.JuniorCoaching = (sbyte) this.numJuniorCoaching.Value;
    this.cClub.YouthRecruitment = (sbyte) this.numYouthRecruitment.Value;
    this.cClub.YearFounded = (short) this.numYearFounded.Value;
    this.cClub.ClubMorale = (byte) this.numClubMorale.Value;
    this.cClub.Finances.Balance = (int) this.numTeamBalance.Value;
    this.cClub.Finances.TransferBudget = (int) this.numTransferBudget.Value;
    this.cClub.Finances.TransferBudgetRemain = (int) this.numTransferBudgetRemain.Value;
    this.cClub.Finances.PayrollBudget = (int) this.numWageBudget.Value;
    this.cClub.Finances.MaxWage = (int) this.numMaxWage.Value;
    this.cClub.AvgAttendance = (int) this.numAvgAttend.Value;
    this.cClub.MaxAttendance = (int) this.numMaxAttend.Value;
    this.cClub.MinAttendance = (int) this.numMinAttend.Value;
    if (this.dgvKitRecords.SelectedRows.Count <= 0)
      return;
    ((tmpKit) this.prtKitProperties.SelectedObject).ApplyToKit(this.cClub.Kits[this.dgvKitRecords.SelectedRows[0].Index]);
  }

  private void frmClub_Paint(object sender, PaintEventArgs e)
  {
    Graphics graphics = e.Graphics;
    Color backColor = this.BackColor;
    Color color = Color.FromArgb((int) byte.MaxValue, (int) ((double) backColor.R * 0.7), (int) ((double) backColor.G * 0.7), (int) ((double) backColor.B * 0.7));
    graphics.FillRectangle((Brush) new SolidBrush(color), this.ClientRectangle);
    Brush brush = (Brush) new LinearGradientBrush(new Rectangle(0, 0, this.Width, 100), backColor, color, 90f);
    graphics.FillRectangle(brush, new Rectangle(0, 0, this.Width, 100));
  }

  protected override CreateParams CreateParams
  {
    get
    {
      CreateParams createParams = base.CreateParams;
      createParams.ExStyle |= 33554432 /*0x02000000*/;
      return createParams;
    }
  }

  private void btnRefresh_Click(object sender, EventArgs e) => this.RefreshControls();

  private void btnStyleUp_Click(object sender, EventArgs e)
  {
    if (this.prtKitProperties.SelectedObject == null)
      return;
    ++((tmpKit) this.prtKitProperties.SelectedObject).Style;
    this.prtKitProperties.Refresh();
    tmpKit selectedObject = (tmpKit) this.prtKitProperties.SelectedObject;
    this.imgKitPreview = (Image) Resources.ResourceManager.GetObject($"{selectedObject.RecordType.ToString().ToLower()}_{selectedObject.Style.ToString()}");
    this.picKitPreview.Refresh();
  }

  private void btnStyleDown_Click(object sender, EventArgs e)
  {
    if (this.prtKitProperties.SelectedObject == null)
      return;
    --((tmpKit) this.prtKitProperties.SelectedObject).Style;
    this.prtKitProperties.Refresh();
    tmpKit selectedObject = (tmpKit) this.prtKitProperties.SelectedObject;
    this.imgKitPreview = (Image) Resources.ResourceManager.GetObject($"{selectedObject.RecordType.ToString().ToLower()}_{selectedObject.Style.ToString()}");
    this.picKitPreview.Refresh();
  }

  private void cmbTeamsList_SelectedIndexChanged(object sender, EventArgs e)
  {
    this.UpdateTeamList();
  }

  private void btnHealAll_Click(object sender, EventArgs e)
  {
    if (this.cmbTeamsList.SelectedIndex < 0)
      return;
    foreach (Player player in this.cClub.Teams[this.cmbTeamsList.SelectedIndex].Players)
      player.Heal();
    this.UpdateTeamList();
  }

  private void btnDestroyAll_Click(object sender, EventArgs e)
  {
    if (this.cmbTeamsList.SelectedIndex < 0)
      return;
    foreach (Player player in this.cClub.Teams[this.cmbTeamsList.SelectedIndex].Players)
      player.Destroy();
    this.UpdateTeamList();
  }

  private void UpdateTeamList()
  {
    if (this.cmbTeamsList.SelectedIndex < 0)
      return;
    int selectedIndex = this.cmbTeamsList.SelectedIndex;
    this.dgvPlayerList.Rows.Clear();
    foreach (Player player in this.cClub.Teams[selectedIndex].Players)
      this.dgvPlayerList.Rows.Add((object) player.ID, (object) player.DisplayName, (object) player.Age, (object) player.ShortPositionString, (object) player.CurrentAbility, (object) player.PotentialAbility, (object) player.CurrentReputation, (object) player.HomeReputation, (object) player.WorldReputation, (object) player.MatchFitness, (object) player.Fitness, (object) player.Jadedness, (object) player.Condition, (object) player.isInjured);
  }

  private void getStadium()
  {
    if (((IEnumerable<Team>) this.cClub.Teams).Count<Team>() > 0)
    {
      this.linkLblMainStadium.Text = Convert.ToString((object) this.cClub.Teams[0].Stadium);
      if (((IEnumerable<Team>) this.cClub.Teams).Count<Team>() > 1)
        this.linkLblReserveStadium.Text = Convert.ToString((object) this.cClub.Teams[1].Stadium);
      else
        this.linkLblReserveStadium.Visible = false;
    }
    else
    {
      this.linkLblMainStadium.Visible = false;
      this.linkLblReserveStadium.Visible = false;
    }
  }

  private void button1_Click(object sender, EventArgs e)
  {
    if (this.cmbTeamsList.SelectedIndex < 0)
      return;
    foreach (Player player in this.cClub.Teams[this.cmbTeamsList.SelectedIndex].Players)
      player.Fitness = (short) 30000;
    this.UpdateTeamList();
  }

  private void dgvPlayerList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
  {
    new frmPerson(MainProcess.GetPerson((int) this.dgvPlayerList["clmTeamPlayerID", e.RowIndex].Value)).Show();
  }

  private void linkLblGetMainStadium(object sender, EventArgs e)
  {
    new frmStadium(MainProcess.GetStadium(MainProcess.FindStadium(Convert.ToString(this.linkLblMainStadium.Text)).First<Stadium>().ID)).Show();
  }

  private void linkLblGetReserveStadium(object sender, EventArgs e)
  {
    new frmStadium(MainProcess.GetStadium(MainProcess.FindStadium(Convert.ToString(this.linkLblReserveStadium.Text)).First<Stadium>().ID)).Show();
  }

  private void butInspireHappinessAll_Click(object sender, EventArgs e)
  {
    if (this.cmbTeamsList.SelectedIndex < 0)
      return;
    foreach (Person player in this.cClub.Teams[this.cmbTeamsList.SelectedIndex].Players)
      player.Contracts[0].Happy();
    this.UpdateTeamList();
  }

  private void btnSupermax_Click(object sender, EventArgs e)
  {
    if (this.cmbTeamsList.SelectedIndex < 0)
      return;
    foreach (Player player in this.cClub.Teams[this.cmbTeamsList.SelectedIndex].Players)
    {
      player.PlayingAttribute.Corners = 20;
      player.PlayingAttribute.Crossing = 20;
      player.PlayingAttribute.Dribbling = 20;
      player.PlayingAttribute.Finishing = 20;
      player.PlayingAttribute.FirstTouch = 20;
      player.PlayingAttribute.FreeKickTaking = 20;
      player.PlayingAttribute.Heading = 20;
      player.PlayingAttribute.LongShots = 20;
      player.PlayingAttribute.LongThrows = 20;
      player.PlayingAttribute.Marking = 20;
      player.PlayingAttribute.Passing = 20;
      player.PlayingAttribute.PenaltyTaking = 20;
      player.PlayingAttribute.Tackling = 20;
      player.PlayingAttribute.Technique = 20;
      player.PlayingAttribute.Aggression = 10;
      player.PlayingAttribute.Anticipation = 20;
      player.PlayingAttribute.Bravery = 20;
      player.PlayingAttribute.Composure = 20;
      player.PlayingAttribute.Concentration = 20;
      player.PlayingAttribute.Creativity = 20;
      player.PlayingAttribute.Decisions = 20;
      player.PlayingAttribute.Determination = 20;
      player.PlayingAttribute.Flair = 20;
      player.PlayingAttribute.Influence = 20;
      player.PlayingAttribute.OffTheBall = 20;
      player.PlayingAttribute.Positioning = 20;
      player.PlayingAttribute.Teamwork = 20;
      player.PlayingAttribute.WorkRate = 20;
      player.PlayingAttribute.Acceleration = 20;
      player.PlayingAttribute.Agility = 20;
      player.PlayingAttribute.Balance = 20;
      player.PlayingAttribute.Jumping = 20;
      player.PlayingAttribute.NaturalFitness = 20;
      player.PlayingAttribute.Pace = 20;
      player.PlayingAttribute.Stamina = 20;
      player.PlayingAttribute.Strength = 20;
      player.PlayingAttribute.Consistency = 20;
      player.PlayingAttribute.Dirtiness = 2;
      player.PlayingAttribute.ImportantMatches = 20;
      player.PlayingAttribute.InjuryProneness = 2;
      player.PlayingAttribute.Versatility = 20;
      player.Fitness = 10000;
      player.MatchFitness = 10000;
      player.CurrentAbility = 200;
      player.PotentialAbility = 200;
      player.PlayingAttribute.LeftFoot = 20;
      player.PlayingAttribute.RightFoot = 20;
      player.Contracts[0].Happiness = 100;
    }
    this.UpdateTeamList();
  }
}
