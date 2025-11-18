// Decompiled with JetBrains decompiler
// Type: FMEditorLive.frmMain
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.FMObjects;
using FMEditorLive.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

#nullable disable
namespace FMEditorLive;

public class frmMain : Form
{
  private IContainer components;
  private StatusStrip statusStrip1;
  private ToolStripProgressBar prgLoadProgress;
  private ToolStripStatusLabel lblStatus;
  private DataGridView dgvTeamsList;
  private ToolStrip toolStrip1;
  private ToolStripButton btnLoadGame;
  private ToolStripSeparator toolStripSeparator1;
  private ToolStripLabel toolStripLabel1;
  private ToolStripTextBox txtSearch;
  private ToolStripStatusLabel toolStripStatusLabel1;
  private ToolStripSeparator toolStripSeparator2;
  private ToolStripButton toolStripButton1;
  private ToolStripButton btnPreferences;
  private TabControl tabControl1;
  private TabPage tabClubs;
  private TabPage tabPeople;
  private DataGridView dgvPeopleList;
  private DataGridViewTextBoxColumn ID;
  private DataGridViewTextBoxColumn FirstName;
  private DataGridViewTextBoxColumn LastName;
  private DataGridViewTextBoxColumn DisplayName;
  private DataGridViewTextBoxColumn CurrentTeam;
  private DataGridViewTextBoxColumn Type;
  private DataGridViewTextBoxColumn MemAddress;
  private DataGridViewTextBoxColumn ClubID;
  private DataGridViewTextBoxColumn ClubName;
  private DataGridViewTextBoxColumn clmBalance;
  private DataGridViewTextBoxColumn clmTransferBudget;
  private DataGridViewTextBoxColumn ClubMemAddress;
  private ToolStripButton toolStripButton2;
  private ToolStripButton btnAdvancedSearch;
  private TabPage tabStadiums;
  private DataGridView dgvStadiums;
  private DataGridViewTextBoxColumn clmStadiumID;
  private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
  private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
  private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

  public frmMain()
  {
    this.InitializeComponent();
    this.dgvTeamsList.DataSource = (object) new List<Club>(0);
    for (int index = 0; index < this.dgvTeamsList.Columns.Count; ++index)
      this.dgvTeamsList.Columns[index].Visible = Settings.Default.VisibleClubColumns.Contains(this.dgvTeamsList.Columns[index].DataPropertyName);
    this.dgvPeopleList.DataSource = (object) new List<Person>(0);
    for (int index = 0; index < this.dgvPeopleList.Columns.Count; ++index)
      this.dgvPeopleList.Columns[index].Visible = Settings.Default.VisiblePersonColumns.Contains(this.dgvPeopleList.Columns[index].DataPropertyName);
    this.dgvStadiums.AutoGenerateColumns = false;
    
    // Handle DataError events when FM process closes
    this.dgvTeamsList.DataError += DataGridView_DataError;
    this.dgvPeopleList.DataError += DataGridView_DataError;
    this.dgvStadiums.DataError += DataGridView_DataError;
  }

  private void DataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
  {
    // Suppress the error when FM2014 closes - just show empty/default values
    e.ThrowException = false;
  }

  private void btnLoadGame_Click(object sender, EventArgs e)
  {
    try
    {
      MainProcess.LoadGame(this.prgLoadProgress.ProgressBar);
    }
    catch (Exception ex)
    {
      int num = (int) MessageBox.Show(ex.Message);
      return;
    }
    this.txtSearch.Enabled = true;
    this.btnPreferences.Enabled = true;
    this.lblStatus.Text = string.Format("Game Loaded. ID: {3} - {4} :: {0} Clubs, {1} Persons, {2} Nations ", (object) MainProcess.Clubs.Length, (object) MainProcess.Persons.Count, (object) MainProcess.Nations.Length, (object) MainProcess.GameID, (object) MainProcess.CurrentDate().ToShortDateString());
  }

  private int GetDaysInAYear(int day, int month, int year)
  {
    int num = 0;
    for (int month1 = 1; month1 < month; ++month1)
      num += DateTime.DaysInMonth(year, month1);
    return num + day;
  }

  private void toolStripTextBox1_KeyDown(object sender, KeyEventArgs e)
  {
    if (e.KeyCode != Keys.Return)
      return;
    DateTime now1 = DateTime.Now;
    List<Club> club = MainProcess.FindClub(this.txtSearch.Text);
    TimeSpan timeSpan1 = DateTime.Now - now1;
    DateTime now2 = DateTime.Now;
    this.dgvTeamsList.DataSource = (object) club.ToArray();
    for (int index = 0; index < this.dgvTeamsList.Columns.Count; ++index)
      this.dgvTeamsList.Columns[index].Visible = Settings.Default.VisibleClubColumns.Contains(this.dgvTeamsList.Columns[index].DataPropertyName);
    TimeSpan timeSpan2 = DateTime.Now - now2;
    Application.DoEvents();
    DateTime now3 = DateTime.Now;
    List<Person> person = MainProcess.FindPerson(this.txtSearch.Text);
    TimeSpan timeSpan3 = DateTime.Now - now3;
    DateTime now4 = DateTime.Now;
    this.dgvPeopleList.DataSource = (object) person;
    for (int index = 0; index < this.dgvPeopleList.Columns.Count; ++index)
      this.dgvPeopleList.Columns[index].Visible = Settings.Default.VisiblePersonColumns.Contains(this.dgvPeopleList.Columns[index].DataPropertyName);
    TimeSpan timeSpan4 = DateTime.Now - now4;
    Application.DoEvents();
    this.dgvStadiums.DataSource = (object) MainProcess.FindStadium(this.txtSearch.Text);
  }

  private void dgvTeamsList_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
  {
    if (e.RowIndex < 0)
      return;
    Club club = MainProcess.GetClub((int) this.dgvTeamsList["ClubID", e.RowIndex].Value);
    if (this.dgvTeamsList[e.ColumnIndex, e.RowIndex].OwningColumn.Name == "ClubMemAddress")
      new frmDebugClub(club).Show();
    else
      new frmClub(club).Show();
  }

  private void toolStripButton1_Click(object sender, EventArgs e)
  {
    int num = (int) new frmAbout().ShowDialog();
  }

  private void btnPreferences_Click(object sender, EventArgs e)
  {
    int num = (int) new frmPreferences().ShowDialog();
  }

  private void dgvTeamsList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
  {
    if (this.dgvTeamsList.Rows.Count > 0)
      this.tabClubs.Text = $"Clubs ({this.dgvTeamsList.Rows.Count})";
    else
      this.tabClubs.Text = "Clubs";
  }

  private void dgvTeamsList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
  {
    if (this.dgvTeamsList.Rows.Count > 0)
      this.tabClubs.Text = $"Clubs ({this.dgvTeamsList.Rows.Count})";
    else
      this.tabClubs.Text = "Clubs";
  }

  private void dgvPeopleList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
  {
    if (this.dgvPeopleList.Rows.Count > 0)
      this.tabPeople.Text = $"People ({this.dgvPeopleList.Rows.Count})";
    else
      this.tabPeople.Text = "People";
  }

  private void dgvPeopleList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
  {
    if (this.dgvPeopleList.Rows.Count > 0)
      this.tabPeople.Text = $"People ({this.dgvPeopleList.Rows.Count})";
    else
      this.tabPeople.Text = "People";
  }

  private void dgvPeopleList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
  {
    if (e.RowIndex < 0)
      return;
    Person person = MainProcess.GetPerson((int) this.dgvPeopleList["ID", e.RowIndex].Value);
    if (this.dgvPeopleList[e.ColumnIndex, e.RowIndex].OwningColumn.Name == "MemAddress")
      new frmDebugPerson(person).Show();
    else
      new frmPerson(person).Show();
  }

  private void dgvStadiumsList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
  {
    if (e.RowIndex < 0)
      return;
    new frmStadium(MainProcess.GetStadium((int) this.dgvStadiums["clmStadiumID", e.RowIndex].Value)).Show();
  }

  private void toolStripButton2_Click(object sender, EventArgs e)
  {
    SaveFileDialog saveFileDialog = new SaveFileDialog();
    saveFileDialog.Filter = "*.csv|*.csv";
    if (saveFileDialog.ShowDialog() != DialogResult.OK)
      return;
    this.ExportToCsv(saveFileDialog.FileName);
  }

  private void ExportToCsv(string filename)
  {
    DataTable dataTable = new DataTable();
    FileStream fileStream1 = new FileStream("expProps.txt", FileMode.Open, FileAccess.Read);
    StreamReader streamReader = new StreamReader((Stream) fileStream1);
    while (!streamReader.EndOfStream)
    {
      string[] array = streamReader.ReadLine().Split(';');
      if (array.Length == 1)
      {
        Array.Resize<string>(ref array, 2);
        string[] strArray = array[0].Split('.');
        array[1] = strArray[strArray.Length - 1];
      }
      dataTable.Columns.Add(array[0]).Caption = array[1];
    }
    streamReader.Close();
    fileStream1.Close();
    foreach (Person person in (List<Person>) this.dgvPeopleList.DataSource)
    {
      DataRow dataRow = dataTable.Rows.Add();
      foreach (DataColumn column in (InternalDataCollectionBase) dataTable.Columns)
        dataRow[column] = MainProcess.GetValue((object) person, column.ColumnName);
    }
    FileStream fileStream2 = new FileStream(filename, FileMode.Create);
    StreamWriter streamWriter = new StreamWriter((Stream) fileStream2);
    for (int index = 0; index < dataTable.Columns.Count - 1; ++index)
      streamWriter.Write($"\"{dataTable.Columns[index].Caption}\";");
    streamWriter.Write($"\"{dataTable.Columns[dataTable.Columns.Count - 1].Caption}\"\n");
    foreach (DataRow row in (InternalDataCollectionBase) dataTable.Rows)
    {
      for (int columnIndex = 0; columnIndex < dataTable.Columns.Count - 1; ++columnIndex)
        streamWriter.Write($"\"{row[columnIndex].ToString()}\";");
      streamWriter.Write($"\"{row[dataTable.Columns.Count - 1].ToString()}\"\n");
    }
    streamWriter.Close();
    fileStream2.Close();
  }

  private void btnAdvancedSearch_Click(object sender, EventArgs e)
  {
    frmAdvancedSearch frmAdvancedSearch = new frmAdvancedSearch();
    if (frmAdvancedSearch.ShowDialog() != DialogResult.OK)
      return;
    this.dgvPeopleList.DataSource = (object) MainProcess.FindPerson(frmAdvancedSearch.Filters);
  }

  private void dgvStadiums_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
  {
    if (this.dgvStadiums.Rows.Count > 0)
      this.tabStadiums.Text = $"Stadiums ({this.dgvStadiums.Rows.Count})";
    else
      this.tabStadiums.Text = "Stadiums";
  }

  private void dgvStadiums_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
  {
    if (this.dgvStadiums.Rows.Count > 0)
      this.tabStadiums.Text = $"Stadiums ({this.dgvStadiums.Rows.Count})";
    else
      this.tabStadiums.Text = "Stadiums";
  }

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
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (frmMain));
    DataGridViewCellStyle gridViewCellStyle4 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle5 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle6 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle7 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle8 = new DataGridViewCellStyle();
    this.statusStrip1 = new StatusStrip();
    this.lblStatus = new ToolStripStatusLabel();
    this.prgLoadProgress = new ToolStripProgressBar();
    this.toolStripStatusLabel1 = new ToolStripStatusLabel();
    this.dgvTeamsList = new DataGridView();
    this.ClubID = new DataGridViewTextBoxColumn();
    this.ClubName = new DataGridViewTextBoxColumn();
    this.clmBalance = new DataGridViewTextBoxColumn();
    this.clmTransferBudget = new DataGridViewTextBoxColumn();
    this.ClubMemAddress = new DataGridViewTextBoxColumn();
    this.toolStrip1 = new ToolStrip();
    this.btnLoadGame = new ToolStripButton();
    this.toolStripSeparator1 = new ToolStripSeparator();
    this.toolStripLabel1 = new ToolStripLabel();
    this.txtSearch = new ToolStripTextBox();
    this.btnAdvancedSearch = new ToolStripButton();
    this.toolStripSeparator2 = new ToolStripSeparator();
    this.btnPreferences = new ToolStripButton();
    this.toolStripButton1 = new ToolStripButton();
    this.toolStripButton2 = new ToolStripButton();
    this.tabControl1 = new TabControl();
    this.tabClubs = new TabPage();
    this.tabPeople = new TabPage();
    this.dgvPeopleList = new DataGridView();
    this.ID = new DataGridViewTextBoxColumn();
    this.FirstName = new DataGridViewTextBoxColumn();
    this.LastName = new DataGridViewTextBoxColumn();
    this.DisplayName = new DataGridViewTextBoxColumn();
    this.CurrentTeam = new DataGridViewTextBoxColumn();
    this.Type = new DataGridViewTextBoxColumn();
    this.MemAddress = new DataGridViewTextBoxColumn();
    this.tabStadiums = new TabPage();
    this.dgvStadiums = new DataGridView();
    this.clmStadiumID = new DataGridViewTextBoxColumn();
    this.dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
    this.dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
    this.dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
    this.statusStrip1.SuspendLayout();
    ((ISupportInitialize) this.dgvTeamsList).BeginInit();
    this.toolStrip1.SuspendLayout();
    this.tabControl1.SuspendLayout();
    this.tabClubs.SuspendLayout();
    this.tabPeople.SuspendLayout();
    ((ISupportInitialize) this.dgvPeopleList).BeginInit();
    this.tabStadiums.SuspendLayout();
    ((ISupportInitialize) this.dgvStadiums).BeginInit();
    this.SuspendLayout();
    this.statusStrip1.Items.AddRange(new ToolStripItem[3]
    {
      (ToolStripItem) this.lblStatus,
      (ToolStripItem) this.prgLoadProgress,
      (ToolStripItem) this.toolStripStatusLabel1
    });
    this.statusStrip1.Location = new Point(0, 483);
    this.statusStrip1.Name = "statusStrip1";
    this.statusStrip1.Padding = new Padding(1, 0, 13, 0);
    this.statusStrip1.Size = new Size(708, 22);
    this.statusStrip1.TabIndex = 1;
    this.statusStrip1.Text = "statusStrip1";
    this.lblStatus.Name = "lblStatus";
    this.lblStatus.Size = new Size(0, 17);
    this.prgLoadProgress.Name = "prgLoadProgress";
    this.prgLoadProgress.Size = new Size(101, 31 /*0x1F*/);
    this.prgLoadProgress.Visible = false;
    this.toolStripStatusLabel1.ForeColor = SystemColors.ButtonShadow;
    this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
    this.toolStripStatusLabel1.Size = new Size(694, 17);
    this.toolStripStatusLabel1.Spring = true;
    this.toolStripStatusLabel1.Text = "FMScout.com | Moddingway.com";
    this.dgvTeamsList.AllowUserToAddRows = false;
    this.dgvTeamsList.AllowUserToDeleteRows = false;
    this.dgvTeamsList.AllowUserToResizeRows = false;
    this.dgvTeamsList.BackgroundColor = SystemColors.Control;
    this.dgvTeamsList.BorderStyle = BorderStyle.Fixed3D;
    this.dgvTeamsList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    this.dgvTeamsList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvTeamsList.Columns.AddRange((DataGridViewColumn) this.ClubID, (DataGridViewColumn) this.ClubName, (DataGridViewColumn) this.clmBalance, (DataGridViewColumn) this.clmTransferBudget, (DataGridViewColumn) this.ClubMemAddress);
    this.dgvTeamsList.Dock = DockStyle.Fill;
    this.dgvTeamsList.GridColor = SystemColors.Control;
    this.dgvTeamsList.Location = new Point(3, 3);
    this.dgvTeamsList.Margin = new Padding(2, 3, 2, 3);
    this.dgvTeamsList.MultiSelect = false;
    this.dgvTeamsList.Name = "dgvTeamsList";
    this.dgvTeamsList.ReadOnly = true;
    this.dgvTeamsList.RowHeadersVisible = false;
    this.dgvTeamsList.RowTemplate.Height = 20;
    this.dgvTeamsList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    this.dgvTeamsList.Size = new Size(670, 420);
    this.dgvTeamsList.TabIndex = 2;
    this.dgvTeamsList.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvTeamsList_CellContentDoubleClick);
    this.dgvTeamsList.RowsAdded += new DataGridViewRowsAddedEventHandler(this.dgvTeamsList_RowsAdded);
    this.dgvTeamsList.RowsRemoved += new DataGridViewRowsRemovedEventHandler(this.dgvTeamsList_RowsRemoved);
    this.ClubID.DataPropertyName = "ID";
    gridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
    this.ClubID.DefaultCellStyle = gridViewCellStyle1;
    this.ClubID.HeaderText = "ID";
    this.ClubID.Name = "ClubID";
    this.ClubID.ReadOnly = true;
    this.ClubName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.ClubName.DataPropertyName = "Name";
    this.ClubName.HeaderText = "Name";
    this.ClubName.Name = "ClubName";
    this.ClubName.ReadOnly = true;
    this.clmBalance.DataPropertyName = "Balance";
    gridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
    gridViewCellStyle2.Format = "N0";
    gridViewCellStyle2.NullValue = (object) null;
    this.clmBalance.DefaultCellStyle = gridViewCellStyle2;
    this.clmBalance.HeaderText = "Balance";
    this.clmBalance.Name = "clmBalance";
    this.clmBalance.ReadOnly = true;
    this.clmBalance.Width = 110;
    gridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
    this.clmTransferBudget.DefaultCellStyle = gridViewCellStyle3;
    this.clmTransferBudget.HeaderText = "Transfer Budget";
    this.clmTransferBudget.Name = "clmTransferBudget";
    this.clmTransferBudget.ReadOnly = true;
    this.clmTransferBudget.Width = 110;
    this.ClubMemAddress.DataPropertyName = "MemoryAddress";
    this.ClubMemAddress.HeaderText = "Mem Address";
    this.ClubMemAddress.Name = "ClubMemAddress";
    this.ClubMemAddress.ReadOnly = true;
    this.ClubMemAddress.Visible = false;
    this.toolStrip1.Items.AddRange(new ToolStripItem[9]
    {
      (ToolStripItem) this.btnLoadGame,
      (ToolStripItem) this.toolStripSeparator1,
      (ToolStripItem) this.toolStripLabel1,
      (ToolStripItem) this.txtSearch,
      (ToolStripItem) this.btnAdvancedSearch,
      (ToolStripItem) this.toolStripSeparator2,
      (ToolStripItem) this.btnPreferences,
      (ToolStripItem) this.toolStripButton1,
      (ToolStripItem) this.toolStripButton2
    });
    this.toolStrip1.Location = new Point(0, 0);
    this.toolStrip1.Name = "toolStrip1";
    this.toolStrip1.Size = new Size(708, 25);
    this.toolStrip1.TabIndex = 4;
    this.toolStrip1.Text = "toolStrip1";
    this.btnLoadGame.Image = (Image) componentResourceManager.GetObject("btnLoadGame.Image");
    this.btnLoadGame.ImageTransparentColor = Color.Magenta;
    this.btnLoadGame.Name = "btnLoadGame";
    this.btnLoadGame.Size = new Size(87, 22);
    this.btnLoadGame.Text = "Load Game";
    this.btnLoadGame.Click += new EventHandler(this.btnLoadGame_Click);
    this.toolStripSeparator1.Name = "toolStripSeparator1";
    this.toolStripSeparator1.Size = new Size(6, 25);
    this.toolStripLabel1.Name = "toolStripLabel1";
    this.toolStripLabel1.Size = new Size(42, 22);
    this.toolStripLabel1.Text = "Search";
    this.txtSearch.Enabled = false;
    this.txtSearch.Name = "txtSearch";
    this.txtSearch.Size = new Size(100, 25);
    this.txtSearch.KeyDown += new KeyEventHandler(this.toolStripTextBox1_KeyDown);
    this.btnAdvancedSearch.DisplayStyle = ToolStripItemDisplayStyle.Text;
    this.btnAdvancedSearch.Image = (Image) componentResourceManager.GetObject("btnAdvancedSearch.Image");
    this.btnAdvancedSearch.ImageTransparentColor = Color.Magenta;
    this.btnAdvancedSearch.Name = "btnAdvancedSearch";
    this.btnAdvancedSearch.Size = new Size(102, 22);
    this.btnAdvancedSearch.Text = "Advanced Search";
    this.btnAdvancedSearch.Visible = false;
    this.btnAdvancedSearch.Click += new EventHandler(this.btnAdvancedSearch_Click);
    this.toolStripSeparator2.Name = "toolStripSeparator2";
    this.toolStripSeparator2.Size = new Size(6, 25);
    this.btnPreferences.Enabled = false;
    this.btnPreferences.Image = (Image) componentResourceManager.GetObject("btnPreferences.Image");
    this.btnPreferences.ImageTransparentColor = Color.Magenta;
    this.btnPreferences.Name = "btnPreferences";
    this.btnPreferences.Size = new Size(88, 22);
    this.btnPreferences.Text = "Preferences";
    this.btnPreferences.Click += new EventHandler(this.btnPreferences_Click);
    this.toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
    this.toolStripButton1.Image = (Image) componentResourceManager.GetObject("toolStripButton1.Image");
    this.toolStripButton1.ImageTransparentColor = Color.Magenta;
    this.toolStripButton1.Name = "toolStripButton1";
    this.toolStripButton1.Size = new Size(44, 22);
    this.toolStripButton1.Text = "About";
    this.toolStripButton1.Click += new EventHandler(this.toolStripButton1_Click);
    this.toolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Image;
    this.toolStripButton2.Image = (Image) componentResourceManager.GetObject("toolStripButton2.Image");
    this.toolStripButton2.ImageTransparentColor = Color.Magenta;
    this.toolStripButton2.Name = "toolStripButton2";
    this.toolStripButton2.Size = new Size(23, 22);
    this.toolStripButton2.Text = "toolStripButton2";
    this.toolStripButton2.Visible = false;
    this.toolStripButton2.Click += new EventHandler(this.toolStripButton2_Click);
    this.tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.tabControl1.Controls.Add((Control) this.tabClubs);
    this.tabControl1.Controls.Add((Control) this.tabPeople);
    this.tabControl1.Controls.Add((Control) this.tabStadiums);
    this.tabControl1.Location = new Point(12, 28);
    this.tabControl1.Name = "tabControl1";
    this.tabControl1.SelectedIndex = 0;
    this.tabControl1.Size = new Size(684, 452);
    this.tabControl1.SizeMode = TabSizeMode.FillToRight;
    this.tabControl1.TabIndex = 5;
    this.tabClubs.Controls.Add((Control) this.dgvTeamsList);
    this.tabClubs.Location = new Point(4, 22);
    this.tabClubs.Name = "tabClubs";
    this.tabClubs.Padding = new Padding(3);
    this.tabClubs.Size = new Size(676, 426);
    this.tabClubs.TabIndex = 0;
    this.tabClubs.Text = "Clubs";
    this.tabClubs.UseVisualStyleBackColor = true;
    this.tabPeople.Controls.Add((Control) this.dgvPeopleList);
    this.tabPeople.Location = new Point(4, 22);
    this.tabPeople.Name = "tabPeople";
    this.tabPeople.Padding = new Padding(3);
    this.tabPeople.Size = new Size(676, 426);
    this.tabPeople.TabIndex = 1;
    this.tabPeople.Text = "People";
    this.tabPeople.UseVisualStyleBackColor = true;
    this.dgvPeopleList.AllowUserToAddRows = false;
    this.dgvPeopleList.AllowUserToDeleteRows = false;
    this.dgvPeopleList.AllowUserToOrderColumns = true;
    this.dgvPeopleList.AllowUserToResizeRows = false;
    this.dgvPeopleList.BackgroundColor = SystemColors.Control;
    this.dgvPeopleList.BorderStyle = BorderStyle.Fixed3D;
    this.dgvPeopleList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    this.dgvPeopleList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvPeopleList.Columns.AddRange((DataGridViewColumn) this.ID, (DataGridViewColumn) this.FirstName, (DataGridViewColumn) this.LastName, (DataGridViewColumn) this.DisplayName, (DataGridViewColumn) this.CurrentTeam, (DataGridViewColumn) this.Type, (DataGridViewColumn) this.MemAddress);
    this.dgvPeopleList.Dock = DockStyle.Fill;
    this.dgvPeopleList.GridColor = SystemColors.Control;
    this.dgvPeopleList.Location = new Point(3, 3);
    this.dgvPeopleList.Margin = new Padding(2, 3, 2, 3);
    this.dgvPeopleList.MultiSelect = false;
    this.dgvPeopleList.Name = "dgvPeopleList";
    this.dgvPeopleList.ReadOnly = true;
    this.dgvPeopleList.RowHeadersVisible = false;
    this.dgvPeopleList.RowTemplate.Height = 20;
    this.dgvPeopleList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    this.dgvPeopleList.Size = new Size(670, 420);
    this.dgvPeopleList.TabIndex = 3;
    this.dgvPeopleList.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvPeopleList_CellDoubleClick);
    this.dgvPeopleList.RowsAdded += new DataGridViewRowsAddedEventHandler(this.dgvPeopleList_RowsAdded);
    this.dgvPeopleList.RowsRemoved += new DataGridViewRowsRemovedEventHandler(this.dgvPeopleList_RowsRemoved);
    this.ID.DataPropertyName = "ID";
    gridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
    this.ID.DefaultCellStyle = gridViewCellStyle4;
    this.ID.HeaderText = "ID";
    this.ID.Name = "ID";
    this.ID.ReadOnly = true;
    this.FirstName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.FirstName.DataPropertyName = "FirstName";
    this.FirstName.HeaderText = "First Name";
    this.FirstName.Name = "FirstName";
    this.FirstName.ReadOnly = true;
    this.LastName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.LastName.DataPropertyName = "LastName";
    gridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
    this.LastName.DefaultCellStyle = gridViewCellStyle5;
    this.LastName.HeaderText = "Last Name";
    this.LastName.Name = "LastName";
    this.LastName.ReadOnly = true;
    this.DisplayName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.DisplayName.DataPropertyName = "DisplayName";
    this.DisplayName.HeaderText = "Display Name";
    this.DisplayName.Name = "DisplayName";
    this.DisplayName.ReadOnly = true;
    this.CurrentTeam.DataPropertyName = "CurrentTeam";
    this.CurrentTeam.HeaderText = "Current Team";
    this.CurrentTeam.MinimumWidth = 100;
    this.CurrentTeam.Name = "CurrentTeam";
    this.CurrentTeam.ReadOnly = true;
    this.CurrentTeam.Width = 150;
    this.Type.DataPropertyName = "Type";
    gridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
    this.Type.DefaultCellStyle = gridViewCellStyle6;
    this.Type.HeaderText = "Type";
    this.Type.Name = "Type";
    this.Type.ReadOnly = true;
    this.Type.Width = 110;
    this.MemAddress.DataPropertyName = "MemoryAddress";
    this.MemAddress.HeaderText = "Mem Address";
    this.MemAddress.Name = "MemAddress";
    this.MemAddress.ReadOnly = true;
    this.MemAddress.Visible = false;
    this.tabStadiums.Controls.Add((Control) this.dgvStadiums);
    this.tabStadiums.Location = new Point(4, 22);
    this.tabStadiums.Name = "tabStadiums";
    this.tabStadiums.Padding = new Padding(3);
    this.tabStadiums.Size = new Size(676, 426);
    this.tabStadiums.TabIndex = 2;
    this.tabStadiums.Text = "Stadiums";
    this.tabStadiums.UseVisualStyleBackColor = true;
    this.dgvStadiums.AllowUserToAddRows = false;
    this.dgvStadiums.AllowUserToDeleteRows = false;
    this.dgvStadiums.AllowUserToResizeRows = false;
    this.dgvStadiums.BackgroundColor = SystemColors.Control;
    this.dgvStadiums.BorderStyle = BorderStyle.Fixed3D;
    this.dgvStadiums.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    this.dgvStadiums.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvStadiums.Columns.AddRange((DataGridViewColumn) this.clmStadiumID, (DataGridViewColumn) this.dataGridViewTextBoxColumn2, (DataGridViewColumn) this.dataGridViewTextBoxColumn3, (DataGridViewColumn) this.dataGridViewTextBoxColumn5);
    this.dgvStadiums.Dock = DockStyle.Fill;
    this.dgvStadiums.GridColor = SystemColors.Control;
    this.dgvStadiums.Location = new Point(3, 3);
    this.dgvStadiums.Margin = new Padding(2, 3, 2, 3);
    this.dgvStadiums.MultiSelect = false;
    this.dgvStadiums.Name = "dgvStadiums";
    this.dgvStadiums.ReadOnly = true;
    this.dgvStadiums.RowHeadersVisible = false;
    this.dgvStadiums.RowTemplate.Height = 20;
    this.dgvStadiums.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    this.dgvStadiums.Size = new Size(670, 420);
    this.dgvStadiums.TabIndex = 3;
    this.dgvStadiums.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvStadiumsList_CellDoubleClick);
    this.dgvStadiums.RowsAdded += new DataGridViewRowsAddedEventHandler(this.dgvStadiums_RowsAdded);
    this.dgvStadiums.RowsRemoved += new DataGridViewRowsRemovedEventHandler(this.dgvStadiums_RowsRemoved);
    this.clmStadiumID.DataPropertyName = "ID";
    gridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
    this.clmStadiumID.DefaultCellStyle = gridViewCellStyle7;
    this.clmStadiumID.HeaderText = "ID";
    this.clmStadiumID.Name = "clmStadiumID";
    this.clmStadiumID.ReadOnly = true;
    this.dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.dataGridViewTextBoxColumn2.DataPropertyName = "Name";
    this.dataGridViewTextBoxColumn2.HeaderText = "Name";
    this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
    this.dataGridViewTextBoxColumn2.ReadOnly = true;
    this.dataGridViewTextBoxColumn3.DataPropertyName = "Capacity";
    gridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
    gridViewCellStyle8.Format = "N0";
    gridViewCellStyle8.NullValue = (object) null;
    this.dataGridViewTextBoxColumn3.DefaultCellStyle = gridViewCellStyle8;
    this.dataGridViewTextBoxColumn3.HeaderText = "Capacity";
    this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
    this.dataGridViewTextBoxColumn3.ReadOnly = true;
    this.dataGridViewTextBoxColumn3.Width = 110;
    this.dataGridViewTextBoxColumn5.DataPropertyName = "MemoryAddress";
    this.dataGridViewTextBoxColumn5.HeaderText = "Mem Address";
    this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
    this.dataGridViewTextBoxColumn5.ReadOnly = true;
    this.dataGridViewTextBoxColumn5.Visible = false;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(708, 505);
    this.Controls.Add((Control) this.tabControl1);
    this.Controls.Add((Control) this.toolStrip1);
    this.Controls.Add((Control) this.statusStrip1);
    this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 161);
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.Margin = new Padding(2, 3, 2, 3);
    this.Name = nameof (frmMain);
    this.StartPosition = FormStartPosition.CenterScreen;
    this.Text = "FM Editor Live 2014";
    this.statusStrip1.ResumeLayout(false);
    this.statusStrip1.PerformLayout();
    ((ISupportInitialize) this.dgvTeamsList).EndInit();
    this.toolStrip1.ResumeLayout(false);
    this.toolStrip1.PerformLayout();
    this.tabControl1.ResumeLayout(false);
    this.tabClubs.ResumeLayout(false);
    this.tabPeople.ResumeLayout(false);
    ((ISupportInitialize) this.dgvPeopleList).EndInit();
    this.tabStadiums.ResumeLayout(false);
    ((ISupportInitialize) this.dgvStadiums).EndInit();
    this.ResumeLayout(false);
    this.PerformLayout();
  }
}
