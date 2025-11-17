// Decompiled with JetBrains decompiler
// Type: FMEditorLive.frmPerson
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using FMEditorLive.FMObjects;
using FMEditorLive.Properties;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

#nullable disable
namespace FMEditorLive;

public class frmPerson : Form
{
  private Person cPerson;
  private IContainer components;
  private TabControl tabControl1;
  private TabPage tabProfile;
  private Label lblPersonName;
  private Label lblPersonID;
  private TableLayoutPanel tblInformation;
  private Label label1;
  private Label label2;
  private Label label3;
  private Label label4;
  private TextBox txtFirstName;
  private TextBox txtPersonID;
  private Label label8;
  private Label label9;
  private Button btnSaveChanges;
  private Button btnRefresh;
  private Label label5;
  private Label label6;
  private TextBox txtLastName;
  private TextBox txtNickName;
  private ComboBox cmbNationality;
  private DateTimePicker datBirthday;
  private TableLayoutPanel tableLayoutPanel1;
  private DataGridView dgvTechnical;
  private DataGridView dgvPhysical;
  private DataGridView dgvMental;
  private Label label10;
  private DataGridView dgvHidden;
  private FlowLayoutPanel flowLayoutPanel2;
  private NumericUpDown numLeftFoot;
  private Label label12;
  private NumericUpDown numRightFoot;
  private NumericUpDown numCA;
  private NumericUpDown numPA;
  private Button btnHeal;
  private TabPage tabRelations;
  private DataGridView dgvRelations;
  private DataGridViewComboBoxColumn clmType;
  private DataGridViewTextBoxColumn clmReferenceObject;
  private DataGridViewButtonColumn clmChangeReference;
  private DataGridViewTextBoxColumn clmReferenceType;
  private DataGridViewTextBoxColumn clmAmount;
  private TabPage tabContracts;
  private NumericUpDown numCurrentJadeness;
  private Label label18;
  private NumericUpDown numMaxJadeness;
  private NumericUpDown numCurentMatchFitness;
  private Label label17;
  private NumericUpDown numMaxMatchFitness;
  private NumericUpDown numCurrentFitness;
  private Label label16;
  private NumericUpDown numMaxFitness;
  private Button btnDestroy;
  private TabPage tabPositions;
  private TableLayoutPanel tableLayoutPanel2;
  private TableLayoutPanel tableLayoutPanel3;
  private NumericUpDown numUDST;
  private NumericUpDown numUDAMR;
  private NumericUpDown numUDAMC;
  private NumericUpDown numUDAML;
  private NumericUpDown numUDMR;
  private NumericUpDown numUDMC;
  private NumericUpDown numUDML;
  private NumericUpDown numUDDM;
  private NumericUpDown numUDWBR;
  private NumericUpDown numUDWBL;
  private NumericUpDown numUDDR;
  private NumericUpDown numUDDC;
  private NumericUpDown numUDDL;
  private NumericUpDown numUDSW;
  private Label label49;
  private Label label33;
  private Label label37;
  private Label label36;
  private Label label38;
  private Label label39;
  private Label label40;
  private Label label41;
  private Label label42;
  private Label label43;
  private Label label44;
  private Label label45;
  private Label label46;
  private Label label47;
  private Label label48;
  private NumericUpDown numUDGK;
  private Panel panel1;
  private PictureBox imgWBRweakGreen;
  private PictureBox imgGKGreen;
  private PictureBox imgSWGreen;
  private PictureBox imgDRGreen;
  private PictureBox imgDCGreen;
  private PictureBox imgDLGreen;
  private PictureBox imgWBRGreen;
  private PictureBox imgDMGreen;
  private PictureBox imgWBLGreen;
  private PictureBox imgMRGreen;
  private PictureBox imgMCGreen;
  private PictureBox imgMLGreen;
  private PictureBox imgAMRGreen;
  private PictureBox imgGKweakGreen;
  private PictureBox imgSWweakGreen;
  private PictureBox imgDRweakGreen;
  private PictureBox imgDCweakGreen;
  private PictureBox imgDLweakGreen;
  private PictureBox imgWMRweakGreen;
  private PictureBox imgDMweakGreen;
  private PictureBox imgWBLweakGreen;
  private PictureBox imgMRweakGreen;
  private PictureBox imgMCweakGreen;
  private PictureBox imgMLweakGreen;
  private PictureBox imgAMRweakGreen;
  private PictureBox imgGKOrange;
  private PictureBox imgSWOrange;
  private PictureBox imgDROrange;
  private PictureBox imgDCOrange;
  private PictureBox imgDLOrange;
  private PictureBox imgWBROrange;
  private PictureBox imgDMOrange;
  private PictureBox imgWBLOrange;
  private PictureBox imgMROrange;
  private PictureBox imgMCOrange;
  private PictureBox imgMLOrange;
  private PictureBox imgAMROrange;
  private PictureBox imgGKYellow;
  private PictureBox imgSWYellow;
  private PictureBox imgDRYellow;
  private PictureBox imgDCYellow;
  private PictureBox imgDLYellow;
  private PictureBox imgWBRYellow;
  private PictureBox imgDMYellow;
  private PictureBox imgWBLYellow;
  private PictureBox imgMLYellow;
  private PictureBox imgMCYellow;
  private PictureBox imgMRYellow;
  private PictureBox imgAMRYellow;
  private PictureBox imgGKweakYellow;
  private PictureBox imgSWweakYellow;
  private PictureBox imgDRweakYellow;
  private PictureBox imgDCweakYellow;
  private PictureBox imgDLweakYellow;
  private PictureBox imgWBRweakYellow;
  private PictureBox imgDMweakYellow;
  private PictureBox imgWBLweakYellow;
  private PictureBox imgMLweakYellow;
  private PictureBox imgMCweakYellow;
  private PictureBox imgMRweakYellow;
  private PictureBox imgAMRweakYellow;
  private PictureBox imgAMLweakYellow;
  private PictureBox imgAMCweakYellow;
  private PictureBox imgAMLOrange;
  private PictureBox imgAMCOrange;
  private PictureBox imgSTweakGreen;
  private PictureBox imgAMLweakGreen;
  private PictureBox imgAMLYellow;
  private PictureBox imgAMCYellow;
  private PictureBox imgSTYellow;
  private PictureBox imgSTGreen;
  private PictureBox imgAMCGreen;
  private PictureBox imgSTweakYellow;
  private PictureBox imgAMCweakGreen;
  private PictureBox imgAMLGreen;
  private PictureBox imgSTOrange;
  private FlowLayoutPanel flowLayoutPanel6;
  private NumericUpDown numCurrentRep;
  private Label label22;
  private NumericUpDown numCurrentRepMax;
  private FlowLayoutPanel flowLayoutPanel7;
  private NumericUpDown numHomeRep;
  private Label label23;
  private NumericUpDown numHomeRepMax;
  private FlowLayoutPanel flowLayoutPanel8;
  private NumericUpDown numWorldRep;
  private Label label24;
  private NumericUpDown numWordRepMax;
  private DataGridView dgvContracts;
  private DataGridViewTextBoxColumn clmContractTeam;
  private DataGridViewButtonColumn clmContractChangeTeam;
  private DataGridViewTextBoxColumn clmContractWage;
  private DataGridViewTextBoxColumn clmContractEndDate;
  private Label label25;
  private Label label26;
  private Label label27;
  private Label label28;
  private NumericUpDown numHeight;
  private NumericUpDown numWeight;
  private Label label31;
  private Label label32;
  private Label label7;
  private Label label11;
  private Label label34;
  private GroupBox groupBox1;
  private TableLayoutPanel tableLayoutPanel5;
  private GroupBox groupBox2;
  private TableLayoutPanel tableLayoutPanel6;
  private GroupBox groupBox3;
  private TableLayoutPanel tableLayoutPanel4;
  private Label label19;
  private Label label20;
  private Label label21;
  private Label label29;
  private FlowLayoutPanel flowLayoutPanel1;
  private FlowLayoutPanel flowLayoutPanel9;
  private FlowLayoutPanel flowLayoutPanel10;
  private Label lblCondition;
  private FlowLayoutPanel flowLayoutPanel3;
  private Label label13;
  private FlowLayoutPanel flowLayoutPanel4;
  private Label label14;
  private ComboBox cmbPositionHighlight;
  private Label label15;
  private GroupBox groupBox4;
  private TableLayoutPanel tableLayoutPanel7;
  private Label lblPlayerHappiness;
  private FlowLayoutPanel flowLayoutPanel5;
  private NumericUpDown numHappiness;
  private Label label30;
  private NumericUpDown numHappinessMax;
  private Label lblTeamStatus;
  private ComboBox ddlTeamStatus;
  private Label lblSquadNumber;
  private NumericUpDown numSquadNumber;
  private DataGridViewTextBoxColumn TecAbility;
  private DataGridViewTextBoxColumn TecValue;
  private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
  private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
  private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
  private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
  private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
  private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
  private Button butRemoveBans;

  public frmPerson(Person person)
  {
    this.InitializeComponent();
    for (int index = 0; index < MainProcess.Nations.Length; ++index)
      this.cmbNationality.Items.Add((object) new NationCombo(MainProcess.Nations[index].ID, MainProcess.Nations[index].Name));
    this.ddlTeamStatus.DataSource = (object) Enum.GetValues(typeof (TeamStatus));
    this.cPerson = person;
    this.RefreshControls();
  }

  public void RefreshControls()
  {
    this.Text = this.cPerson.DisplayName + " Information";
    this.BackColor = this.cPerson.TextKit.Background;
    this.ForeColor = this.cPerson.TextKit.Foreground;
    this.lblPersonName.Text = this.cPerson.DisplayName;
    if (this.cPerson.Type == PersonType.Player)
    {
      Label lblPersonName = this.lblPersonName;
      lblPersonName.Text = $"{lblPersonName.Text} - {Player.FromPerson(this.cPerson).PlayingAttribute.Position}";
    }
    string name = this.cPerson.Nationality.Name;
    if (this.cPerson.isClubContracted)
      name = this.cPerson.CurrentTeam.Club.Name;
    this.lblPersonID.Text = $"{this.cPerson.ID.ToString()} - {name} - {this.cPerson.Age.ToString()} Years";
    this.txtPersonID.Text = this.cPerson.ID.ToString();
    this.txtFirstName.Text = this.cPerson.FirstName;
    this.txtLastName.Text = this.cPerson.LastName;
    this.txtNickName.Text = this.cPerson.NickName;
    this.datBirthday.Value = this.cPerson.Birthday;
    this.cmbNationality.Text = this.cPerson.Nationality.Name;
    ((DataGridViewComboBoxColumn) this.dgvRelations.Columns["clmType"]).DataSource = (object) Relation.CompleteType.Values.ToList<string>();
    this.dgvRelations.AutoGenerateColumns = false;
    this.dgvRelations.ForeColor = Color.Black;
    this.dgvRelations.DataSource = (object) this.cPerson.Relations;
    this.dgvContracts.AutoGenerateColumns = false;
    this.dgvContracts.ForeColor = Color.Black;
    this.dgvContracts.DataSource = (object) this.cPerson.Contracts;
    this.dgvContracts.Columns["clmContractWage"].HeaderText = $"Wage ({MainProcess.CurrencyManager.SelectedCurrency.CurrencySymbol} {MainProcess.CurrencyManager.SelectedSalaryView.ToString()})";
    if (this.cPerson.Type == PersonType.Player || this.cPerson.Type == PersonType.PlayerStaff)
    {
      Player player = Player.FromPerson(this.cPerson);
      if (this.cPerson.Type == PersonType.PlayerStaff)
        player = (Player) PlayerStaff.FromPerson(this.cPerson);
      this.numCA.Value = (Decimal) player.CurrentAbility;
      this.numPA.Value = (Decimal) player.PotentialAbility;
      this.numLeftFoot.Value = (Decimal) player.PlayingAttribute.LeftFoot;
      this.numRightFoot.Value = (Decimal) player.PlayingAttribute.RightFoot;
      this.numCurrentFitness.Value = (Decimal) player.Fitness;
      this.numCurentMatchFitness.Value = (Decimal) player.MatchFitness;
      this.numCurrentJadeness.Value = (Decimal) player.Jadedness;
      this.numCurrentRep.Value = (Decimal) player.CurrentReputation;
      this.numHomeRep.Value = (Decimal) player.HomeReputation;
      this.numWorldRep.Value = (Decimal) player.WorldReputation;
      this.numHeight.Value = (Decimal) player.Height;
      this.numWeight.Value = (Decimal) player.Weight;
      this.lblCondition.Text = player.Condition.ToString() + "%";
      this.numHappiness.Value = (Decimal) player.Contracts[0].Happiness;
      int squadNumber = (int) player.Contracts[0].SquadNumber;
      this.numSquadNumber.Value = (Decimal) player.Contracts[0].SquadNumber;
      this.ddlTeamStatus.SelectedIndex = (int) Enum.Parse(typeof (TeamStatus), player.Contracts[0].TeamStat.ToString()) - 1;
      this.btnHeal.Visible = true;
      this.btnDestroy.Visible = true;
      string str = "Technical";
      if (player.PlayingAttribute.isGK)
        str = "Goalkeeping";
      ExpandableObjectConverter expandableObjectConverter = new ExpandableObjectConverter();
      this.dgvTechnical.Rows.Clear();
      this.dgvMental.Rows.Clear();
      this.dgvPhysical.Rows.Clear();
      this.dgvHidden.Rows.Clear();
      this.dgvTechnical.ReadOnly = false;
      this.dgvMental.ReadOnly = false;
      this.dgvPhysical.ReadOnly = false;
      this.dgvHidden.ReadOnly = false;
      if (this.dgvTechnical.Columns.Count > 1)
      {
        this.dgvTechnical.Columns[0].ReadOnly = true;
        this.dgvTechnical.Columns[1].ReadOnly = false;
      }
      if (this.dgvMental.Columns.Count > 1)
      {
        this.dgvMental.Columns[0].ReadOnly = true;
        this.dgvMental.Columns[1].ReadOnly = false;
      }
      if (this.dgvPhysical.Columns.Count > 1)
      {
        this.dgvPhysical.Columns[0].ReadOnly = true;
        this.dgvPhysical.Columns[1].ReadOnly = false;
      }
      if (this.dgvHidden.Columns.Count > 1)
      {
        this.dgvHidden.Columns[0].ReadOnly = true;
        this.dgvHidden.Columns[1].ReadOnly = false;
      }
      foreach (PropertyDescriptor property in expandableObjectConverter.GetProperties((object) player.PlayingAttribute))
      {
        if (property.Category == str)
          this.dgvTechnical.Rows.Add((object) property.DisplayName, (object) (byte) property.GetValue((object) player.PlayingAttribute));
        else if (property.Category == "Mental")
          this.dgvMental.Rows.Add((object) property.DisplayName, (object) (byte) property.GetValue((object) player.PlayingAttribute));
        else if (property.Category == "Physical")
          this.dgvPhysical.Rows.Add((object) property.DisplayName, (object) (byte) property.GetValue((object) player.PlayingAttribute));
        else if (property.Category == "Hidden")
          this.dgvHidden.Rows.Add((object) property.DisplayName, (object) (byte) property.GetValue((object) player.PlayingAttribute));
      }
      this.dgvTechnical.Columns[0].HeaderText = str;
      this.dgvTechnical.Sort(this.dgvTechnical.Columns[0], ListSortDirection.Ascending);
      this.dgvMental.Sort(this.dgvMental.Columns[0], ListSortDirection.Ascending);
      this.dgvPhysical.Sort(this.dgvPhysical.Columns[0], ListSortDirection.Ascending);
      this.dgvHidden.Sort(this.dgvHidden.Columns[0], ListSortDirection.Ascending);
      if (this.cPerson.Type == PersonType.Player)
      {
        this.numUDGK.Value = (Decimal) player.PlayingAttribute.GK;
        this.numUDDL.Value = (Decimal) player.PlayingAttribute.DL;
        this.numUDDR.Value = (Decimal) player.PlayingAttribute.DR;
        this.numUDDC.Value = (Decimal) player.PlayingAttribute.DC;
        this.numUDSW.Value = (Decimal) player.PlayingAttribute.SW;
        this.numUDWBL.Value = (Decimal) player.PlayingAttribute.WBL;
        this.numUDWBR.Value = (Decimal) player.PlayingAttribute.WBR;
        this.numUDDM.Value = (Decimal) player.PlayingAttribute.DM;
        this.numUDML.Value = (Decimal) player.PlayingAttribute.ML;
        this.numUDMR.Value = (Decimal) player.PlayingAttribute.MR;
        this.numUDMC.Value = (Decimal) player.PlayingAttribute.MC;
        this.numUDAML.Value = (Decimal) player.PlayingAttribute.AML;
        this.numUDAMR.Value = (Decimal) player.PlayingAttribute.AMR;
        this.numUDAMC.Value = (Decimal) player.PlayingAttribute.AMC;
        this.numUDST.Value = (Decimal) player.PlayingAttribute.ST;
        this.pitchCheck();
      }
      if (!player.PlayingAttribute.isGK)
        this.cmbPositionHighlight.Items.Remove((object) "Goalkeeper - Defend");
      if (!player.PlayingAttribute.isGK)
        return;
      this.cmbPositionHighlight.Items.Clear();
      this.cmbPositionHighlight.Items.Add((object) "Goalkeeper - Defend");
    }
    else
    {
      Staff.FromPerson(this.cPerson);
      this.numCA.Enabled = false;
      this.numPA.Enabled = false;
      this.numLeftFoot.Enabled = false;
      this.numRightFoot.Enabled = false;
      this.numCurentMatchFitness.Enabled = false;
      this.numCurrentFitness.Enabled = false;
      this.numCurrentJadeness.Enabled = false;
      this.numCurrentRep.Enabled = false;
      this.numHomeRep.Enabled = false;
      this.numWorldRep.Enabled = false;
      this.numUDGK.Enabled = false;
      this.numUDDL.Enabled = false;
      this.numUDDR.Enabled = false;
      this.numUDDC.Enabled = false;
      this.numUDSW.Enabled = false;
      this.numUDWBL.Enabled = false;
      this.numUDWBR.Enabled = false;
      this.numUDDM.Enabled = false;
      this.numUDML.Enabled = false;
      this.numUDMR.Enabled = false;
      this.numUDMC.Enabled = false;
      this.numUDAML.Enabled = false;
      this.numUDAMR.Enabled = false;
      this.numUDAMC.Enabled = false;
      this.numUDST.Enabled = false;
    }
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

  private void btnSaveChanges_Click(object sender, EventArgs e)
  {
    this.cPerson.Birthday = this.datBirthday.Value;
    this.cPerson.Nationality = MainProcess.GetNation(((NationCombo) this.cmbNationality.SelectedItem).ID);
    if (!(this.cPerson.Type == PersonType.Player) && !(this.cPerson.Type == PersonType.PlayerStaff))
      return;
    Player player = Player.FromPerson(this.cPerson);
    if (this.cPerson.Type == PersonType.PlayerStaff)
      player = (Player) PlayerStaff.FromPerson(this.cPerson);
    player.CurrentAbility = (short) (byte) this.numCA.Value;
    player.PotentialAbility = (short) (byte) this.numPA.Value;
    player.Fitness = (short) this.numCurrentFitness.Value;
    player.MatchFitness = (short) this.numCurentMatchFitness.Value;
    player.Jadedness = (short) this.numCurrentJadeness.Value;
    player.CurrentReputation = (short) this.numCurrentRep.Value;
    player.HomeReputation = (short) this.numHomeRep.Value;
    player.WorldReputation = (short) this.numWorldRep.Value;
    player.Height = (short) this.numHeight.Value;
    player.Weight = (short) this.numWeight.Value;
    int num1 = (int) Convert.ToInt16(this.numLeftFoot.Value) * 5;
    player.PlayingAttribute.LeftFoot = Convert.ToByte(num1);
    int num2 = (int) Convert.ToInt16(this.numRightFoot.Value) * 5;
    player.PlayingAttribute.RightFoot = Convert.ToByte(num2);
    player.Contracts[0].Happiness = (sbyte) this.numHappiness.Value;
    int num3 = (int) Convert.ToInt16(this.ddlTeamStatus.SelectedIndex) + 1;
    player.Contracts[0].teamStatus = Convert.ToByte(num3);
    player.Contracts[0].SquadNumber = (sbyte) this.numSquadNumber.Value;
    
    // Save Technical/Goalkeeping attributes from DataGridView
    foreach (DataGridViewRow row in this.dgvTechnical.Rows)
    {
      if (row.Cells[0].Value != null && row.Cells[1].Value != null)
      {
        string attributeName = row.Cells[0].Value.ToString();
        System.Reflection.PropertyInfo prop = player.PlayingAttribute.GetType().GetProperty(attributeName);
        if (prop != null && prop.CanWrite)
        {
          if (prop.PropertyType == typeof(sbyte))
          {
            sbyte attributeValue = Convert.ToSByte(row.Cells[1].Value);
            prop.SetValue(player.PlayingAttribute, attributeValue, null);
          }
          else if (prop.PropertyType == typeof(byte))
          {
            byte attributeValue = Convert.ToByte(row.Cells[1].Value);
            prop.SetValue(player.PlayingAttribute, attributeValue, null);
          }
        }
      }
    }
    
    // Save Mental attributes from DataGridView
    foreach (DataGridViewRow row in this.dgvMental.Rows)
    {
      if (row.Cells[0].Value != null && row.Cells[1].Value != null)
      {
        string attributeName = row.Cells[0].Value.ToString();
        System.Reflection.PropertyInfo prop = player.PlayingAttribute.GetType().GetProperty(attributeName);
        if (prop != null && prop.CanWrite)
        {
          if (prop.PropertyType == typeof(sbyte))
          {
            sbyte attributeValue = Convert.ToSByte(row.Cells[1].Value);
            prop.SetValue(player.PlayingAttribute, attributeValue, null);
          }
          else if (prop.PropertyType == typeof(byte))
          {
            byte attributeValue = Convert.ToByte(row.Cells[1].Value);
            prop.SetValue(player.PlayingAttribute, attributeValue, null);
          }
        }
      }
    }
    
    // Save Physical attributes from DataGridView
    foreach (DataGridViewRow row in this.dgvPhysical.Rows)
    {
      if (row.Cells[0].Value != null && row.Cells[1].Value != null)
      {
        string attributeName = row.Cells[0].Value.ToString();
        System.Reflection.PropertyInfo prop = player.PlayingAttribute.GetType().GetProperty(attributeName);
        if (prop != null && prop.CanWrite)
        {
          if (prop.PropertyType == typeof(sbyte))
          {
            sbyte attributeValue = Convert.ToSByte(row.Cells[1].Value);
            prop.SetValue(player.PlayingAttribute, attributeValue, null);
          }
          else if (prop.PropertyType == typeof(byte))
          {
            byte attributeValue = Convert.ToByte(row.Cells[1].Value);
            prop.SetValue(player.PlayingAttribute, attributeValue, null);
          }
        }
      }
    }
    
    // Save Hidden attributes from DataGridView
    foreach (DataGridViewRow row in this.dgvHidden.Rows)
    {
      if (row.Cells[0].Value != null && row.Cells[1].Value != null)
      {
        string attributeName = row.Cells[0].Value.ToString();
        System.Reflection.PropertyInfo prop = player.PlayingAttribute.GetType().GetProperty(attributeName);
        if (prop != null && prop.CanWrite)
        {
          if (prop.PropertyType == typeof(sbyte))
          {
            sbyte attributeValue = Convert.ToSByte(row.Cells[1].Value);
            prop.SetValue(player.PlayingAttribute, attributeValue, null);
          }
          else if (prop.PropertyType == typeof(byte))
          {
            byte attributeValue = Convert.ToByte(row.Cells[1].Value);
            prop.SetValue(player.PlayingAttribute, attributeValue, null);
          }
        }
      }
    }
    
    if (!(this.cPerson.Type == PersonType.Player))
      return;
    player.PlayingAttribute.GK = (sbyte) this.numUDGK.Value;
    player.PlayingAttribute.DL = (sbyte) this.numUDDL.Value;
    player.PlayingAttribute.DR = (sbyte) this.numUDDR.Value;
    player.PlayingAttribute.DC = (sbyte) this.numUDDC.Value;
    player.PlayingAttribute.SW = (sbyte) this.numUDSW.Value;
    player.PlayingAttribute.WBL = (sbyte) this.numUDWBL.Value;
    player.PlayingAttribute.WBR = (sbyte) this.numUDWBR.Value;
    player.PlayingAttribute.DM = (sbyte) this.numUDDM.Value;
    player.PlayingAttribute.ML = (sbyte) this.numUDML.Value;
    player.PlayingAttribute.MR = (sbyte) this.numUDMR.Value;
    player.PlayingAttribute.MC = (sbyte) this.numUDMC.Value;
    player.PlayingAttribute.AML = (sbyte) this.numUDAML.Value;
    player.PlayingAttribute.AMR = (sbyte) this.numUDAMR.Value;
    player.PlayingAttribute.AMC = (sbyte) this.numUDAMC.Value;
    player.PlayingAttribute.ST = (sbyte) this.numUDST.Value;
  }

  private void frmPerson_Paint(object sender, PaintEventArgs e)
  {
    Graphics graphics = e.Graphics;
    Color backColor = this.BackColor;
    Color color = Color.FromArgb((int) byte.MaxValue, (int) ((double) backColor.R * 0.7), (int) ((double) backColor.G * 0.7), (int) ((double) backColor.B * 0.7));
    graphics.FillRectangle((Brush) new SolidBrush(color), this.ClientRectangle);
    Brush brush = (Brush) new LinearGradientBrush(new Rectangle(0, 0, this.Width, 100), backColor, color, 90f);
    graphics.FillRectangle(brush, new Rectangle(0, 0, this.Width, 100));
  }

  private void btnRefresh_Click(object sender, EventArgs e) => this.RefreshControls();

  private void btnHeal_Click(object sender, EventArgs e)
  {
    if (this.cPerson.Type == PersonType.Player)
      Player.FromPerson(this.cPerson).Heal();
    else
      PlayerStaff.FromPerson(this.cPerson).Heal();
    this.RefreshControls();
  }

  private void btnDestroy_Click(object sender, EventArgs e)
  {
    if (this.cPerson.Type == PersonType.Player)
      Player.FromPerson(this.cPerson).Destroy();
    else
      PlayerStaff.FromPerson(this.cPerson).Destroy();
    this.RefreshControls();
  }

  private void pitchBuilder_Leave(object sender, EventArgs e)
  {
    Player.FromPerson(this.cPerson);
    NumericUpDown numericUpDown = (NumericUpDown) sender;
    double num = Convert.ToDouble(numericUpDown.Value) * 5.0;
    if (numericUpDown.Name == "numUDGK")
    {
      this.imgGKGreen.Visible = false;
      this.imgGKweakGreen.Visible = false;
      this.imgGKOrange.Visible = false;
      this.imgGKweakYellow.Visible = false;
      this.imgGKYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgGKGreen.Visible = false;
        this.imgGKweakGreen.Visible = false;
        this.imgGKOrange.Visible = false;
        this.imgGKweakYellow.Visible = false;
        this.imgGKYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgGKOrange.Visible = true;
      else if (num <= 55.0)
        this.imgGKYellow.Visible = true;
      else if (num <= 70.0)
        this.imgGKweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgGKweakGreen.Visible = true;
      else
        this.imgGKGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDSW")
    {
      this.imgSWGreen.Visible = false;
      this.imgSWweakGreen.Visible = false;
      this.imgSWOrange.Visible = false;
      this.imgSWweakYellow.Visible = false;
      this.imgSWYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgSWGreen.Visible = false;
        this.imgSWweakGreen.Visible = false;
        this.imgSWOrange.Visible = false;
        this.imgSWweakYellow.Visible = false;
        this.imgSWYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgSWOrange.Visible = true;
      else if (num <= 55.0)
        this.imgSWYellow.Visible = true;
      else if (num <= 70.0)
        this.imgSWweakYellow.Visible = true;
      else if (num < 95.0)
        this.imgSWweakGreen.Visible = true;
      else
        this.imgSWGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDDL")
    {
      this.imgDLGreen.Visible = false;
      this.imgDLweakGreen.Visible = false;
      this.imgDLOrange.Visible = false;
      this.imgDLweakYellow.Visible = false;
      this.imgDLYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgDLGreen.Visible = false;
        this.imgDLweakGreen.Visible = false;
        this.imgDLOrange.Visible = false;
        this.imgDLweakYellow.Visible = false;
        this.imgDLYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgDLOrange.Visible = true;
      else if (num <= 55.0)
        this.imgDLYellow.Visible = true;
      else if (num <= 70.0)
        this.imgDLweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgDLweakGreen.Visible = true;
      else
        this.imgDLGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDDC")
    {
      this.imgDCGreen.Visible = false;
      this.imgDCweakGreen.Visible = false;
      this.imgDCOrange.Visible = false;
      this.imgDCweakYellow.Visible = false;
      this.imgDCYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgDCGreen.Visible = false;
        this.imgDCweakGreen.Visible = false;
        this.imgDCOrange.Visible = false;
        this.imgDCweakYellow.Visible = false;
        this.imgDCYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgDCOrange.Visible = true;
      else if (num <= 55.0)
        this.imgDCYellow.Visible = true;
      else if (num <= 70.0)
        this.imgDCweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgDCweakGreen.Visible = true;
      else
        this.imgDCGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDDR")
    {
      this.imgDRGreen.Visible = false;
      this.imgDRweakGreen.Visible = false;
      this.imgDROrange.Visible = false;
      this.imgDRweakYellow.Visible = false;
      this.imgDRYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgDRGreen.Visible = false;
        this.imgDRweakGreen.Visible = false;
        this.imgDROrange.Visible = false;
        this.imgDRweakYellow.Visible = false;
        this.imgDRYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgDROrange.Visible = true;
      else if (num <= 55.0)
        this.imgDRYellow.Visible = true;
      else if (num <= 70.0)
        this.imgDRweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgDRweakGreen.Visible = true;
      else
        this.imgDRGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDWBL")
    {
      this.imgWBLGreen.Visible = false;
      this.imgWBLweakGreen.Visible = false;
      this.imgWBLOrange.Visible = false;
      this.imgWBLweakYellow.Visible = false;
      this.imgWBLYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgWBLGreen.Visible = false;
        this.imgWBLweakGreen.Visible = false;
        this.imgWBLOrange.Visible = false;
        this.imgWBLweakYellow.Visible = false;
        this.imgWBLYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgWBLOrange.Visible = true;
      else if (num <= 55.0)
        this.imgWBLYellow.Visible = true;
      else if (num <= 70.0)
        this.imgWBLweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgWBLweakGreen.Visible = true;
      else
        this.imgWBLGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDWBR")
    {
      this.imgWBRGreen.Visible = false;
      this.imgWBRweakGreen.Visible = false;
      this.imgWBROrange.Visible = false;
      this.imgWBRweakYellow.Visible = false;
      this.imgWBRYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgWBRGreen.Visible = false;
        this.imgWBRweakGreen.Visible = false;
        this.imgWBROrange.Visible = false;
        this.imgWBRweakYellow.Visible = false;
        this.imgWBRYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgWBROrange.Visible = true;
      else if (num <= 55.0)
        this.imgWBRYellow.Visible = true;
      else if (num <= 70.0)
        this.imgWBRweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgWBRweakGreen.Visible = true;
      else
        this.imgWBRGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDDM")
    {
      this.imgDMGreen.Visible = false;
      this.imgDMweakGreen.Visible = false;
      this.imgDMOrange.Visible = false;
      this.imgDMweakYellow.Visible = false;
      this.imgDMYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgDMGreen.Visible = false;
        this.imgDMweakGreen.Visible = false;
        this.imgDMOrange.Visible = false;
        this.imgDMweakYellow.Visible = false;
        this.imgDMYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgDMOrange.Visible = true;
      else if (num <= 55.0)
        this.imgDMYellow.Visible = true;
      else if (num <= 70.0)
        this.imgDMweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgDMweakGreen.Visible = true;
      else
        this.imgDMGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDML")
    {
      this.imgMLGreen.Visible = false;
      this.imgMLweakGreen.Visible = false;
      this.imgMLOrange.Visible = false;
      this.imgMLweakYellow.Visible = false;
      this.imgMLYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgMLGreen.Visible = false;
        this.imgMLweakGreen.Visible = false;
        this.imgMLOrange.Visible = false;
        this.imgMLweakYellow.Visible = false;
        this.imgMLYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgMLOrange.Visible = true;
      else if (num <= 55.0)
        this.imgMLYellow.Visible = true;
      else if (num <= 70.0)
        this.imgMLweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgMLweakGreen.Visible = true;
      else
        this.imgMLGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDMC")
    {
      this.imgMCGreen.Visible = false;
      this.imgMCweakGreen.Visible = false;
      this.imgMCOrange.Visible = false;
      this.imgMCweakYellow.Visible = false;
      this.imgMCYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgMCGreen.Visible = false;
        this.imgMCweakGreen.Visible = false;
        this.imgMCOrange.Visible = false;
        this.imgMCweakYellow.Visible = false;
        this.imgMCYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgMCOrange.Visible = true;
      else if (num <= 55.0)
        this.imgMCYellow.Visible = true;
      else if (num <= 70.0)
        this.imgMCweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgMCweakGreen.Visible = true;
      else
        this.imgMCGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDMR")
    {
      this.imgMRGreen.Visible = false;
      this.imgMRweakGreen.Visible = false;
      this.imgMROrange.Visible = false;
      this.imgMRweakYellow.Visible = false;
      this.imgMRYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgMRGreen.Visible = false;
        this.imgMRweakGreen.Visible = false;
        this.imgMROrange.Visible = false;
        this.imgMRweakYellow.Visible = false;
        this.imgMRYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgMROrange.Visible = true;
      else if (num <= 55.0)
        this.imgMRYellow.Visible = true;
      else if (num <= 70.0)
        this.imgMRweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgMRweakGreen.Visible = true;
      else
        this.imgMRGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDAML")
    {
      this.imgAMLGreen.Visible = false;
      this.imgAMLweakGreen.Visible = false;
      this.imgAMLOrange.Visible = false;
      this.imgAMLweakYellow.Visible = false;
      this.imgAMLYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgAMLGreen.Visible = false;
        this.imgAMLweakGreen.Visible = false;
        this.imgAMLOrange.Visible = false;
        this.imgAMLweakYellow.Visible = false;
        this.imgAMLYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgAMLOrange.Visible = true;
      else if (num <= 55.0)
        this.imgAMLYellow.Visible = true;
      else if (num <= 70.0)
        this.imgAMLweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgAMLweakGreen.Visible = true;
      else
        this.imgAMLGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDAMC")
    {
      this.imgAMCGreen.Visible = false;
      this.imgAMCweakGreen.Visible = false;
      this.imgAMCOrange.Visible = false;
      this.imgAMCweakYellow.Visible = false;
      this.imgAMCYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgAMCGreen.Visible = false;
        this.imgAMCweakGreen.Visible = false;
        this.imgAMCOrange.Visible = false;
        this.imgAMCweakYellow.Visible = false;
        this.imgAMCYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgAMCOrange.Visible = true;
      else if (num <= 55.0)
        this.imgAMCYellow.Visible = true;
      else if (num <= 70.0)
        this.imgAMCweakYellow.Visible = true;
      else if (num <= 95.0)
        this.imgAMCweakGreen.Visible = true;
      else
        this.imgAMCGreen.Visible = true;
    }
    if (numericUpDown.Name == "numUDAMR")
    {
      this.imgAMRGreen.Visible = false;
      this.imgAMRweakGreen.Visible = false;
      this.imgAMROrange.Visible = false;
      this.imgAMRweakYellow.Visible = false;
      this.imgAMRYellow.Visible = false;
      if (num < 25.0)
      {
        this.imgAMRGreen.Visible = false;
        this.imgAMRweakGreen.Visible = false;
        this.imgAMROrange.Visible = false;
        this.imgAMRweakYellow.Visible = false;
        this.imgAMRYellow.Visible = false;
      }
      else if (num <= 40.0)
        this.imgAMROrange.Visible = true;
      else if (num <= 55.0)
        this.imgAMRYellow.Visible = true;
      else if (num <= 70.0)
        this.imgAMROrange.Visible = true;
      else if (num <= 95.0)
        this.imgAMRweakGreen.Visible = true;
      else
        this.imgAMRGreen.Visible = true;
    }
    if (!(numericUpDown.Name == "numUDST"))
      return;
    this.imgSTGreen.Visible = false;
    this.imgSTweakGreen.Visible = false;
    this.imgSTOrange.Visible = false;
    this.imgSTweakYellow.Visible = false;
    this.imgSTYellow.Visible = false;
    if (num < 25.0)
    {
      this.imgSTGreen.Visible = false;
      this.imgSTweakGreen.Visible = false;
      this.imgSTOrange.Visible = false;
      this.imgSTweakYellow.Visible = false;
      this.imgSTYellow.Visible = false;
    }
    else if (num <= 40.0)
      this.imgSTOrange.Visible = true;
    else if (num <= 55.0)
      this.imgSTYellow.Visible = true;
    else if (num < 70.0)
      this.imgSTweakYellow.Visible = true;
    else if (num < 95.0)
      this.imgSTweakGreen.Visible = true;
    else
      this.imgSTGreen.Visible = true;
  }

  private void pitchCheck()
  {
    Player player = Player.FromPerson(this.cPerson);
    double num1 = (double) ((int) player.PlayingAttribute.GK * 5);
    this.imgGKGreen.Visible = false;
    this.imgGKweakGreen.Visible = false;
    this.imgGKOrange.Visible = false;
    this.imgGKweakYellow.Visible = false;
    this.imgGKYellow.Visible = false;
    if (num1 < 25.0)
    {
      this.imgGKGreen.Visible = false;
      this.imgGKweakGreen.Visible = false;
      this.imgGKOrange.Visible = false;
      this.imgGKweakYellow.Visible = false;
      this.imgGKYellow.Visible = false;
    }
    else if (num1 <= 40.0)
      this.imgGKOrange.Visible = true;
    else if (num1 <= 55.0)
      this.imgGKYellow.Visible = true;
    else if (num1 <= 70.0)
      this.imgGKweakGreen.Visible = true;
    else if (num1 <= 95.0)
      this.imgGKweakGreen.Visible = true;
    else
      this.imgGKGreen.Visible = true;
    double num2 = (double) ((int) player.PlayingAttribute.SW * 5);
    this.imgSWGreen.Visible = false;
    this.imgSWweakGreen.Visible = false;
    this.imgSWOrange.Visible = false;
    this.imgSWweakYellow.Visible = false;
    this.imgSWYellow.Visible = false;
    if (num2 < 25.0)
    {
      this.imgSWGreen.Visible = false;
      this.imgSWweakGreen.Visible = false;
      this.imgSWOrange.Visible = false;
      this.imgSWweakYellow.Visible = false;
      this.imgSWYellow.Visible = false;
    }
    else if (num2 <= 40.0)
      this.imgSWOrange.Visible = true;
    else if (num2 <= 55.0)
      this.imgSWYellow.Visible = true;
    else if (num2 <= 70.0)
      this.imgSWweakYellow.Visible = true;
    else if (num2 <= 95.0)
      this.imgSWweakGreen.Visible = true;
    else
      this.imgSWGreen.Visible = true;
    double num3 = (double) ((int) player.PlayingAttribute.DL * 5);
    this.imgDLGreen.Visible = false;
    this.imgDLweakGreen.Visible = false;
    this.imgDLOrange.Visible = false;
    this.imgDLweakYellow.Visible = false;
    this.imgDLYellow.Visible = false;
    if (num3 < 25.0)
    {
      this.imgDLGreen.Visible = false;
      this.imgDLweakGreen.Visible = false;
      this.imgDLOrange.Visible = false;
      this.imgDLweakYellow.Visible = false;
      this.imgDLYellow.Visible = false;
    }
    else if (num3 <= 40.0)
      this.imgDLOrange.Visible = true;
    else if (num3 <= 55.0)
      this.imgDLYellow.Visible = true;
    else if (num3 <= 70.0)
      this.imgDLweakYellow.Visible = true;
    else if (num3 <= 95.0)
      this.imgDLweakGreen.Visible = true;
    else
      this.imgDLGreen.Visible = true;
    double num4 = (double) ((int) player.PlayingAttribute.DR * 5);
    this.imgDRGreen.Visible = false;
    this.imgDRweakGreen.Visible = false;
    this.imgDROrange.Visible = false;
    this.imgDRweakYellow.Visible = false;
    this.imgDRYellow.Visible = false;
    if (num4 < 25.0)
    {
      this.imgDRGreen.Visible = false;
      this.imgDRweakGreen.Visible = false;
      this.imgDROrange.Visible = false;
      this.imgDRweakYellow.Visible = false;
      this.imgDRYellow.Visible = false;
    }
    else if (num4 <= 40.0)
      this.imgDROrange.Visible = true;
    else if (num4 <= 55.0)
      this.imgDRYellow.Visible = true;
    else if (num4 <= 70.0)
      this.imgDRweakYellow.Visible = true;
    else if (num4 <= 95.0)
      this.imgDRweakGreen.Visible = true;
    else
      this.imgDRGreen.Visible = true;
    double num5 = (double) ((int) player.PlayingAttribute.DC * 5);
    this.imgDCGreen.Visible = false;
    this.imgDCweakGreen.Visible = false;
    this.imgDCOrange.Visible = false;
    this.imgDCweakYellow.Visible = false;
    this.imgDCYellow.Visible = false;
    if (num5 < 25.0)
    {
      this.imgDCGreen.Visible = false;
      this.imgDCweakGreen.Visible = false;
      this.imgDCOrange.Visible = false;
      this.imgDCweakYellow.Visible = false;
      this.imgDCYellow.Visible = false;
    }
    else if (num5 <= 40.0)
      this.imgDCOrange.Visible = true;
    else if (num5 <= 55.0)
      this.imgDCYellow.Visible = true;
    else if (num5 <= 70.0)
      this.imgDCweakYellow.Visible = true;
    else if (num5 <= 95.0)
      this.imgDCweakGreen.Visible = true;
    else
      this.imgDCGreen.Visible = true;
    double num6 = (double) ((int) player.PlayingAttribute.WBL * 5);
    this.imgWBLGreen.Visible = false;
    this.imgWBLweakGreen.Visible = false;
    this.imgWBLOrange.Visible = false;
    this.imgWBLweakYellow.Visible = false;
    this.imgWBLYellow.Visible = false;
    if (num6 < 25.0)
    {
      this.imgWBLGreen.Visible = false;
      this.imgWBLweakGreen.Visible = false;
      this.imgWBLOrange.Visible = false;
      this.imgWBLweakYellow.Visible = false;
      this.imgWBLYellow.Visible = false;
    }
    else if (num6 <= 40.0)
      this.imgWBLOrange.Visible = true;
    else if (num6 <= 55.0)
      this.imgWBLYellow.Visible = true;
    else if (num6 <= 70.0)
      this.imgWBLweakYellow.Visible = true;
    else if (num6 <= 95.0)
      this.imgWBLweakGreen.Visible = true;
    else
      this.imgWBLGreen.Visible = true;
    double wbr = (double) player.PlayingAttribute.WBR;
    this.imgWBRGreen.Visible = false;
    this.imgWBRweakGreen.Visible = false;
    this.imgWBROrange.Visible = false;
    this.imgWBRweakYellow.Visible = false;
    this.imgWBRYellow.Visible = false;
    if (wbr < 25.0)
    {
      this.imgWBRGreen.Visible = false;
      this.imgWBRweakGreen.Visible = false;
      this.imgWBROrange.Visible = false;
      this.imgWBRweakYellow.Visible = false;
      this.imgWBRYellow.Visible = false;
    }
    else if (wbr <= 40.0)
      this.imgWBROrange.Visible = true;
    else if (wbr <= 55.0)
      this.imgWBRYellow.Visible = true;
    else if (wbr <= 70.0)
      this.imgWBRweakYellow.Visible = true;
    else if (wbr <= 95.0)
      this.imgWBRweakGreen.Visible = true;
    else
      this.imgWBRGreen.Visible = true;
    double num7 = (double) ((int) player.PlayingAttribute.DM * 5);
    this.imgDMGreen.Visible = false;
    this.imgDMweakGreen.Visible = false;
    this.imgDMOrange.Visible = false;
    this.imgDMweakYellow.Visible = false;
    this.imgDMYellow.Visible = false;
    if (num7 < 25.0)
    {
      this.imgDMGreen.Visible = false;
      this.imgDMweakGreen.Visible = false;
      this.imgDMOrange.Visible = false;
      this.imgDMweakYellow.Visible = false;
      this.imgDMYellow.Visible = false;
    }
    else if (num7 <= 40.0)
      this.imgDMOrange.Visible = true;
    else if (num7 <= 55.0)
      this.imgDMYellow.Visible = true;
    else if (num7 <= 70.0)
      this.imgDMweakYellow.Visible = true;
    else if (num7 <= 95.0)
      this.imgDMweakGreen.Visible = true;
    else
      this.imgDMGreen.Visible = true;
    double num8 = (double) ((int) player.PlayingAttribute.ML * 5);
    this.imgMLGreen.Visible = false;
    this.imgMLweakGreen.Visible = false;
    this.imgMLOrange.Visible = false;
    this.imgMLweakYellow.Visible = false;
    this.imgMLYellow.Visible = false;
    if (num8 < 25.0)
    {
      this.imgMLGreen.Visible = false;
      this.imgMLweakGreen.Visible = false;
      this.imgMLOrange.Visible = false;
      this.imgMLweakYellow.Visible = false;
      this.imgMLYellow.Visible = false;
    }
    else if (num8 <= 40.0)
      this.imgMLOrange.Visible = true;
    else if (num8 <= 55.0)
      this.imgMLYellow.Visible = true;
    else if (num8 <= 70.0)
      this.imgMLweakYellow.Visible = true;
    else if (num8 <= 95.0)
      this.imgMLweakGreen.Visible = true;
    else
      this.imgMLGreen.Visible = true;
    double num9 = (double) ((int) player.PlayingAttribute.MR * 5);
    this.imgMRGreen.Visible = false;
    this.imgMRweakGreen.Visible = false;
    this.imgMROrange.Visible = false;
    this.imgMRweakYellow.Visible = false;
    this.imgMRYellow.Visible = false;
    if (num9 < 25.0)
    {
      this.imgMRGreen.Visible = false;
      this.imgMRweakGreen.Visible = false;
      this.imgMROrange.Visible = false;
      this.imgMRweakYellow.Visible = false;
      this.imgMRYellow.Visible = false;
    }
    else if (num9 <= 40.0)
      this.imgMROrange.Visible = true;
    else if (num9 <= 55.0)
      this.imgMRYellow.Visible = true;
    else if (num9 <= 70.0)
      this.imgMRweakYellow.Visible = true;
    else if (num9 <= 95.0)
      this.imgMRweakGreen.Visible = true;
    else
      this.imgMRGreen.Visible = true;
    double num10 = (double) ((int) player.PlayingAttribute.MC * 5);
    this.imgMCGreen.Visible = false;
    this.imgMCweakGreen.Visible = false;
    this.imgMCOrange.Visible = false;
    this.imgMCweakYellow.Visible = false;
    this.imgMCYellow.Visible = false;
    if (num10 < 25.0)
    {
      this.imgMCGreen.Visible = false;
      this.imgMCweakGreen.Visible = false;
      this.imgMCOrange.Visible = false;
      this.imgMCweakYellow.Visible = false;
      this.imgMCYellow.Visible = false;
    }
    else if (num10 <= 40.0)
      this.imgMCOrange.Visible = true;
    else if (num10 <= 55.0)
      this.imgMCYellow.Visible = true;
    else if (num10 <= 70.0)
      this.imgMCweakYellow.Visible = true;
    else if (num10 <= 95.0)
      this.imgMCweakGreen.Visible = true;
    else
      this.imgMCGreen.Visible = true;
    double num11 = (double) ((int) player.PlayingAttribute.AML * 5);
    this.imgAMLGreen.Visible = false;
    this.imgAMLweakGreen.Visible = false;
    this.imgAMLOrange.Visible = false;
    this.imgAMLweakYellow.Visible = false;
    this.imgAMLYellow.Visible = false;
    if (num11 < 25.0)
    {
      this.imgAMLGreen.Visible = false;
      this.imgAMLweakGreen.Visible = false;
      this.imgAMLOrange.Visible = false;
      this.imgAMLweakYellow.Visible = false;
      this.imgAMLYellow.Visible = false;
    }
    else if (num11 <= 40.0)
      this.imgAMLOrange.Visible = true;
    else if (num11 <= 55.0)
      this.imgAMLYellow.Visible = true;
    else if (num11 <= 70.0)
      this.imgAMLweakYellow.Visible = true;
    else if (num11 <= 95.0)
      this.imgAMLweakGreen.Visible = true;
    else
      this.imgAMLGreen.Visible = true;
    double num12 = (double) ((int) player.PlayingAttribute.AMR * 5);
    this.imgAMRGreen.Visible = false;
    this.imgAMRweakGreen.Visible = false;
    this.imgAMROrange.Visible = false;
    this.imgAMRweakYellow.Visible = false;
    this.imgAMRYellow.Visible = false;
    if (num12 < 25.0)
    {
      this.imgAMRGreen.Visible = false;
      this.imgAMRweakGreen.Visible = false;
      this.imgAMROrange.Visible = false;
      this.imgAMRweakYellow.Visible = false;
      this.imgAMRYellow.Visible = false;
    }
    else if (num12 <= 40.0)
      this.imgAMROrange.Visible = true;
    else if (num12 <= 55.0)
      this.imgAMRYellow.Visible = true;
    else if (num12 <= 70.0)
      this.imgAMRweakYellow.Visible = true;
    else if (num12 <= 95.0)
      this.imgAMRweakGreen.Visible = true;
    else
      this.imgAMRGreen.Visible = true;
    double num13 = (double) ((int) player.PlayingAttribute.AMC * 5);
    this.imgAMCGreen.Visible = false;
    this.imgAMCweakGreen.Visible = false;
    this.imgAMCOrange.Visible = false;
    this.imgAMCweakYellow.Visible = false;
    this.imgAMCYellow.Visible = false;
    if (num13 < 25.0)
    {
      this.imgAMCGreen.Visible = false;
      this.imgAMCweakGreen.Visible = false;
      this.imgAMCOrange.Visible = false;
      this.imgAMCweakYellow.Visible = false;
      this.imgAMCYellow.Visible = false;
    }
    else if (num13 <= 40.0)
      this.imgAMCOrange.Visible = true;
    else if (num13 <= 55.0)
      this.imgAMCYellow.Visible = true;
    else if (num13 <= 70.0)
      this.imgAMCweakYellow.Visible = true;
    else if (num13 <= 95.0)
      this.imgAMCweakGreen.Visible = true;
    else
      this.imgAMCGreen.Visible = true;
    double num14 = (double) ((int) player.PlayingAttribute.ST * 5);
    this.imgSTGreen.Visible = false;
    this.imgSTweakGreen.Visible = false;
    this.imgSTOrange.Visible = false;
    this.imgSTweakYellow.Visible = false;
    this.imgSTYellow.Visible = false;
    if (num14 < 25.0)
    {
      this.imgSTGreen.Visible = false;
      this.imgSTweakGreen.Visible = false;
      this.imgSTOrange.Visible = false;
      this.imgSTweakYellow.Visible = false;
      this.imgSTYellow.Visible = false;
    }
    else if (num14 <= 40.0)
      this.imgSTOrange.Visible = true;
    else if (num14 <= 55.0)
      this.imgSTYellow.Visible = true;
    else if (num14 <= 70.0)
      this.imgSTweakYellow.Visible = true;
    else if (num14 <= 95.0)
      this.imgSTweakGreen.Visible = true;
    else
      this.imgSTGreen.Visible = true;
  }

  private void dgvRelations_CellContentClick(object sender, DataGridViewCellEventArgs e)
  {
    if (!(this.dgvRelations.Columns[e.ColumnIndex].Name == "clmChangeReference"))
      return;
    System.Type ObjectType;
    if (this.dgvRelations["clmReferenceType", e.RowIndex].Value.ToString() == "Club")
      ObjectType = typeof (Club);
    else if (this.dgvRelations["clmReferenceType", e.RowIndex].Value.ToString() == "Team")
      ObjectType = typeof (Team);
    else if (this.dgvRelations["clmReferenceType", e.RowIndex].Value.ToString() == "Person")
    {
      ObjectType = typeof (Person);
    }
    else
    {
      if (!(this.dgvRelations["clmReferenceType", e.RowIndex].Value.ToString() == "Nation"))
        return;
      ObjectType = typeof (Nation);
    }
    frmFindGenericObject findGenericObject = new frmFindGenericObject(ObjectType);
    if (findGenericObject.ShowDialog() != DialogResult.OK)
      return;
    this.dgvRelations["clmReferenceObject", e.RowIndex].Value = (object) findGenericObject.SelectedObject;
  }

  private void dgvContracts_CellContentClick(object sender, DataGridViewCellEventArgs e)
  {
    if (!(this.dgvContracts.Columns[e.ColumnIndex].Name == "clmContractTeam"))
      return;
    frmFindGenericObject findGenericObject = new frmFindGenericObject(typeof (Team));
    if (findGenericObject.ShowDialog() != DialogResult.OK)
      return;
    if (this.cPerson.CurrentTeam.MemoryAddress == ((GenericObject) this.dgvContracts["clmContractTeam", e.RowIndex].Value).MemoryAddress)
      this.cPerson.CurrentTeam = (Team) findGenericObject.SelectedObject;
    this.dgvContracts["clmContractTeam", e.RowIndex].Value = (object) findGenericObject.SelectedObject;
  }

  private void cmbPositionHighlight_SelectedIndexChanged(object sender, EventArgs e)
  {
    Player player = Player.FromPerson(this.cPerson);
    if (!player.PlayingAttribute.isGK)
    {
      if (this.cmbPositionHighlight.SelectedIndex == 1)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 2)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 3)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 4)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 5)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 6)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 7)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 8)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 9)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 11)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 12)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 13)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 14)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 15)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 16 /*0x10*/)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 17)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 18)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 19)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 20)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 21)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[8].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 22)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[8].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 24)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 25)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 26)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[8].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 27)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 28)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 29)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex == 30)
      {
        this.RefreshControls();
        this.dgvTechnical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvTechnical.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
        this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
        this.Clear_dgvSelection();
      }
      if (this.cmbPositionHighlight.SelectedIndex != 31 /*0x1F*/)
        return;
      this.RefreshControls();
      this.dgvTechnical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvTechnical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvTechnical.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvTechnical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvTechnical.Rows[13].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[12].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvPhysical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvPhysical.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvPhysical.Rows[2].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvPhysical.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvPhysical.Rows[5].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvPhysical.Rows[7].DefaultCellStyle.BackColor = Color.Crimson;
      this.Clear_dgvSelection();
    }
    else
    {
      if (!player.PlayingAttribute.isGK || this.cmbPositionHighlight.SelectedIndex != 0)
        return;
      this.RefreshControls();
      this.dgvTechnical.Rows[0].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvTechnical.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvTechnical.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvTechnical.Rows[9].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvTechnical.Rows[10].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[3].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[4].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[6].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvMental.Rows[11].DefaultCellStyle.BackColor = Color.Crimson;
      this.dgvPhysical.Rows[1].DefaultCellStyle.BackColor = Color.Crimson;
      this.Clear_dgvSelection();
    }
  }

  private void Clear_dgvSelection()
  {
    this.dgvTechnical.ClearSelection();
    this.dgvMental.ClearSelection();
    this.dgvPhysical.ClearSelection();
  }

  private void butRemoveBans_Click(object sender, EventArgs e)
  {
    if (this.cPerson.Type == PersonType.Player)
      Player.FromPerson(this.cPerson).removeBans();
    else
      PlayerStaff.FromPerson(this.cPerson).removeBans();
    this.RefreshControls();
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
    DataGridViewCellStyle gridViewCellStyle4 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle5 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle6 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle7 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle8 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle9 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle10 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle11 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle12 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle13 = new DataGridViewCellStyle();
    DataGridViewCellStyle gridViewCellStyle14 = new DataGridViewCellStyle();
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (frmPerson));
    this.dgvRelations = new DataGridView();
    this.clmType = new DataGridViewComboBoxColumn();
    this.clmReferenceObject = new DataGridViewTextBoxColumn();
    this.clmChangeReference = new DataGridViewButtonColumn();
    this.clmReferenceType = new DataGridViewTextBoxColumn();
    this.clmAmount = new DataGridViewTextBoxColumn();
    this.tabControl1 = new TabControl();
    this.tabProfile = new TabPage();
    this.groupBox4 = new GroupBox();
    this.tableLayoutPanel7 = new TableLayoutPanel();
    this.lblPlayerHappiness = new Label();
    this.flowLayoutPanel5 = new FlowLayoutPanel();
    this.numHappiness = new NumericUpDown();
    this.label30 = new Label();
    this.numHappinessMax = new NumericUpDown();
    this.lblTeamStatus = new Label();
    this.ddlTeamStatus = new ComboBox();
    this.lblSquadNumber = new Label();
    this.numSquadNumber = new NumericUpDown();
    this.groupBox3 = new GroupBox();
    this.tableLayoutPanel4 = new TableLayoutPanel();
    this.label19 = new Label();
    this.label20 = new Label();
    this.label21 = new Label();
    this.label29 = new Label();
    this.flowLayoutPanel1 = new FlowLayoutPanel();
    this.numCurentMatchFitness = new NumericUpDown();
    this.label17 = new Label();
    this.numMaxMatchFitness = new NumericUpDown();
    this.flowLayoutPanel9 = new FlowLayoutPanel();
    this.numCurrentJadeness = new NumericUpDown();
    this.label18 = new Label();
    this.numMaxJadeness = new NumericUpDown();
    this.flowLayoutPanel10 = new FlowLayoutPanel();
    this.numCurrentFitness = new NumericUpDown();
    this.label16 = new Label();
    this.numMaxFitness = new NumericUpDown();
    this.lblCondition = new Label();
    this.groupBox2 = new GroupBox();
    this.tableLayoutPanel6 = new TableLayoutPanel();
    this.label7 = new Label();
    this.label11 = new Label();
    this.label34 = new Label();
    this.flowLayoutPanel8 = new FlowLayoutPanel();
    this.numWorldRep = new NumericUpDown();
    this.label24 = new Label();
    this.numWordRepMax = new NumericUpDown();
    this.flowLayoutPanel6 = new FlowLayoutPanel();
    this.numCurrentRep = new NumericUpDown();
    this.label22 = new Label();
    this.numCurrentRepMax = new NumericUpDown();
    this.flowLayoutPanel7 = new FlowLayoutPanel();
    this.numHomeRep = new NumericUpDown();
    this.label23 = new Label();
    this.numHomeRepMax = new NumericUpDown();
    this.groupBox1 = new GroupBox();
    this.tableLayoutPanel5 = new TableLayoutPanel();
    this.numPA = new NumericUpDown();
    this.numCA = new NumericUpDown();
    this.label31 = new Label();
    this.label32 = new Label();
    this.tableLayoutPanel1 = new TableLayoutPanel();
    this.tblInformation = new TableLayoutPanel();
    this.flowLayoutPanel2 = new FlowLayoutPanel();
    this.numLeftFoot = new NumericUpDown();
    this.label12 = new Label();
    this.numRightFoot = new NumericUpDown();
    this.label8 = new Label();
    this.txtFirstName = new TextBox();
    this.label1 = new Label();
    this.label2 = new Label();
    this.txtPersonID = new TextBox();
    this.label9 = new Label();
    this.label5 = new Label();
    this.label6 = new Label();
    this.txtLastName = new TextBox();
    this.txtNickName = new TextBox();
    this.cmbNationality = new ComboBox();
    this.datBirthday = new DateTimePicker();
    this.label27 = new Label();
    this.label28 = new Label();
    this.label10 = new Label();
    this.flowLayoutPanel3 = new FlowLayoutPanel();
    this.numHeight = new NumericUpDown();
    this.label13 = new Label();
    this.flowLayoutPanel4 = new FlowLayoutPanel();
    this.numWeight = new NumericUpDown();
    this.label14 = new Label();
    this.cmbPositionHighlight = new ComboBox();
    this.label15 = new Label();
    this.dgvTechnical = new DataGridView();
    this.TecAbility = new DataGridViewTextBoxColumn();
    this.TecValue = new DataGridViewTextBoxColumn();
    this.dgvMental = new DataGridView();
    this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
    this.dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
    this.dgvPhysical = new DataGridView();
    this.dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
    this.dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
    this.dgvHidden = new DataGridView();
    this.dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
    this.dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
    this.tabPositions = new TabPage();
    this.tableLayoutPanel2 = new TableLayoutPanel();
    this.panel1 = new Panel();
    this.imgWBRweakGreen = new PictureBox();
    this.imgGKGreen = new PictureBox();
    this.imgSWGreen = new PictureBox();
    this.imgDRGreen = new PictureBox();
    this.imgDCGreen = new PictureBox();
    this.imgDLGreen = new PictureBox();
    this.imgWBRGreen = new PictureBox();
    this.imgDMGreen = new PictureBox();
    this.imgWBLGreen = new PictureBox();
    this.imgMRGreen = new PictureBox();
    this.imgMCGreen = new PictureBox();
    this.imgMLGreen = new PictureBox();
    this.imgAMRGreen = new PictureBox();
    this.imgGKweakGreen = new PictureBox();
    this.imgSWweakGreen = new PictureBox();
    this.imgDRweakGreen = new PictureBox();
    this.imgDCweakGreen = new PictureBox();
    this.imgDLweakGreen = new PictureBox();
    this.imgWMRweakGreen = new PictureBox();
    this.imgDMweakGreen = new PictureBox();
    this.imgWBLweakGreen = new PictureBox();
    this.imgMRweakGreen = new PictureBox();
    this.imgMCweakGreen = new PictureBox();
    this.imgMLweakGreen = new PictureBox();
    this.imgAMRweakGreen = new PictureBox();
    this.imgGKOrange = new PictureBox();
    this.imgSWOrange = new PictureBox();
    this.imgDROrange = new PictureBox();
    this.imgDCOrange = new PictureBox();
    this.imgDLOrange = new PictureBox();
    this.imgWBROrange = new PictureBox();
    this.imgDMOrange = new PictureBox();
    this.imgWBLOrange = new PictureBox();
    this.imgMROrange = new PictureBox();
    this.imgMCOrange = new PictureBox();
    this.imgMLOrange = new PictureBox();
    this.imgAMROrange = new PictureBox();
    this.imgGKYellow = new PictureBox();
    this.imgSWYellow = new PictureBox();
    this.imgDRYellow = new PictureBox();
    this.imgDCYellow = new PictureBox();
    this.imgDLYellow = new PictureBox();
    this.imgWBRYellow = new PictureBox();
    this.imgDMYellow = new PictureBox();
    this.imgWBLYellow = new PictureBox();
    this.imgMLYellow = new PictureBox();
    this.imgMCYellow = new PictureBox();
    this.imgMRYellow = new PictureBox();
    this.imgAMRYellow = new PictureBox();
    this.imgGKweakYellow = new PictureBox();
    this.imgSWweakYellow = new PictureBox();
    this.imgDRweakYellow = new PictureBox();
    this.imgDCweakYellow = new PictureBox();
    this.imgDLweakYellow = new PictureBox();
    this.imgWBRweakYellow = new PictureBox();
    this.imgDMweakYellow = new PictureBox();
    this.imgWBLweakYellow = new PictureBox();
    this.imgMLweakYellow = new PictureBox();
    this.imgMCweakYellow = new PictureBox();
    this.imgMRweakYellow = new PictureBox();
    this.imgAMRweakYellow = new PictureBox();
    this.imgAMLweakYellow = new PictureBox();
    this.imgAMCweakYellow = new PictureBox();
    this.imgAMLOrange = new PictureBox();
    this.imgAMCOrange = new PictureBox();
    this.imgSTweakGreen = new PictureBox();
    this.imgAMLweakGreen = new PictureBox();
    this.imgAMLYellow = new PictureBox();
    this.imgAMCYellow = new PictureBox();
    this.imgSTYellow = new PictureBox();
    this.imgSTGreen = new PictureBox();
    this.imgAMCGreen = new PictureBox();
    this.imgSTweakYellow = new PictureBox();
    this.imgAMCweakGreen = new PictureBox();
    this.imgAMLGreen = new PictureBox();
    this.imgSTOrange = new PictureBox();
    this.tableLayoutPanel3 = new TableLayoutPanel();
    this.numUDST = new NumericUpDown();
    this.numUDAMR = new NumericUpDown();
    this.numUDAMC = new NumericUpDown();
    this.numUDAML = new NumericUpDown();
    this.numUDMR = new NumericUpDown();
    this.numUDMC = new NumericUpDown();
    this.numUDML = new NumericUpDown();
    this.numUDDM = new NumericUpDown();
    this.numUDWBR = new NumericUpDown();
    this.numUDWBL = new NumericUpDown();
    this.numUDDR = new NumericUpDown();
    this.numUDDC = new NumericUpDown();
    this.numUDDL = new NumericUpDown();
    this.numUDSW = new NumericUpDown();
    this.label49 = new Label();
    this.label33 = new Label();
    this.label37 = new Label();
    this.label36 = new Label();
    this.label38 = new Label();
    this.label39 = new Label();
    this.label40 = new Label();
    this.label41 = new Label();
    this.label42 = new Label();
    this.label43 = new Label();
    this.label44 = new Label();
    this.label45 = new Label();
    this.label46 = new Label();
    this.label47 = new Label();
    this.label48 = new Label();
    this.numUDGK = new NumericUpDown();
    this.tabContracts = new TabPage();
    this.label25 = new Label();
    this.dgvContracts = new DataGridView();
    this.clmContractTeam = new DataGridViewTextBoxColumn();
    this.clmContractChangeTeam = new DataGridViewButtonColumn();
    this.clmContractWage = new DataGridViewTextBoxColumn();
    this.clmContractEndDate = new DataGridViewTextBoxColumn();
    this.tabRelations = new TabPage();
    this.label26 = new Label();
    this.lblPersonName = new Label();
    this.lblPersonID = new Label();
    this.label3 = new Label();
    this.label4 = new Label();
    this.btnSaveChanges = new Button();
    this.btnRefresh = new Button();
    this.btnHeal = new Button();
    this.btnDestroy = new Button();
    this.butRemoveBans = new Button();
    ((ISupportInitialize) this.dgvRelations).BeginInit();
    this.tabControl1.SuspendLayout();
    this.tabProfile.SuspendLayout();
    this.groupBox4.SuspendLayout();
    this.tableLayoutPanel7.SuspendLayout();
    this.flowLayoutPanel5.SuspendLayout();
    this.numHappiness.BeginInit();
    this.numHappinessMax.BeginInit();
    this.numSquadNumber.BeginInit();
    this.groupBox3.SuspendLayout();
    this.tableLayoutPanel4.SuspendLayout();
    this.flowLayoutPanel1.SuspendLayout();
    this.numCurentMatchFitness.BeginInit();
    this.numMaxMatchFitness.BeginInit();
    this.flowLayoutPanel9.SuspendLayout();
    this.numCurrentJadeness.BeginInit();
    this.numMaxJadeness.BeginInit();
    this.flowLayoutPanel10.SuspendLayout();
    this.numCurrentFitness.BeginInit();
    this.numMaxFitness.BeginInit();
    this.groupBox2.SuspendLayout();
    this.tableLayoutPanel6.SuspendLayout();
    this.flowLayoutPanel8.SuspendLayout();
    this.numWorldRep.BeginInit();
    this.numWordRepMax.BeginInit();
    this.flowLayoutPanel6.SuspendLayout();
    this.numCurrentRep.BeginInit();
    this.numCurrentRepMax.BeginInit();
    this.flowLayoutPanel7.SuspendLayout();
    this.numHomeRep.BeginInit();
    this.numHomeRepMax.BeginInit();
    this.groupBox1.SuspendLayout();
    this.tableLayoutPanel5.SuspendLayout();
    this.numPA.BeginInit();
    this.numCA.BeginInit();
    this.tableLayoutPanel1.SuspendLayout();
    this.tblInformation.SuspendLayout();
    this.flowLayoutPanel2.SuspendLayout();
    this.numLeftFoot.BeginInit();
    this.numRightFoot.BeginInit();
    this.flowLayoutPanel3.SuspendLayout();
    this.numHeight.BeginInit();
    this.flowLayoutPanel4.SuspendLayout();
    this.numWeight.BeginInit();
    ((ISupportInitialize) this.dgvTechnical).BeginInit();
    ((ISupportInitialize) this.dgvMental).BeginInit();
    ((ISupportInitialize) this.dgvPhysical).BeginInit();
    ((ISupportInitialize) this.dgvHidden).BeginInit();
    this.tabPositions.SuspendLayout();
    this.tableLayoutPanel2.SuspendLayout();
    this.panel1.SuspendLayout();
    ((ISupportInitialize) this.imgWBRweakGreen).BeginInit();
    ((ISupportInitialize) this.imgGKGreen).BeginInit();
    ((ISupportInitialize) this.imgSWGreen).BeginInit();
    ((ISupportInitialize) this.imgDRGreen).BeginInit();
    ((ISupportInitialize) this.imgDCGreen).BeginInit();
    ((ISupportInitialize) this.imgDLGreen).BeginInit();
    ((ISupportInitialize) this.imgWBRGreen).BeginInit();
    ((ISupportInitialize) this.imgDMGreen).BeginInit();
    ((ISupportInitialize) this.imgWBLGreen).BeginInit();
    ((ISupportInitialize) this.imgMRGreen).BeginInit();
    ((ISupportInitialize) this.imgMCGreen).BeginInit();
    ((ISupportInitialize) this.imgMLGreen).BeginInit();
    ((ISupportInitialize) this.imgAMRGreen).BeginInit();
    ((ISupportInitialize) this.imgGKweakGreen).BeginInit();
    ((ISupportInitialize) this.imgSWweakGreen).BeginInit();
    ((ISupportInitialize) this.imgDRweakGreen).BeginInit();
    ((ISupportInitialize) this.imgDCweakGreen).BeginInit();
    ((ISupportInitialize) this.imgDLweakGreen).BeginInit();
    ((ISupportInitialize) this.imgWMRweakGreen).BeginInit();
    ((ISupportInitialize) this.imgDMweakGreen).BeginInit();
    ((ISupportInitialize) this.imgWBLweakGreen).BeginInit();
    ((ISupportInitialize) this.imgMRweakGreen).BeginInit();
    ((ISupportInitialize) this.imgMCweakGreen).BeginInit();
    ((ISupportInitialize) this.imgMLweakGreen).BeginInit();
    ((ISupportInitialize) this.imgAMRweakGreen).BeginInit();
    ((ISupportInitialize) this.imgGKOrange).BeginInit();
    ((ISupportInitialize) this.imgSWOrange).BeginInit();
    ((ISupportInitialize) this.imgDROrange).BeginInit();
    ((ISupportInitialize) this.imgDCOrange).BeginInit();
    ((ISupportInitialize) this.imgDLOrange).BeginInit();
    ((ISupportInitialize) this.imgWBROrange).BeginInit();
    ((ISupportInitialize) this.imgDMOrange).BeginInit();
    ((ISupportInitialize) this.imgWBLOrange).BeginInit();
    ((ISupportInitialize) this.imgMROrange).BeginInit();
    ((ISupportInitialize) this.imgMCOrange).BeginInit();
    ((ISupportInitialize) this.imgMLOrange).BeginInit();
    ((ISupportInitialize) this.imgAMROrange).BeginInit();
    ((ISupportInitialize) this.imgGKYellow).BeginInit();
    ((ISupportInitialize) this.imgSWYellow).BeginInit();
    ((ISupportInitialize) this.imgDRYellow).BeginInit();
    ((ISupportInitialize) this.imgDCYellow).BeginInit();
    ((ISupportInitialize) this.imgDLYellow).BeginInit();
    ((ISupportInitialize) this.imgWBRYellow).BeginInit();
    ((ISupportInitialize) this.imgDMYellow).BeginInit();
    ((ISupportInitialize) this.imgWBLYellow).BeginInit();
    ((ISupportInitialize) this.imgMLYellow).BeginInit();
    ((ISupportInitialize) this.imgMCYellow).BeginInit();
    ((ISupportInitialize) this.imgMRYellow).BeginInit();
    ((ISupportInitialize) this.imgAMRYellow).BeginInit();
    ((ISupportInitialize) this.imgGKweakYellow).BeginInit();
    ((ISupportInitialize) this.imgSWweakYellow).BeginInit();
    ((ISupportInitialize) this.imgDRweakYellow).BeginInit();
    ((ISupportInitialize) this.imgDCweakYellow).BeginInit();
    ((ISupportInitialize) this.imgDLweakYellow).BeginInit();
    ((ISupportInitialize) this.imgWBRweakYellow).BeginInit();
    ((ISupportInitialize) this.imgDMweakYellow).BeginInit();
    ((ISupportInitialize) this.imgWBLweakYellow).BeginInit();
    ((ISupportInitialize) this.imgMLweakYellow).BeginInit();
    ((ISupportInitialize) this.imgMCweakYellow).BeginInit();
    ((ISupportInitialize) this.imgMRweakYellow).BeginInit();
    ((ISupportInitialize) this.imgAMRweakYellow).BeginInit();
    ((ISupportInitialize) this.imgAMLweakYellow).BeginInit();
    ((ISupportInitialize) this.imgAMCweakYellow).BeginInit();
    ((ISupportInitialize) this.imgAMLOrange).BeginInit();
    ((ISupportInitialize) this.imgAMCOrange).BeginInit();
    ((ISupportInitialize) this.imgSTweakGreen).BeginInit();
    ((ISupportInitialize) this.imgAMLweakGreen).BeginInit();
    ((ISupportInitialize) this.imgAMLYellow).BeginInit();
    ((ISupportInitialize) this.imgAMCYellow).BeginInit();
    ((ISupportInitialize) this.imgSTYellow).BeginInit();
    ((ISupportInitialize) this.imgSTGreen).BeginInit();
    ((ISupportInitialize) this.imgAMCGreen).BeginInit();
    ((ISupportInitialize) this.imgSTweakYellow).BeginInit();
    ((ISupportInitialize) this.imgAMCweakGreen).BeginInit();
    ((ISupportInitialize) this.imgAMLGreen).BeginInit();
    ((ISupportInitialize) this.imgSTOrange).BeginInit();
    this.tableLayoutPanel3.SuspendLayout();
    this.numUDST.BeginInit();
    this.numUDAMR.BeginInit();
    this.numUDAMC.BeginInit();
    this.numUDAML.BeginInit();
    this.numUDMR.BeginInit();
    this.numUDMC.BeginInit();
    this.numUDML.BeginInit();
    this.numUDDM.BeginInit();
    this.numUDWBR.BeginInit();
    this.numUDWBL.BeginInit();
    this.numUDDR.BeginInit();
    this.numUDDC.BeginInit();
    this.numUDDL.BeginInit();
    this.numUDSW.BeginInit();
    this.numUDGK.BeginInit();
    this.tabContracts.SuspendLayout();
    ((ISupportInitialize) this.dgvContracts).BeginInit();
    this.tabRelations.SuspendLayout();
    this.SuspendLayout();
    this.dgvRelations.AllowUserToAddRows = false;
    this.dgvRelations.AllowUserToDeleteRows = false;
    this.dgvRelations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.dgvRelations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvRelations.Columns.AddRange((DataGridViewColumn) this.clmType, (DataGridViewColumn) this.clmReferenceObject, (DataGridViewColumn) this.clmChangeReference, (DataGridViewColumn) this.clmReferenceType, (DataGridViewColumn) this.clmAmount);
    gridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
    gridViewCellStyle1.BackColor = SystemColors.Window;
    gridViewCellStyle1.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 161);
    gridViewCellStyle1.ForeColor = Color.Black;
    gridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
    gridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
    gridViewCellStyle1.WrapMode = DataGridViewTriState.False;
    this.dgvRelations.DefaultCellStyle = gridViewCellStyle1;
    this.dgvRelations.Location = new Point(6, 19);
    this.dgvRelations.Name = "dgvRelations";
    this.dgvRelations.RowHeadersVisible = false;
    this.dgvRelations.Size = new Size(1020, 515);
    this.dgvRelations.TabIndex = 0;
    this.dgvRelations.CellContentClick += new DataGridViewCellEventHandler(this.dgvRelations_CellContentClick);
    this.clmType.DataPropertyName = "FullType";
    this.clmType.HeaderText = "Type";
    this.clmType.Name = "clmType";
    this.clmType.Width = 150;
    this.clmReferenceObject.DataPropertyName = "ReferenceObject";
    this.clmReferenceObject.HeaderText = "Reference";
    this.clmReferenceObject.Name = "clmReferenceObject";
    this.clmReferenceObject.ReadOnly = true;
    this.clmReferenceObject.Resizable = DataGridViewTriState.True;
    this.clmReferenceObject.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.clmReferenceObject.Width = 200;
    this.clmChangeReference.HeaderText = "";
    this.clmChangeReference.Name = "clmChangeReference";
    this.clmChangeReference.Resizable = DataGridViewTriState.True;
    this.clmChangeReference.SortMode = DataGridViewColumnSortMode.Automatic;
    this.clmChangeReference.Text = "...";
    this.clmChangeReference.UseColumnTextForButtonValue = true;
    this.clmChangeReference.Width = 24;
    this.clmReferenceType.DataPropertyName = "ReferenceType";
    this.clmReferenceType.HeaderText = "Reference Type";
    this.clmReferenceType.Name = "clmReferenceType";
    this.clmReferenceType.ReadOnly = true;
    this.clmReferenceType.Width = 120;
    this.clmAmount.DataPropertyName = "Amount";
    this.clmAmount.HeaderText = "Amount";
    this.clmAmount.Name = "clmAmount";
    this.clmAmount.Resizable = DataGridViewTriState.True;
    this.clmAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.tabControl1.Controls.Add((Control) this.tabProfile);
    this.tabControl1.Controls.Add((Control) this.tabPositions);
    this.tabControl1.Controls.Add((Control) this.tabContracts);
    this.tabControl1.Controls.Add((Control) this.tabRelations);
    this.tabControl1.Location = new Point(12, 82);
    this.tabControl1.Name = "tabControl1";
    this.tabControl1.SelectedIndex = 0;
    this.tabControl1.Size = new Size(1040, 566);
    this.tabControl1.SizeMode = TabSizeMode.Fixed;
    this.tabControl1.TabIndex = 0;
    this.tabProfile.BackColor = Color.White;
    this.tabProfile.Controls.Add((Control) this.groupBox4);
    this.tabProfile.Controls.Add((Control) this.groupBox3);
    this.tabProfile.Controls.Add((Control) this.groupBox2);
    this.tabProfile.Controls.Add((Control) this.groupBox1);
    this.tabProfile.Controls.Add((Control) this.tableLayoutPanel1);
    this.tabProfile.ForeColor = Color.Black;
    this.tabProfile.Location = new Point(4, 22);
    this.tabProfile.Name = "tabProfile";
    this.tabProfile.Padding = new Padding(3);
    this.tabProfile.Size = new Size(1032, 540);
    this.tabProfile.TabIndex = 0;
    this.tabProfile.Text = "Profile";
    this.tabProfile.UseVisualStyleBackColor = true;
    this.groupBox4.Controls.Add((Control) this.tableLayoutPanel7);
    this.groupBox4.Location = new Point(517, 339);
    this.groupBox4.Name = "groupBox4";
    this.groupBox4.Size = new Size((int) byte.MaxValue, 115);
    this.groupBox4.TabIndex = 6;
    this.groupBox4.TabStop = false;
    this.groupBox4.Text = "Transfer Details";
    this.tableLayoutPanel7.ColumnCount = 2;
    this.tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47.05882f));
    this.tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52.94118f));
    this.tableLayoutPanel7.Controls.Add((Control) this.lblPlayerHappiness, 0, 1);
    this.tableLayoutPanel7.Controls.Add((Control) this.flowLayoutPanel5, 1, 1);
    this.tableLayoutPanel7.Controls.Add((Control) this.lblTeamStatus, 0, 0);
    this.tableLayoutPanel7.Controls.Add((Control) this.ddlTeamStatus, 1, 0);
    this.tableLayoutPanel7.Controls.Add((Control) this.lblSquadNumber, 0, 2);
    this.tableLayoutPanel7.Controls.Add((Control) this.numSquadNumber, 1, 2);
    this.tableLayoutPanel7.Location = new Point(6, 16 /*0x10*/);
    this.tableLayoutPanel7.Name = "tableLayoutPanel7";
    this.tableLayoutPanel7.RowCount = 4;
    this.tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
    this.tableLayoutPanel7.Size = new Size(238, 93);
    this.tableLayoutPanel7.TabIndex = 0;
    this.lblPlayerHappiness.Anchor = AnchorStyles.Left;
    this.lblPlayerHappiness.AutoSize = true;
    this.lblPlayerHappiness.Location = new Point(3, 29);
    this.lblPlayerHappiness.Name = "lblPlayerHappiness";
    this.lblPlayerHappiness.Size = new Size(56, 13);
    this.lblPlayerHappiness.TabIndex = 35;
    this.lblPlayerHappiness.Text = "Happiness";
    this.flowLayoutPanel5.Anchor = AnchorStyles.Left | AnchorStyles.Right;
    this.flowLayoutPanel5.Controls.Add((Control) this.numHappiness);
    this.flowLayoutPanel5.Controls.Add((Control) this.label30);
    this.flowLayoutPanel5.Controls.Add((Control) this.numHappinessMax);
    this.flowLayoutPanel5.Location = new Point(111, 24);
    this.flowLayoutPanel5.Margin = new Padding(0);
    this.flowLayoutPanel5.Name = "flowLayoutPanel5";
    this.flowLayoutPanel5.Size = new Size((int) sbyte.MaxValue, 24);
    this.flowLayoutPanel5.TabIndex = 36;
    this.numHappiness.Location = new Point(3, 3);
    this.numHappiness.Minimum = new Decimal(new int[4]
    {
      100,
      0,
      0,
      int.MinValue
    });
    this.numHappiness.Name = "numHappiness";
    this.numHappiness.Size = new Size(52, 21);
    this.numHappiness.TabIndex = 30;
    this.numHappiness.Value = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.label30.Anchor = AnchorStyles.Left;
    this.label30.AutoSize = true;
    this.label30.Location = new Point(58, 7);
    this.label30.Margin = new Padding(0);
    this.label30.Name = "label30";
    this.label30.Size = new Size(11, 13);
    this.label30.TabIndex = 31 /*0x1F*/;
    this.label30.Text = "/";
    this.numHappinessMax.Enabled = false;
    this.numHappinessMax.Location = new Point(72, 3);
    this.numHappinessMax.Minimum = new Decimal(new int[4]
    {
      100,
      0,
      0,
      0
    });
    this.numHappinessMax.Name = "numHappinessMax";
    this.numHappinessMax.Size = new Size(52, 21);
    this.numHappinessMax.TabIndex = 32 /*0x20*/;
    this.numHappinessMax.Value = new Decimal(new int[4]
    {
      100,
      0,
      0,
      0
    });
    this.lblTeamStatus.Anchor = AnchorStyles.Left;
    this.lblTeamStatus.AutoSize = true;
    this.lblTeamStatus.Location = new Point(3, 5);
    this.lblTeamStatus.Name = "lblTeamStatus";
    this.lblTeamStatus.Size = new Size(67, 13);
    this.lblTeamStatus.TabIndex = 37;
    this.lblTeamStatus.Text = "Team Status";
    this.ddlTeamStatus.Anchor = AnchorStyles.Left;
    this.ddlTeamStatus.DropDownStyle = ComboBoxStyle.DropDownList;
    this.ddlTeamStatus.FormattingEnabled = true;
    this.ddlTeamStatus.Location = new Point(114, 3);
    this.ddlTeamStatus.Name = "ddlTeamStatus";
    this.ddlTeamStatus.Size = new Size(121, 21);
    this.ddlTeamStatus.TabIndex = 38;
    this.lblSquadNumber.Anchor = AnchorStyles.Left;
    this.lblSquadNumber.AutoSize = true;
    this.lblSquadNumber.Location = new Point(3, 53);
    this.lblSquadNumber.Name = "lblSquadNumber";
    this.lblSquadNumber.Size = new Size(77, 13);
    this.lblSquadNumber.TabIndex = 39;
    this.lblSquadNumber.Text = "Squad Number";
    this.numSquadNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.numSquadNumber.Location = new Point(183, 51);
    this.numSquadNumber.Maximum = new Decimal(new int[4]
    {
      99,
      0,
      0,
      0
    });
    this.numSquadNumber.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      int.MinValue
    });
    this.numSquadNumber.Name = "numSquadNumber";
    this.numSquadNumber.Size = new Size(52, 21);
    this.numSquadNumber.TabIndex = 40;
    this.numSquadNumber.Value = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.groupBox3.Controls.Add((Control) this.tableLayoutPanel4);
    this.groupBox3.Location = new Point(3, 454);
    this.groupBox3.Name = "groupBox3";
    this.groupBox3.Size = new Size(1026, 80 /*0x50*/);
    this.groupBox3.TabIndex = 5;
    this.groupBox3.TabStop = false;
    this.groupBox3.Text = "Details";
    this.tableLayoutPanel4.ColumnCount = 11;
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112f));
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128f));
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20f));
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118f));
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 129f));
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10f));
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124f));
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128f));
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10f));
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160f));
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92f));
    this.tableLayoutPanel4.Controls.Add((Control) this.label19, 0, 0);
    this.tableLayoutPanel4.Controls.Add((Control) this.label20, 3, 0);
    this.tableLayoutPanel4.Controls.Add((Control) this.label21, 6, 0);
    this.tableLayoutPanel4.Controls.Add((Control) this.label29, 9, 0);
    this.tableLayoutPanel4.Controls.Add((Control) this.flowLayoutPanel1, 1, 0);
    this.tableLayoutPanel4.Controls.Add((Control) this.flowLayoutPanel9, 4, 0);
    this.tableLayoutPanel4.Controls.Add((Control) this.flowLayoutPanel10, 7, 0);
    this.tableLayoutPanel4.Controls.Add((Control) this.lblCondition, 10, 0);
    this.tableLayoutPanel4.Location = new Point(3, 16 /*0x10*/);
    this.tableLayoutPanel4.Name = "tableLayoutPanel4";
    this.tableLayoutPanel4.RowCount = 3;
    this.tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 10f));
    this.tableLayoutPanel4.Size = new Size(1021, 58);
    this.tableLayoutPanel4.TabIndex = 0;
    this.label19.Anchor = AnchorStyles.Left;
    this.label19.AutoSize = true;
    this.label19.Location = new Point(3, 5);
    this.label19.Name = "label19";
    this.label19.Size = new Size(79, 13);
    this.label19.TabIndex = 38;
    this.label19.Text = "Match Exercise";
    this.label20.Anchor = AnchorStyles.Left;
    this.label20.AutoSize = true;
    this.label20.Location = new Point(263, 5);
    this.label20.Name = "label20";
    this.label20.Size = new Size(58, 13);
    this.label20.TabIndex = 39;
    this.label20.Text = "Jadedness";
    this.label21.Anchor = AnchorStyles.Left;
    this.label21.AutoSize = true;
    this.label21.Location = new Point(520, 5);
    this.label21.Name = "label21";
    this.label21.Size = new Size(41, 13);
    this.label21.TabIndex = 40;
    this.label21.Text = "Fitness";
    this.label29.Anchor = AnchorStyles.Left;
    this.label29.AutoSize = true;
    this.label29.Location = new Point(782, 5);
    this.label29.Name = "label29";
    this.label29.Size = new Size(52, 13);
    this.label29.TabIndex = 41;
    this.label29.Text = "Condition";
    this.flowLayoutPanel1.Controls.Add((Control) this.numCurentMatchFitness);
    this.flowLayoutPanel1.Controls.Add((Control) this.label17);
    this.flowLayoutPanel1.Controls.Add((Control) this.numMaxMatchFitness);
    this.flowLayoutPanel1.Location = new Point(112 /*0x70*/, 0);
    this.flowLayoutPanel1.Margin = new Padding(0);
    this.flowLayoutPanel1.Name = "flowLayoutPanel1";
    this.flowLayoutPanel1.Size = new Size(128 /*0x80*/, 24);
    this.flowLayoutPanel1.TabIndex = 42;
    this.numCurentMatchFitness.Location = new Point(3, 3);
    this.numCurentMatchFitness.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numCurentMatchFitness.Name = "numCurentMatchFitness";
    this.numCurentMatchFitness.Size = new Size(52, 21);
    this.numCurentMatchFitness.TabIndex = 28;
    this.label17.Anchor = AnchorStyles.Left;
    this.label17.AutoSize = true;
    this.label17.Location = new Point(58, 7);
    this.label17.Margin = new Padding(0);
    this.label17.Name = "label17";
    this.label17.Size = new Size(11, 13);
    this.label17.TabIndex = 27;
    this.label17.Text = "/";
    this.numMaxMatchFitness.Enabled = false;
    this.numMaxMatchFitness.Location = new Point(72, 3);
    this.numMaxMatchFitness.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numMaxMatchFitness.Minimum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numMaxMatchFitness.Name = "numMaxMatchFitness";
    this.numMaxMatchFitness.Size = new Size(52, 21);
    this.numMaxMatchFitness.TabIndex = 29;
    this.numMaxMatchFitness.Value = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.flowLayoutPanel9.Controls.Add((Control) this.numCurrentJadeness);
    this.flowLayoutPanel9.Controls.Add((Control) this.label18);
    this.flowLayoutPanel9.Controls.Add((Control) this.numMaxJadeness);
    this.flowLayoutPanel9.Location = new Point(378, 0);
    this.flowLayoutPanel9.Margin = new Padding(0);
    this.flowLayoutPanel9.Name = "flowLayoutPanel9";
    this.flowLayoutPanel9.Size = new Size(129, 24);
    this.flowLayoutPanel9.TabIndex = 43;
    this.numCurrentJadeness.Location = new Point(3, 3);
    this.numCurrentJadeness.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numCurrentJadeness.Minimum = new Decimal(new int[4]
    {
      500,
      0,
      0,
      int.MinValue
    });
    this.numCurrentJadeness.Name = "numCurrentJadeness";
    this.numCurrentJadeness.Size = new Size(52, 21);
    this.numCurrentJadeness.TabIndex = 28;
    this.label18.Anchor = AnchorStyles.Left;
    this.label18.AutoSize = true;
    this.label18.Location = new Point(58, 7);
    this.label18.Margin = new Padding(0);
    this.label18.Name = "label18";
    this.label18.Size = new Size(11, 13);
    this.label18.TabIndex = 27;
    this.label18.Text = "/";
    this.numMaxJadeness.Enabled = false;
    this.numMaxJadeness.Location = new Point(72, 3);
    this.numMaxJadeness.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numMaxJadeness.Minimum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numMaxJadeness.Name = "numMaxJadeness";
    this.numMaxJadeness.Size = new Size(52, 21);
    this.numMaxJadeness.TabIndex = 29;
    this.numMaxJadeness.Value = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.flowLayoutPanel10.Controls.Add((Control) this.numCurrentFitness);
    this.flowLayoutPanel10.Controls.Add((Control) this.label16);
    this.flowLayoutPanel10.Controls.Add((Control) this.numMaxFitness);
    this.flowLayoutPanel10.Location = new Point(641, 0);
    this.flowLayoutPanel10.Margin = new Padding(0);
    this.flowLayoutPanel10.Name = "flowLayoutPanel10";
    this.flowLayoutPanel10.Size = new Size(128 /*0x80*/, 24);
    this.flowLayoutPanel10.TabIndex = 44;
    this.numCurrentFitness.Location = new Point(3, 3);
    this.numCurrentFitness.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numCurrentFitness.Name = "numCurrentFitness";
    this.numCurrentFitness.Size = new Size(52, 21);
    this.numCurrentFitness.TabIndex = 28;
    this.label16.Anchor = AnchorStyles.Left;
    this.label16.AutoSize = true;
    this.label16.Location = new Point(58, 7);
    this.label16.Margin = new Padding(0);
    this.label16.Name = "label16";
    this.label16.Size = new Size(11, 13);
    this.label16.TabIndex = 27;
    this.label16.Text = "/";
    this.numMaxFitness.Enabled = false;
    this.numMaxFitness.Location = new Point(72, 3);
    this.numMaxFitness.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numMaxFitness.Minimum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numMaxFitness.Name = "numMaxFitness";
    this.numMaxFitness.Size = new Size(52, 21);
    this.numMaxFitness.TabIndex = 29;
    this.numMaxFitness.Value = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.lblCondition.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    this.lblCondition.AutoSize = true;
    this.lblCondition.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 161);
    this.lblCondition.Location = new Point(942, 0);
    this.lblCondition.Name = "lblCondition";
    this.lblCondition.Size = new Size(86, 24);
    this.lblCondition.TabIndex = 45;
    this.lblCondition.Text = "Condition";
    this.lblCondition.TextAlign = ContentAlignment.MiddleLeft;
    this.groupBox2.Controls.Add((Control) this.tableLayoutPanel6);
    this.groupBox2.Location = new Point(261, 339);
    this.groupBox2.Name = "groupBox2";
    this.groupBox2.Size = new Size(253, 115);
    this.groupBox2.TabIndex = 4;
    this.groupBox2.TabStop = false;
    this.groupBox2.Text = "Reputation";
    this.tableLayoutPanel6.ColumnCount = 2;
    this.tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47.71784f));
    this.tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52.28216f));
    this.tableLayoutPanel6.Controls.Add((Control) this.label7, 0, 0);
    this.tableLayoutPanel6.Controls.Add((Control) this.label11, 0, 1);
    this.tableLayoutPanel6.Controls.Add((Control) this.label34, 0, 2);
    this.tableLayoutPanel6.Controls.Add((Control) this.flowLayoutPanel8, 1, 2);
    this.tableLayoutPanel6.Controls.Add((Control) this.flowLayoutPanel6, 1, 1);
    this.tableLayoutPanel6.Controls.Add((Control) this.flowLayoutPanel7, 1, 0);
    this.tableLayoutPanel6.Location = new Point(6, 16 /*0x10*/);
    this.tableLayoutPanel6.Name = "tableLayoutPanel6";
    this.tableLayoutPanel6.RowCount = 4;
    this.tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel6.Size = new Size(241, 93);
    this.tableLayoutPanel6.TabIndex = 0;
    this.label7.Anchor = AnchorStyles.Left;
    this.label7.AutoSize = true;
    this.label7.Location = new Point(3, 5);
    this.label7.Name = "label7";
    this.label7.Size = new Size(34, 13);
    this.label7.TabIndex = 39;
    this.label7.Text = "Home";
    this.label11.Anchor = AnchorStyles.Left;
    this.label11.AutoSize = true;
    this.label11.Location = new Point(3, 29);
    this.label11.Name = "label11";
    this.label11.Size = new Size(44, 13);
    this.label11.TabIndex = 40;
    this.label11.Text = "Current";
    this.label34.Anchor = AnchorStyles.Left;
    this.label34.AutoSize = true;
    this.label34.Location = new Point(3, 53);
    this.label34.Name = "label34";
    this.label34.Size = new Size(35, 13);
    this.label34.TabIndex = 41;
    this.label34.Text = "World";
    this.flowLayoutPanel8.Controls.Add((Control) this.numWorldRep);
    this.flowLayoutPanel8.Controls.Add((Control) this.label24);
    this.flowLayoutPanel8.Controls.Add((Control) this.numWordRepMax);
    this.flowLayoutPanel8.Location = new Point(114, 48 /*0x30*/);
    this.flowLayoutPanel8.Margin = new Padding(0);
    this.flowLayoutPanel8.Name = "flowLayoutPanel8";
    this.flowLayoutPanel8.Size = new Size((int) sbyte.MaxValue, 24);
    this.flowLayoutPanel8.TabIndex = 35;
    this.numWorldRep.Location = new Point(3, 3);
    this.numWorldRep.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numWorldRep.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numWorldRep.Name = "numWorldRep";
    this.numWorldRep.Size = new Size(52, 21);
    this.numWorldRep.TabIndex = 31 /*0x1F*/;
    this.numWorldRep.Value = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.label24.Anchor = AnchorStyles.Left;
    this.label24.AutoSize = true;
    this.label24.Location = new Point(58, 7);
    this.label24.Margin = new Padding(0);
    this.label24.Name = "label24";
    this.label24.Size = new Size(11, 13);
    this.label24.TabIndex = 32 /*0x20*/;
    this.label24.Text = "/";
    this.numWordRepMax.Enabled = false;
    this.numWordRepMax.Location = new Point(72, 3);
    this.numWordRepMax.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numWordRepMax.Minimum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numWordRepMax.Name = "numWordRepMax";
    this.numWordRepMax.Size = new Size(52, 21);
    this.numWordRepMax.TabIndex = 33;
    this.numWordRepMax.Value = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.flowLayoutPanel6.Controls.Add((Control) this.numCurrentRep);
    this.flowLayoutPanel6.Controls.Add((Control) this.label22);
    this.flowLayoutPanel6.Controls.Add((Control) this.numCurrentRepMax);
    this.flowLayoutPanel6.Location = new Point(114, 24);
    this.flowLayoutPanel6.Margin = new Padding(0);
    this.flowLayoutPanel6.Name = "flowLayoutPanel6";
    this.flowLayoutPanel6.Size = new Size((int) sbyte.MaxValue, 24);
    this.flowLayoutPanel6.TabIndex = 33;
    this.numCurrentRep.Location = new Point(3, 3);
    this.numCurrentRep.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numCurrentRep.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numCurrentRep.Name = "numCurrentRep";
    this.numCurrentRep.Size = new Size(52, 21);
    this.numCurrentRep.TabIndex = 29;
    this.numCurrentRep.Value = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.label22.Anchor = AnchorStyles.Left;
    this.label22.AutoSize = true;
    this.label22.Location = new Point(58, 7);
    this.label22.Margin = new Padding(0);
    this.label22.Name = "label22";
    this.label22.Size = new Size(11, 13);
    this.label22.TabIndex = 30;
    this.label22.Text = "/";
    this.numCurrentRepMax.Enabled = false;
    this.numCurrentRepMax.Location = new Point(72, 3);
    this.numCurrentRepMax.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numCurrentRepMax.Minimum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numCurrentRepMax.Name = "numCurrentRepMax";
    this.numCurrentRepMax.Size = new Size(52, 21);
    this.numCurrentRepMax.TabIndex = 31 /*0x1F*/;
    this.numCurrentRepMax.Value = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.flowLayoutPanel7.Controls.Add((Control) this.numHomeRep);
    this.flowLayoutPanel7.Controls.Add((Control) this.label23);
    this.flowLayoutPanel7.Controls.Add((Control) this.numHomeRepMax);
    this.flowLayoutPanel7.Location = new Point(114, 0);
    this.flowLayoutPanel7.Margin = new Padding(0);
    this.flowLayoutPanel7.Name = "flowLayoutPanel7";
    this.flowLayoutPanel7.Size = new Size((int) sbyte.MaxValue, 24);
    this.flowLayoutPanel7.TabIndex = 34;
    this.numHomeRep.Location = new Point(3, 3);
    this.numHomeRep.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numHomeRep.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numHomeRep.Name = "numHomeRep";
    this.numHomeRep.Size = new Size(52, 21);
    this.numHomeRep.TabIndex = 30;
    this.numHomeRep.Value = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.label23.Anchor = AnchorStyles.Left;
    this.label23.AutoSize = true;
    this.label23.Location = new Point(58, 7);
    this.label23.Margin = new Padding(0);
    this.label23.Name = "label23";
    this.label23.Size = new Size(11, 13);
    this.label23.TabIndex = 31 /*0x1F*/;
    this.label23.Text = "/";
    this.numHomeRepMax.Enabled = false;
    this.numHomeRepMax.Location = new Point(72, 3);
    this.numHomeRepMax.Maximum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numHomeRepMax.Minimum = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.numHomeRepMax.Name = "numHomeRepMax";
    this.numHomeRepMax.Size = new Size(52, 21);
    this.numHomeRepMax.TabIndex = 32 /*0x20*/;
    this.numHomeRepMax.Value = new Decimal(new int[4]
    {
      10000,
      0,
      0,
      0
    });
    this.groupBox1.Controls.Add((Control) this.tableLayoutPanel5);
    this.groupBox1.Location = new Point(3, 339);
    this.groupBox1.Name = "groupBox1";
    this.groupBox1.Size = new Size((int) byte.MaxValue, 115);
    this.groupBox1.TabIndex = 3;
    this.groupBox1.TabStop = false;
    this.groupBox1.Text = "Ability";
    this.tableLayoutPanel5.ColumnCount = 2;
    this.tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37.81512f));
    this.tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62.18488f));
    this.tableLayoutPanel5.Controls.Add((Control) this.numPA, 1, 1);
    this.tableLayoutPanel5.Controls.Add((Control) this.numCA, 1, 0);
    this.tableLayoutPanel5.Controls.Add((Control) this.label31, 0, 0);
    this.tableLayoutPanel5.Controls.Add((Control) this.label32, 0, 1);
    this.tableLayoutPanel5.Location = new Point(6, 16 /*0x10*/);
    this.tableLayoutPanel5.Name = "tableLayoutPanel5";
    this.tableLayoutPanel5.RowCount = 3;
    this.tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
    this.tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
    this.tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
    this.tableLayoutPanel5.Size = new Size(238, 93);
    this.tableLayoutPanel5.TabIndex = 0;
    this.numPA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.numPA.Location = new Point(170, 27);
    this.numPA.Maximum = new Decimal(new int[4]
    {
      200,
      0,
      0,
      0
    });
    this.numPA.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numPA.Name = "numPA";
    this.numPA.Size = new Size(65, 21);
    this.numPA.TabIndex = 26;
    this.numPA.Value = new Decimal(new int[4]{ 1, 0, 0, 0 });
    this.numCA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.numCA.Location = new Point(170, 3);
    this.numCA.Maximum = new Decimal(new int[4]
    {
      200,
      0,
      0,
      0
    });
    this.numCA.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numCA.Name = "numCA";
    this.numCA.Size = new Size(65, 21);
    this.numCA.TabIndex = 25;
    this.numCA.Value = new Decimal(new int[4]{ 1, 0, 0, 0 });
    this.label31.Anchor = AnchorStyles.Left;
    this.label31.AutoSize = true;
    this.label31.Location = new Point(3, 5);
    this.label31.Name = "label31";
    this.label31.Size = new Size(76, 13);
    this.label31.TabIndex = 35;
    this.label31.Text = "Current Ability";
    this.label32.Anchor = AnchorStyles.Left;
    this.label32.AutoSize = true;
    this.label32.Location = new Point(3, 29);
    this.label32.Name = "label32";
    this.label32.Size = new Size(81, 13);
    this.label32.TabIndex = 37;
    this.label32.Text = "Potential Ability";
    this.tableLayoutPanel1.ColumnCount = 4;
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
    this.tableLayoutPanel1.Controls.Add((Control) this.tblInformation, 0, 0);
    this.tableLayoutPanel1.Controls.Add((Control) this.dgvTechnical, 1, 0);
    this.tableLayoutPanel1.Controls.Add((Control) this.dgvMental, 2, 0);
    this.tableLayoutPanel1.Controls.Add((Control) this.dgvPhysical, 3, 0);
    this.tableLayoutPanel1.Controls.Add((Control) this.dgvHidden, 3, 1);
    this.tableLayoutPanel1.Dock = DockStyle.Top;
    this.tableLayoutPanel1.Location = new Point(3, 3);
    this.tableLayoutPanel1.Name = "tableLayoutPanel1";
    this.tableLayoutPanel1.RowCount = 2;
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 189f));
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 205f));
    this.tableLayoutPanel1.Size = new Size(1026, 330);
    this.tableLayoutPanel1.TabIndex = 1;
    this.tblInformation.ColumnCount = 2;
    this.tblInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 81f));
    this.tblInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tblInformation.Controls.Add((Control) this.flowLayoutPanel2, 1, 9);
    this.tblInformation.Controls.Add((Control) this.label8, 0, 3);
    this.tblInformation.Controls.Add((Control) this.txtFirstName, 1, 2);
    this.tblInformation.Controls.Add((Control) this.label1, 0, 1);
    this.tblInformation.Controls.Add((Control) this.label2, 0, 2);
    this.tblInformation.Controls.Add((Control) this.txtPersonID, 1, 1);
    this.tblInformation.Controls.Add((Control) this.label9, 0, 4);
    this.tblInformation.Controls.Add((Control) this.label5, 0, 5);
    this.tblInformation.Controls.Add((Control) this.label6, 0, 6);
    this.tblInformation.Controls.Add((Control) this.txtLastName, 1, 3);
    this.tblInformation.Controls.Add((Control) this.txtNickName, 1, 4);
    this.tblInformation.Controls.Add((Control) this.cmbNationality, 1, 6);
    this.tblInformation.Controls.Add((Control) this.datBirthday, 1, 5);
    this.tblInformation.Controls.Add((Control) this.label27, 0, 7);
    this.tblInformation.Controls.Add((Control) this.label28, 0, 8);
    this.tblInformation.Controls.Add((Control) this.label10, 0, 9);
    this.tblInformation.Controls.Add((Control) this.flowLayoutPanel3, 1, 7);
    this.tblInformation.Controls.Add((Control) this.flowLayoutPanel4, 1, 8);
    this.tblInformation.Controls.Add((Control) this.cmbPositionHighlight, 1, 0);
    this.tblInformation.Controls.Add((Control) this.label15, 0, 0);
    this.tblInformation.Location = new Point(3, 3);
    this.tblInformation.Name = "tblInformation";
    this.tblInformation.RowCount = 15;
    this.tableLayoutPanel1.SetRowSpan((Control) this.tblInformation, 2);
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
    this.tblInformation.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
    this.tblInformation.Size = new Size(250, 323);
    this.tblInformation.TabIndex = 0;
    this.flowLayoutPanel2.Controls.Add((Control) this.numLeftFoot);
    this.flowLayoutPanel2.Controls.Add((Control) this.label12);
    this.flowLayoutPanel2.Controls.Add((Control) this.numRightFoot);
    this.flowLayoutPanel2.Dock = DockStyle.Fill;
    this.flowLayoutPanel2.Location = new Point(81, 216);
    this.flowLayoutPanel2.Margin = new Padding(0);
    this.flowLayoutPanel2.Name = "flowLayoutPanel2";
    this.flowLayoutPanel2.Size = new Size(169, 24);
    this.flowLayoutPanel2.TabIndex = 23;
    this.numLeftFoot.Location = new Point(3, 3);
    this.numLeftFoot.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numLeftFoot.Name = "numLeftFoot";
    this.numLeftFoot.Size = new Size(48 /*0x30*/, 21);
    this.numLeftFoot.TabIndex = 28;
    this.numLeftFoot.Value = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.label12.Anchor = AnchorStyles.Left;
    this.label12.AutoSize = true;
    this.label12.Location = new Point(54, 7);
    this.label12.Margin = new Padding(0);
    this.label12.Name = "label12";
    this.label12.Size = new Size(11, 13);
    this.label12.TabIndex = 27;
    this.label12.Text = "/";
    this.numRightFoot.Location = new Point(68, 3);
    this.numRightFoot.Minimum = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.numRightFoot.Name = "numRightFoot";
    this.numRightFoot.Size = new Size(48 /*0x30*/, 21);
    this.numRightFoot.TabIndex = 29;
    this.numRightFoot.Value = new Decimal(new int[4]
    {
      1,
      0,
      0,
      0
    });
    this.label8.Anchor = AnchorStyles.Left;
    this.label8.AutoSize = true;
    this.label8.Location = new Point(3, 77);
    this.label8.Name = "label8";
    this.label8.Size = new Size(57, 13);
    this.label8.TabIndex = 7;
    this.label8.Text = "Last Name";
    this.txtFirstName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.txtFirstName.Location = new Point(84, 51);
    this.txtFirstName.Name = "txtFirstName";
    this.txtFirstName.ReadOnly = true;
    this.txtFirstName.Size = new Size(163, 21);
    this.txtFirstName.TabIndex = 6;
    this.label1.Anchor = AnchorStyles.Left;
    this.label1.AutoSize = true;
    this.label1.Location = new Point(3, 29);
    this.label1.Name = "label1";
    this.label1.Size = new Size(18, 13);
    this.label1.TabIndex = 3;
    this.label1.Text = "ID";
    this.label2.Anchor = AnchorStyles.Left;
    this.label2.AutoSize = true;
    this.label2.Location = new Point(3, 53);
    this.label2.Name = "label2";
    this.label2.Size = new Size(58, 13);
    this.label2.TabIndex = 4;
    this.label2.Text = "First Name";
    this.txtPersonID.Location = new Point(84, 27);
    this.txtPersonID.Name = "txtPersonID";
    this.txtPersonID.ReadOnly = true;
    this.txtPersonID.Size = new Size(109, 21);
    this.txtPersonID.TabIndex = 5;
    this.label9.Anchor = AnchorStyles.Left;
    this.label9.AutoSize = true;
    this.label9.Location = new Point(3, 101);
    this.label9.Name = "label9";
    this.label9.Size = new Size(56, 13);
    this.label9.TabIndex = 8;
    this.label9.Text = "Nick Name";
    this.label5.Anchor = AnchorStyles.Left;
    this.label5.AutoSize = true;
    this.label5.Location = new Point(3, 125);
    this.label5.Name = "label5";
    this.label5.Size = new Size(51, 13);
    this.label5.TabIndex = 11;
    this.label5.Text = "Birth Day";
    this.label6.Anchor = AnchorStyles.Left;
    this.label6.AutoSize = true;
    this.label6.Location = new Point(3, 149);
    this.label6.Name = "label6";
    this.label6.Size = new Size(58, 13);
    this.label6.TabIndex = 12;
    this.label6.Text = "Nationality";
    this.txtLastName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.txtLastName.Location = new Point(84, 75);
    this.txtLastName.Name = "txtLastName";
    this.txtLastName.ReadOnly = true;
    this.txtLastName.Size = new Size(163, 21);
    this.txtLastName.TabIndex = 15;
    this.txtNickName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.txtNickName.Location = new Point(84, 99);
    this.txtNickName.Name = "txtNickName";
    this.txtNickName.ReadOnly = true;
    this.txtNickName.Size = new Size(163, 21);
    this.txtNickName.TabIndex = 16 /*0x10*/;
    this.cmbNationality.Anchor = AnchorStyles.Left;
    this.cmbNationality.DropDownStyle = ComboBoxStyle.DropDownList;
    this.cmbNationality.FormattingEnabled = true;
    this.cmbNationality.Location = new Point(84, 147);
    this.cmbNationality.Name = "cmbNationality";
    this.cmbNationality.Size = new Size(150, 21);
    this.cmbNationality.TabIndex = 18;
    this.datBirthday.Format = DateTimePickerFormat.Short;
    this.datBirthday.Location = new Point(84, 123);
    this.datBirthday.Name = "datBirthday";
    this.datBirthday.Size = new Size(117, 21);
    this.datBirthday.TabIndex = 19;
    this.label27.Anchor = AnchorStyles.Left;
    this.label27.AutoSize = true;
    this.label27.Location = new Point(3, 173);
    this.label27.Name = "label27";
    this.label27.Size = new Size(38, 13);
    this.label27.TabIndex = 36;
    this.label27.Text = "Height";
    this.label28.Anchor = AnchorStyles.Left;
    this.label28.AutoSize = true;
    this.label28.Location = new Point(3, 197);
    this.label28.Name = "label28";
    this.label28.Size = new Size(41, 13);
    this.label28.TabIndex = 37;
    this.label28.Text = "Weight";
    this.label10.Anchor = AnchorStyles.Left;
    this.label10.AutoSize = true;
    this.label10.Location = new Point(3, 221);
    this.label10.Name = "label10";
    this.label10.Size = new Size(56, 13);
    this.label10.TabIndex = 21;
    this.label10.Text = "Foot (L/R)";
    this.flowLayoutPanel3.Controls.Add((Control) this.numHeight);
    this.flowLayoutPanel3.Controls.Add((Control) this.label13);
    this.flowLayoutPanel3.Location = new Point(81, 168);
    this.flowLayoutPanel3.Margin = new Padding(0);
    this.flowLayoutPanel3.Name = "flowLayoutPanel3";
    this.flowLayoutPanel3.Size = new Size(156, 24);
    this.flowLayoutPanel3.TabIndex = 40;
    this.numHeight.Location = new Point(3, 3);
    this.numHeight.Maximum = new Decimal(new int[4]
    {
      300,
      0,
      0,
      0
    });
    this.numHeight.Minimum = new Decimal(new int[4]
    {
      153,
      0,
      0,
      0
    });
    this.numHeight.Name = "numHeight";
    this.numHeight.Size = new Size(48 /*0x30*/, 21);
    this.numHeight.TabIndex = 38;
    this.numHeight.Value = new Decimal(new int[4]
    {
      153,
      0,
      0,
      0
    });
    this.label13.Anchor = AnchorStyles.Left;
    this.label13.AutoSize = true;
    this.label13.Location = new Point(57, 7);
    this.label13.Name = "label13";
    this.label13.Size = new Size(20, 13);
    this.label13.TabIndex = 41;
    this.label13.Text = "cm";
    this.flowLayoutPanel4.Controls.Add((Control) this.numWeight);
    this.flowLayoutPanel4.Controls.Add((Control) this.label14);
    this.flowLayoutPanel4.Location = new Point(81, 192 /*0xC0*/);
    this.flowLayoutPanel4.Margin = new Padding(0);
    this.flowLayoutPanel4.Name = "flowLayoutPanel4";
    this.flowLayoutPanel4.Size = new Size(156, 24);
    this.flowLayoutPanel4.TabIndex = 43;
    this.numWeight.Location = new Point(3, 3);
    this.numWeight.Maximum = new Decimal(new int[4]
    {
      130,
      0,
      0,
      0
    });
    this.numWeight.Minimum = new Decimal(new int[4]
    {
      45,
      0,
      0,
      0
    });
    this.numWeight.Name = "numWeight";
    this.numWeight.Size = new Size(48 /*0x30*/, 21);
    this.numWeight.TabIndex = 39;
    this.numWeight.Value = new Decimal(new int[4]
    {
      45,
      0,
      0,
      0
    });
    this.label14.Anchor = AnchorStyles.Left;
    this.label14.AutoSize = true;
    this.label14.Location = new Point(57, 7);
    this.label14.Name = "label14";
    this.label14.Size = new Size(18, 13);
    this.label14.TabIndex = 42;
    this.label14.Text = "kg";
    this.cmbPositionHighlight.Anchor = AnchorStyles.Left;
    this.cmbPositionHighlight.DropDownStyle = ComboBoxStyle.DropDownList;
    this.cmbPositionHighlight.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 161);
    this.cmbPositionHighlight.FormattingEnabled = true;
    this.cmbPositionHighlight.Items.AddRange(new object[33]
    {
      (object) "Goalkeeper - Defend",
      (object) "--Defensive Roles--",
      (object) "Defender Centre - Defend",
      (object) "Defender Centre - Support",
      (object) "Defender Centre - Cover",
      (object) "Fullback - Defend",
      (object) "Fullback - Support",
      (object) "Fullback - Cover",
      (object) "Wingback - Defend",
      (object) "Wingback - Support",
      (object) "Wingback - Cover",
      (object) "--Midfield Roles--",
      (object) "Defensive Midfielder - Defend",
      (object) "Defensive Midfielder - Support",
      (object) "Midfielder Centre - Defend",
      (object) "Midfielder Centre - Support",
      (object) "Midfielder Centre - Attack",
      (object) "Deep Laying Playmaker - Defend",
      (object) "Deep Laying Playmaker - Support",
      (object) "Ball Winning Midfielder - Defend",
      (object) "Ball Winning Midfielder - Support",
      (object) "Box to Box Midfielder - Support",
      (object) "Advanced Playmaker - Support",
      (object) "Advanced Playmaker - Attack",
      (object) "--Attacking Roles--",
      (object) "Deep Laying Forward - Support",
      (object) "Deep Laying Forward - Attack",
      (object) "Advanced Forward - Attack",
      (object) "Target Man - Support",
      (object) "Target Man - Attack",
      (object) "Poacher - Attack",
      (object) "Complete Forward - Support",
      (object) "Complete Forward - Attack"
    });
    this.cmbPositionHighlight.Location = new Point(81, 1);
    this.cmbPositionHighlight.Margin = new Padding(0);
    this.cmbPositionHighlight.Name = "cmbPositionHighlight";
    this.cmbPositionHighlight.Size = new Size(169, 21);
    this.cmbPositionHighlight.TabIndex = 44;
    this.cmbPositionHighlight.SelectedIndexChanged += new EventHandler(this.cmbPositionHighlight_SelectedIndexChanged);
    this.label15.Anchor = AnchorStyles.Left;
    this.label15.AutoSize = true;
    this.label15.Location = new Point(3, 5);
    this.label15.Name = "label15";
    this.label15.Size = new Size(75, 13);
    this.label15.TabIndex = 45;
    this.label15.Text = "Highlight Atts.";
    this.dgvTechnical.AllowUserToAddRows = false;
    this.dgvTechnical.AllowUserToDeleteRows = false;
    this.dgvTechnical.AllowUserToResizeRows = false;
    gridViewCellStyle2.BackColor = Color.White;
    gridViewCellStyle2.ForeColor = Color.Black;
    gridViewCellStyle2.SelectionBackColor = Color.White;
    gridViewCellStyle2.SelectionForeColor = Color.Black;
    this.dgvTechnical.AlternatingRowsDefaultCellStyle = gridViewCellStyle2;
    this.dgvTechnical.BackgroundColor = SystemColors.Control;
    this.dgvTechnical.BorderStyle = BorderStyle.Fixed3D;
    this.dgvTechnical.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    this.dgvTechnical.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvTechnical.Columns.AddRange((DataGridViewColumn) this.TecAbility, (DataGridViewColumn) this.TecValue);
    this.dgvTechnical.EditMode = DataGridViewEditMode.EditOnEnter;
    this.dgvTechnical.GridColor = SystemColors.Control;
    this.dgvTechnical.Location = new Point(258, 3);
    this.dgvTechnical.Margin = new Padding(2, 3, 2, 3);
    this.dgvTechnical.MultiSelect = false;
    this.dgvTechnical.Name = "dgvTechnical";
    this.dgvTechnical.ReadOnly = true;
    this.dgvTechnical.RowHeadersVisible = false;
    gridViewCellStyle3.BackColor = Color.FromArgb(240 /*0xF0*/, 240 /*0xF0*/, 240 /*0xF0*/);
    gridViewCellStyle3.ForeColor = Color.Black;
    gridViewCellStyle3.SelectionBackColor = Color.FromArgb(240 /*0xF0*/, 240 /*0xF0*/, 240 /*0xF0*/);
    gridViewCellStyle3.SelectionForeColor = Color.Black;
    this.dgvTechnical.RowsDefaultCellStyle = gridViewCellStyle3;
    this.tableLayoutPanel1.SetRowSpan((Control) this.dgvTechnical, 2);
    this.dgvTechnical.RowTemplate.Height = 20;
    this.dgvTechnical.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    this.dgvTechnical.Size = new Size(252, 323);
    this.dgvTechnical.TabIndex = 3;
    this.TecAbility.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.TecAbility.HeaderText = "Technical";
    this.TecAbility.Name = "TecAbility";
    this.TecAbility.ReadOnly = true;
    this.TecAbility.SortMode = DataGridViewColumnSortMode.NotSortable;
    gridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
    gridViewCellStyle4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 161);
    gridViewCellStyle4.NullValue = (object) null;
    this.TecValue.DefaultCellStyle = gridViewCellStyle4;
    this.TecValue.HeaderText = "";
    this.TecValue.Name = "TecValue";
    this.TecValue.ReadOnly = true;
    this.TecValue.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.TecValue.Width = 40;
    this.dgvMental.AllowUserToAddRows = false;
    this.dgvMental.AllowUserToDeleteRows = false;
    this.dgvMental.AllowUserToResizeRows = false;
    gridViewCellStyle5.BackColor = Color.White;
    gridViewCellStyle5.ForeColor = Color.Black;
    gridViewCellStyle5.SelectionBackColor = Color.White;
    gridViewCellStyle5.SelectionForeColor = Color.Black;
    this.dgvMental.AlternatingRowsDefaultCellStyle = gridViewCellStyle5;
    this.dgvMental.BackgroundColor = SystemColors.Control;
    this.dgvMental.BorderStyle = BorderStyle.Fixed3D;
    this.dgvMental.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    this.dgvMental.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvMental.Columns.AddRange((DataGridViewColumn) this.dataGridViewTextBoxColumn1, (DataGridViewColumn) this.dataGridViewTextBoxColumn2);
    this.dgvMental.EditMode = DataGridViewEditMode.EditOnEnter;
    this.dgvMental.GridColor = SystemColors.Control;
    this.dgvMental.Location = new Point(514, 3);
    this.dgvMental.Margin = new Padding(2, 3, 2, 3);
    this.dgvMental.MultiSelect = false;
    this.dgvMental.Name = "dgvMental";
    this.dgvMental.ReadOnly = true;
    this.dgvMental.RowHeadersVisible = false;
    gridViewCellStyle6.BackColor = Color.FromArgb(240 /*0xF0*/, 240 /*0xF0*/, 240 /*0xF0*/);
    gridViewCellStyle6.ForeColor = Color.Black;
    gridViewCellStyle6.SelectionBackColor = Color.FromArgb(240 /*0xF0*/, 240 /*0xF0*/, 240 /*0xF0*/);
    gridViewCellStyle6.SelectionForeColor = Color.Black;
    this.dgvMental.RowsDefaultCellStyle = gridViewCellStyle6;
    this.tableLayoutPanel1.SetRowSpan((Control) this.dgvMental, 2);
    this.dgvMental.RowTemplate.Height = 20;
    this.dgvMental.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    this.dgvMental.Size = new Size(252, 323);
    this.dgvMental.TabIndex = 4;
    this.dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.dataGridViewTextBoxColumn1.HeaderText = "Mental";
    this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
    this.dataGridViewTextBoxColumn1.ReadOnly = true;
    this.dataGridViewTextBoxColumn1.SortMode = DataGridViewColumnSortMode.NotSortable;
    gridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
    gridViewCellStyle7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold);
    this.dataGridViewTextBoxColumn2.DefaultCellStyle = gridViewCellStyle7;
    this.dataGridViewTextBoxColumn2.HeaderText = "";
    this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
    this.dataGridViewTextBoxColumn2.ReadOnly = true;
    this.dataGridViewTextBoxColumn2.Resizable = DataGridViewTriState.False;
    this.dataGridViewTextBoxColumn2.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.dataGridViewTextBoxColumn2.Width = 40;
    this.dgvPhysical.AllowUserToAddRows = false;
    this.dgvPhysical.AllowUserToDeleteRows = false;
    this.dgvPhysical.AllowUserToResizeRows = false;
    gridViewCellStyle8.BackColor = Color.White;
    gridViewCellStyle8.ForeColor = Color.Black;
    gridViewCellStyle8.SelectionBackColor = Color.White;
    gridViewCellStyle8.SelectionForeColor = Color.Black;
    this.dgvPhysical.AlternatingRowsDefaultCellStyle = gridViewCellStyle8;
    this.dgvPhysical.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.dgvPhysical.BackgroundColor = SystemColors.Control;
    this.dgvPhysical.BorderStyle = BorderStyle.Fixed3D;
    this.dgvPhysical.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    this.dgvPhysical.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvPhysical.Columns.AddRange((DataGridViewColumn) this.dataGridViewTextBoxColumn3, (DataGridViewColumn) this.dataGridViewTextBoxColumn4);
    this.dgvPhysical.EditMode = DataGridViewEditMode.EditOnEnter;
    this.dgvPhysical.GridColor = SystemColors.Control;
    this.dgvPhysical.Location = new Point(770, 3);
    this.dgvPhysical.Margin = new Padding(2, 3, 2, 3);
    this.dgvPhysical.MultiSelect = false;
    this.dgvPhysical.Name = "dgvPhysical";
    this.dgvPhysical.ReadOnly = true;
    this.dgvPhysical.RowHeadersVisible = false;
    gridViewCellStyle9.BackColor = Color.FromArgb(240 /*0xF0*/, 240 /*0xF0*/, 240 /*0xF0*/);
    gridViewCellStyle9.ForeColor = Color.Black;
    gridViewCellStyle9.SelectionBackColor = Color.FromArgb(240 /*0xF0*/, 240 /*0xF0*/, 240 /*0xF0*/);
    gridViewCellStyle9.SelectionForeColor = Color.Black;
    this.dgvPhysical.RowsDefaultCellStyle = gridViewCellStyle9;
    this.dgvPhysical.RowTemplate.Height = 20;
    this.dgvPhysical.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    this.dgvPhysical.Size = new Size(254, 183);
    this.dgvPhysical.TabIndex = 5;
    this.dataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.dataGridViewTextBoxColumn3.HeaderText = "Physical";
    this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
    this.dataGridViewTextBoxColumn3.ReadOnly = true;
    this.dataGridViewTextBoxColumn3.SortMode = DataGridViewColumnSortMode.NotSortable;
    gridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleRight;
    gridViewCellStyle10.Font = new Font("Tahoma", 8.25f, FontStyle.Bold);
    this.dataGridViewTextBoxColumn4.DefaultCellStyle = gridViewCellStyle10;
    this.dataGridViewTextBoxColumn4.HeaderText = "";
    this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
    this.dataGridViewTextBoxColumn4.ReadOnly = true;
    this.dataGridViewTextBoxColumn4.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.dataGridViewTextBoxColumn4.Width = 40;
    this.dgvHidden.AllowUserToAddRows = false;
    this.dgvHidden.AllowUserToDeleteRows = false;
    this.dgvHidden.AllowUserToResizeRows = false;
    gridViewCellStyle11.BackColor = Color.White;
    gridViewCellStyle11.ForeColor = Color.Black;
    gridViewCellStyle11.SelectionBackColor = Color.White;
    gridViewCellStyle11.SelectionForeColor = Color.Black;
    this.dgvHidden.AlternatingRowsDefaultCellStyle = gridViewCellStyle11;
    this.dgvHidden.BackgroundColor = SystemColors.Control;
    this.dgvHidden.BorderStyle = BorderStyle.Fixed3D;
    this.dgvHidden.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    this.dgvHidden.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvHidden.Columns.AddRange((DataGridViewColumn) this.dataGridViewTextBoxColumn5, (DataGridViewColumn) this.dataGridViewTextBoxColumn6);
    this.dgvHidden.EditMode = DataGridViewEditMode.EditOnEnter;
    this.dgvHidden.GridColor = SystemColors.Control;
    this.dgvHidden.Location = new Point(770, 192 /*0xC0*/);
    this.dgvHidden.Margin = new Padding(2, 3, 2, 3);
    this.dgvHidden.MultiSelect = false;
    this.dgvHidden.Name = "dgvHidden";
    this.dgvHidden.ReadOnly = true;
    this.dgvHidden.RowHeadersVisible = false;
    gridViewCellStyle12.BackColor = Color.FromArgb(240 /*0xF0*/, 240 /*0xF0*/, 240 /*0xF0*/);
    gridViewCellStyle12.ForeColor = Color.Black;
    gridViewCellStyle12.SelectionBackColor = Color.FromArgb(240 /*0xF0*/, 240 /*0xF0*/, 240 /*0xF0*/);
    gridViewCellStyle12.SelectionForeColor = Color.Black;
    this.dgvHidden.RowsDefaultCellStyle = gridViewCellStyle12;
    this.dgvHidden.RowTemplate.Height = 20;
    this.dgvHidden.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    this.dgvHidden.Size = new Size(254, 134);
    this.dgvHidden.TabIndex = 6;
    this.dataGridViewTextBoxColumn5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    this.dataGridViewTextBoxColumn5.HeaderText = "Hidden";
    this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
    this.dataGridViewTextBoxColumn5.ReadOnly = true;
    this.dataGridViewTextBoxColumn5.SortMode = DataGridViewColumnSortMode.NotSortable;
    gridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleRight;
    gridViewCellStyle13.Font = new Font("Tahoma", 8.25f, FontStyle.Bold);
    this.dataGridViewTextBoxColumn6.DefaultCellStyle = gridViewCellStyle13;
    this.dataGridViewTextBoxColumn6.HeaderText = "";
    this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
    this.dataGridViewTextBoxColumn6.ReadOnly = true;
    this.dataGridViewTextBoxColumn6.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.dataGridViewTextBoxColumn6.Width = 40;
    this.tabPositions.Controls.Add((Control) this.tableLayoutPanel2);
    this.tabPositions.Location = new Point(4, 22);
    this.tabPositions.Name = "tabPositions";
    this.tabPositions.Size = new Size(1032, 540);
    this.tabPositions.TabIndex = 3;
    this.tabPositions.Text = "Positions";
    this.tabPositions.UseVisualStyleBackColor = true;
    this.tableLayoutPanel2.ColumnCount = 2;
    this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38.6f));
    this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61.4f));
    this.tableLayoutPanel2.Controls.Add((Control) this.panel1, 1, 0);
    this.tableLayoutPanel2.Controls.Add((Control) this.tableLayoutPanel3, 0, 0);
    this.tableLayoutPanel2.Location = new Point(3, 3);
    this.tableLayoutPanel2.Name = "tableLayoutPanel2";
    this.tableLayoutPanel2.RowCount = 1;
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
    this.tableLayoutPanel2.Size = new Size(1026, 449);
    this.tableLayoutPanel2.TabIndex = 0;
    this.panel1.Anchor = AnchorStyles.Left;
    this.panel1.BackgroundImage = (Image) Resources.pitch;
    this.panel1.Controls.Add((Control) this.imgWBRweakGreen);
    this.panel1.Controls.Add((Control) this.imgGKGreen);
    this.panel1.Controls.Add((Control) this.imgSWGreen);
    this.panel1.Controls.Add((Control) this.imgDRGreen);
    this.panel1.Controls.Add((Control) this.imgDCGreen);
    this.panel1.Controls.Add((Control) this.imgDLGreen);
    this.panel1.Controls.Add((Control) this.imgWBRGreen);
    this.panel1.Controls.Add((Control) this.imgDMGreen);
    this.panel1.Controls.Add((Control) this.imgWBLGreen);
    this.panel1.Controls.Add((Control) this.imgMRGreen);
    this.panel1.Controls.Add((Control) this.imgMCGreen);
    this.panel1.Controls.Add((Control) this.imgMLGreen);
    this.panel1.Controls.Add((Control) this.imgAMRGreen);
    this.panel1.Controls.Add((Control) this.imgGKweakGreen);
    this.panel1.Controls.Add((Control) this.imgSWweakGreen);
    this.panel1.Controls.Add((Control) this.imgDRweakGreen);
    this.panel1.Controls.Add((Control) this.imgDCweakGreen);
    this.panel1.Controls.Add((Control) this.imgDLweakGreen);
    this.panel1.Controls.Add((Control) this.imgWMRweakGreen);
    this.panel1.Controls.Add((Control) this.imgDMweakGreen);
    this.panel1.Controls.Add((Control) this.imgWBLweakGreen);
    this.panel1.Controls.Add((Control) this.imgMRweakGreen);
    this.panel1.Controls.Add((Control) this.imgMCweakGreen);
    this.panel1.Controls.Add((Control) this.imgMLweakGreen);
    this.panel1.Controls.Add((Control) this.imgAMRweakGreen);
    this.panel1.Controls.Add((Control) this.imgGKOrange);
    this.panel1.Controls.Add((Control) this.imgSWOrange);
    this.panel1.Controls.Add((Control) this.imgDROrange);
    this.panel1.Controls.Add((Control) this.imgDCOrange);
    this.panel1.Controls.Add((Control) this.imgDLOrange);
    this.panel1.Controls.Add((Control) this.imgWBROrange);
    this.panel1.Controls.Add((Control) this.imgDMOrange);
    this.panel1.Controls.Add((Control) this.imgWBLOrange);
    this.panel1.Controls.Add((Control) this.imgMROrange);
    this.panel1.Controls.Add((Control) this.imgMCOrange);
    this.panel1.Controls.Add((Control) this.imgMLOrange);
    this.panel1.Controls.Add((Control) this.imgAMROrange);
    this.panel1.Controls.Add((Control) this.imgGKYellow);
    this.panel1.Controls.Add((Control) this.imgSWYellow);
    this.panel1.Controls.Add((Control) this.imgDRYellow);
    this.panel1.Controls.Add((Control) this.imgDCYellow);
    this.panel1.Controls.Add((Control) this.imgDLYellow);
    this.panel1.Controls.Add((Control) this.imgWBRYellow);
    this.panel1.Controls.Add((Control) this.imgDMYellow);
    this.panel1.Controls.Add((Control) this.imgWBLYellow);
    this.panel1.Controls.Add((Control) this.imgMLYellow);
    this.panel1.Controls.Add((Control) this.imgMCYellow);
    this.panel1.Controls.Add((Control) this.imgMRYellow);
    this.panel1.Controls.Add((Control) this.imgAMRYellow);
    this.panel1.Controls.Add((Control) this.imgGKweakYellow);
    this.panel1.Controls.Add((Control) this.imgSWweakYellow);
    this.panel1.Controls.Add((Control) this.imgDRweakYellow);
    this.panel1.Controls.Add((Control) this.imgDCweakYellow);
    this.panel1.Controls.Add((Control) this.imgDLweakYellow);
    this.panel1.Controls.Add((Control) this.imgWBRweakYellow);
    this.panel1.Controls.Add((Control) this.imgDMweakYellow);
    this.panel1.Controls.Add((Control) this.imgWBLweakYellow);
    this.panel1.Controls.Add((Control) this.imgMLweakYellow);
    this.panel1.Controls.Add((Control) this.imgMCweakYellow);
    this.panel1.Controls.Add((Control) this.imgMRweakYellow);
    this.panel1.Controls.Add((Control) this.imgAMRweakYellow);
    this.panel1.Controls.Add((Control) this.imgAMLweakYellow);
    this.panel1.Controls.Add((Control) this.imgAMCweakYellow);
    this.panel1.Controls.Add((Control) this.imgAMLOrange);
    this.panel1.Controls.Add((Control) this.imgAMCOrange);
    this.panel1.Controls.Add((Control) this.imgSTweakGreen);
    this.panel1.Controls.Add((Control) this.imgAMLweakGreen);
    this.panel1.Controls.Add((Control) this.imgAMLYellow);
    this.panel1.Controls.Add((Control) this.imgAMCYellow);
    this.panel1.Controls.Add((Control) this.imgSTYellow);
    this.panel1.Controls.Add((Control) this.imgSTGreen);
    this.panel1.Controls.Add((Control) this.imgAMCGreen);
    this.panel1.Controls.Add((Control) this.imgSTweakYellow);
    this.panel1.Controls.Add((Control) this.imgAMCweakGreen);
    this.panel1.Controls.Add((Control) this.imgAMLGreen);
    this.panel1.Controls.Add((Control) this.imgSTOrange);
    this.panel1.Location = new Point(399, 66);
    this.panel1.Name = "panel1";
    this.panel1.Size = new Size(446, 316);
    this.panel1.TabIndex = 3;
    this.imgWBRweakGreen.Image = (Image) Resources.weakGreen;
    this.imgWBRweakGreen.Location = new Point(160 /*0xA0*/, 257);
    this.imgWBRweakGreen.Name = "imgWBRweakGreen";
    this.imgWBRweakGreen.Size = new Size(24, 26);
    this.imgWBRweakGreen.TabIndex = 135;
    this.imgWBRweakGreen.TabStop = false;
    this.imgWBRweakGreen.Visible = false;
    this.imgGKGreen.Image = (Image) Resources.green;
    this.imgGKGreen.Location = new Point(31 /*0x1F*/, 152);
    this.imgGKGreen.Name = "imgGKGreen";
    this.imgGKGreen.Size = new Size(24, 26);
    this.imgGKGreen.TabIndex = 134;
    this.imgGKGreen.TabStop = false;
    this.imgGKGreen.Visible = false;
    this.imgSWGreen.Image = (Image) Resources.green;
    this.imgSWGreen.Location = new Point(57, 152);
    this.imgSWGreen.Name = "imgSWGreen";
    this.imgSWGreen.Size = new Size(24, 26);
    this.imgSWGreen.TabIndex = 133;
    this.imgSWGreen.TabStop = false;
    this.imgSWGreen.Visible = false;
    this.imgDRGreen.Image = (Image) Resources.green;
    this.imgDRGreen.Location = new Point(94, 257);
    this.imgDRGreen.Name = "imgDRGreen";
    this.imgDRGreen.Size = new Size(24, 26);
    this.imgDRGreen.TabIndex = 132;
    this.imgDRGreen.TabStop = false;
    this.imgDRGreen.Visible = false;
    this.imgDCGreen.Image = (Image) Resources.green;
    this.imgDCGreen.Location = new Point(94, 152);
    this.imgDCGreen.Name = "imgDCGreen";
    this.imgDCGreen.Size = new Size(24, 26);
    this.imgDCGreen.TabIndex = 131;
    this.imgDCGreen.TabStop = false;
    this.imgDCGreen.Visible = false;
    this.imgDLGreen.Image = (Image) Resources.green;
    this.imgDLGreen.Location = new Point(94, 41);
    this.imgDLGreen.Name = "imgDLGreen";
    this.imgDLGreen.Size = new Size(24, 26);
    this.imgDLGreen.TabIndex = 130;
    this.imgDLGreen.TabStop = false;
    this.imgDLGreen.Visible = false;
    this.imgWBRGreen.Image = (Image) Resources.green;
    this.imgWBRGreen.Location = new Point(160 /*0xA0*/, 257);
    this.imgWBRGreen.Name = "imgWBRGreen";
    this.imgWBRGreen.Size = new Size(24, 26);
    this.imgWBRGreen.TabIndex = 129;
    this.imgWBRGreen.TabStop = false;
    this.imgWBRGreen.Visible = false;
    this.imgDMGreen.Image = (Image) Resources.green;
    this.imgDMGreen.Location = new Point(160 /*0xA0*/, 152);
    this.imgDMGreen.Name = "imgDMGreen";
    this.imgDMGreen.Size = new Size(24, 26);
    this.imgDMGreen.TabIndex = 128 /*0x80*/;
    this.imgDMGreen.TabStop = false;
    this.imgDMGreen.Visible = false;
    this.imgWBLGreen.Image = (Image) Resources.green;
    this.imgWBLGreen.Location = new Point(160 /*0xA0*/, 41);
    this.imgWBLGreen.Name = "imgWBLGreen";
    this.imgWBLGreen.Size = new Size(24, 26);
    this.imgWBLGreen.TabIndex = (int) sbyte.MaxValue;
    this.imgWBLGreen.TabStop = false;
    this.imgWBLGreen.Visible = false;
    this.imgMRGreen.Image = (Image) Resources.green;
    this.imgMRGreen.Location = new Point(225, 257);
    this.imgMRGreen.Name = "imgMRGreen";
    this.imgMRGreen.Size = new Size(24, 26);
    this.imgMRGreen.TabIndex = 126;
    this.imgMRGreen.TabStop = false;
    this.imgMRGreen.Visible = false;
    this.imgMCGreen.Image = (Image) Resources.green;
    this.imgMCGreen.Location = new Point(225, 152);
    this.imgMCGreen.Name = "imgMCGreen";
    this.imgMCGreen.Size = new Size(24, 26);
    this.imgMCGreen.TabIndex = 125;
    this.imgMCGreen.TabStop = false;
    this.imgMCGreen.Visible = false;
    this.imgMLGreen.Image = (Image) Resources.green;
    this.imgMLGreen.Location = new Point(225, 41);
    this.imgMLGreen.Name = "imgMLGreen";
    this.imgMLGreen.Size = new Size(24, 26);
    this.imgMLGreen.TabIndex = 124;
    this.imgMLGreen.TabStop = false;
    this.imgMLGreen.Visible = false;
    this.imgAMRGreen.Image = (Image) Resources.green;
    this.imgAMRGreen.Location = new Point(291, 257);
    this.imgAMRGreen.Name = "imgAMRGreen";
    this.imgAMRGreen.Size = new Size(24, 26);
    this.imgAMRGreen.TabIndex = 123;
    this.imgAMRGreen.TabStop = false;
    this.imgAMRGreen.Visible = false;
    this.imgGKweakGreen.Image = (Image) Resources.weakGreen;
    this.imgGKweakGreen.Location = new Point(31 /*0x1F*/, 152);
    this.imgGKweakGreen.Name = "imgGKweakGreen";
    this.imgGKweakGreen.Size = new Size(24, 26);
    this.imgGKweakGreen.TabIndex = 122;
    this.imgGKweakGreen.TabStop = false;
    this.imgGKweakGreen.Visible = false;
    this.imgSWweakGreen.Image = (Image) Resources.weakGreen;
    this.imgSWweakGreen.Location = new Point(57, 152);
    this.imgSWweakGreen.Name = "imgSWweakGreen";
    this.imgSWweakGreen.Size = new Size(24, 26);
    this.imgSWweakGreen.TabIndex = 121;
    this.imgSWweakGreen.TabStop = false;
    this.imgSWweakGreen.Visible = false;
    this.imgDRweakGreen.Image = (Image) Resources.weakGreen;
    this.imgDRweakGreen.Location = new Point(94, 257);
    this.imgDRweakGreen.Name = "imgDRweakGreen";
    this.imgDRweakGreen.Size = new Size(24, 26);
    this.imgDRweakGreen.TabIndex = 120;
    this.imgDRweakGreen.TabStop = false;
    this.imgDRweakGreen.Visible = false;
    this.imgDCweakGreen.Image = (Image) Resources.weakGreen;
    this.imgDCweakGreen.Location = new Point(94, 152);
    this.imgDCweakGreen.Name = "imgDCweakGreen";
    this.imgDCweakGreen.Size = new Size(24, 26);
    this.imgDCweakGreen.TabIndex = 119;
    this.imgDCweakGreen.TabStop = false;
    this.imgDCweakGreen.Visible = false;
    this.imgDLweakGreen.Image = (Image) Resources.weakGreen;
    this.imgDLweakGreen.Location = new Point(94, 41);
    this.imgDLweakGreen.Name = "imgDLweakGreen";
    this.imgDLweakGreen.Size = new Size(24, 26);
    this.imgDLweakGreen.TabIndex = 118;
    this.imgDLweakGreen.TabStop = false;
    this.imgDLweakGreen.Visible = false;
    this.imgWMRweakGreen.Image = (Image) Resources.weakGreen;
    this.imgWMRweakGreen.Location = new Point(160 /*0xA0*/, 257);
    this.imgWMRweakGreen.Name = "imgWMRweakGreen";
    this.imgWMRweakGreen.Size = new Size(24, 26);
    this.imgWMRweakGreen.TabIndex = 117;
    this.imgWMRweakGreen.TabStop = false;
    this.imgWMRweakGreen.Visible = false;
    this.imgDMweakGreen.Image = (Image) Resources.weakGreen;
    this.imgDMweakGreen.Location = new Point(160 /*0xA0*/, 152);
    this.imgDMweakGreen.Name = "imgDMweakGreen";
    this.imgDMweakGreen.Size = new Size(24, 26);
    this.imgDMweakGreen.TabIndex = 116;
    this.imgDMweakGreen.TabStop = false;
    this.imgDMweakGreen.Visible = false;
    this.imgWBLweakGreen.Image = (Image) Resources.weakGreen;
    this.imgWBLweakGreen.Location = new Point(160 /*0xA0*/, 41);
    this.imgWBLweakGreen.Name = "imgWBLweakGreen";
    this.imgWBLweakGreen.Size = new Size(24, 26);
    this.imgWBLweakGreen.TabIndex = 115;
    this.imgWBLweakGreen.TabStop = false;
    this.imgWBLweakGreen.Visible = false;
    this.imgMRweakGreen.Image = (Image) Resources.weakGreen;
    this.imgMRweakGreen.Location = new Point(225, 257);
    this.imgMRweakGreen.Name = "imgMRweakGreen";
    this.imgMRweakGreen.Size = new Size(24, 26);
    this.imgMRweakGreen.TabIndex = 114;
    this.imgMRweakGreen.TabStop = false;
    this.imgMRweakGreen.Visible = false;
    this.imgMCweakGreen.Image = (Image) Resources.weakGreen;
    this.imgMCweakGreen.Location = new Point(225, 152);
    this.imgMCweakGreen.Name = "imgMCweakGreen";
    this.imgMCweakGreen.Size = new Size(24, 26);
    this.imgMCweakGreen.TabIndex = 113;
    this.imgMCweakGreen.TabStop = false;
    this.imgMCweakGreen.Visible = false;
    this.imgMLweakGreen.Image = (Image) Resources.weakGreen;
    this.imgMLweakGreen.Location = new Point(225, 41);
    this.imgMLweakGreen.Name = "imgMLweakGreen";
    this.imgMLweakGreen.Size = new Size(24, 26);
    this.imgMLweakGreen.TabIndex = 112 /*0x70*/;
    this.imgMLweakGreen.TabStop = false;
    this.imgMLweakGreen.Visible = false;
    this.imgAMRweakGreen.Image = (Image) Resources.weakGreen;
    this.imgAMRweakGreen.Location = new Point(291, 257);
    this.imgAMRweakGreen.Name = "imgAMRweakGreen";
    this.imgAMRweakGreen.Size = new Size(24, 26);
    this.imgAMRweakGreen.TabIndex = 111;
    this.imgAMRweakGreen.TabStop = false;
    this.imgAMRweakGreen.Visible = false;
    this.imgGKOrange.Image = (Image) Resources.orange;
    this.imgGKOrange.Location = new Point(31 /*0x1F*/, 152);
    this.imgGKOrange.Name = "imgGKOrange";
    this.imgGKOrange.Size = new Size(24, 26);
    this.imgGKOrange.TabIndex = 110;
    this.imgGKOrange.TabStop = false;
    this.imgGKOrange.Visible = false;
    this.imgSWOrange.Image = (Image) Resources.orange;
    this.imgSWOrange.Location = new Point(57, 152);
    this.imgSWOrange.Name = "imgSWOrange";
    this.imgSWOrange.Size = new Size(24, 26);
    this.imgSWOrange.TabIndex = 109;
    this.imgSWOrange.TabStop = false;
    this.imgSWOrange.Visible = false;
    this.imgDROrange.Image = (Image) Resources.orange;
    this.imgDROrange.Location = new Point(94, 257);
    this.imgDROrange.Name = "imgDROrange";
    this.imgDROrange.Size = new Size(24, 26);
    this.imgDROrange.TabIndex = 108;
    this.imgDROrange.TabStop = false;
    this.imgDROrange.Visible = false;
    this.imgDCOrange.Image = (Image) Resources.orange;
    this.imgDCOrange.Location = new Point(94, 152);
    this.imgDCOrange.Name = "imgDCOrange";
    this.imgDCOrange.Size = new Size(24, 26);
    this.imgDCOrange.TabIndex = 107;
    this.imgDCOrange.TabStop = false;
    this.imgDCOrange.Visible = false;
    this.imgDLOrange.Image = (Image) Resources.orange;
    this.imgDLOrange.Location = new Point(94, 41);
    this.imgDLOrange.Name = "imgDLOrange";
    this.imgDLOrange.Size = new Size(24, 26);
    this.imgDLOrange.TabIndex = 106;
    this.imgDLOrange.TabStop = false;
    this.imgDLOrange.Visible = false;
    this.imgWBROrange.Image = (Image) Resources.orange;
    this.imgWBROrange.Location = new Point(160 /*0xA0*/, 257);
    this.imgWBROrange.Name = "imgWBROrange";
    this.imgWBROrange.Size = new Size(24, 26);
    this.imgWBROrange.TabIndex = 105;
    this.imgWBROrange.TabStop = false;
    this.imgWBROrange.Visible = false;
    this.imgDMOrange.Image = (Image) Resources.orange;
    this.imgDMOrange.Location = new Point(160 /*0xA0*/, 152);
    this.imgDMOrange.Name = "imgDMOrange";
    this.imgDMOrange.Size = new Size(24, 26);
    this.imgDMOrange.TabIndex = 104;
    this.imgDMOrange.TabStop = false;
    this.imgDMOrange.Visible = false;
    this.imgWBLOrange.Image = (Image) Resources.orange;
    this.imgWBLOrange.Location = new Point(160 /*0xA0*/, 41);
    this.imgWBLOrange.Name = "imgWBLOrange";
    this.imgWBLOrange.Size = new Size(24, 26);
    this.imgWBLOrange.TabIndex = 103;
    this.imgWBLOrange.TabStop = false;
    this.imgWBLOrange.Visible = false;
    this.imgMROrange.Image = (Image) Resources.orange;
    this.imgMROrange.Location = new Point(225, 257);
    this.imgMROrange.Name = "imgMROrange";
    this.imgMROrange.Size = new Size(24, 26);
    this.imgMROrange.TabIndex = 102;
    this.imgMROrange.TabStop = false;
    this.imgMROrange.Visible = false;
    this.imgMCOrange.Image = (Image) Resources.orange;
    this.imgMCOrange.Location = new Point(225, 152);
    this.imgMCOrange.Name = "imgMCOrange";
    this.imgMCOrange.Size = new Size(24, 26);
    this.imgMCOrange.TabIndex = 101;
    this.imgMCOrange.TabStop = false;
    this.imgMCOrange.Visible = false;
    this.imgMLOrange.Image = (Image) Resources.orange;
    this.imgMLOrange.Location = new Point(225, 41);
    this.imgMLOrange.Name = "imgMLOrange";
    this.imgMLOrange.Size = new Size(24, 26);
    this.imgMLOrange.TabIndex = 100;
    this.imgMLOrange.TabStop = false;
    this.imgMLOrange.Visible = false;
    this.imgAMROrange.Image = (Image) Resources.orange;
    this.imgAMROrange.Location = new Point(291, 257);
    this.imgAMROrange.Name = "imgAMROrange";
    this.imgAMROrange.Size = new Size(24, 26);
    this.imgAMROrange.TabIndex = 99;
    this.imgAMROrange.TabStop = false;
    this.imgAMROrange.Visible = false;
    this.imgGKYellow.Image = (Image) Resources.yellow;
    this.imgGKYellow.Location = new Point(31 /*0x1F*/, 152);
    this.imgGKYellow.Name = "imgGKYellow";
    this.imgGKYellow.Size = new Size(24, 26);
    this.imgGKYellow.TabIndex = 98;
    this.imgGKYellow.TabStop = false;
    this.imgGKYellow.Visible = false;
    this.imgSWYellow.Image = (Image) Resources.yellow;
    this.imgSWYellow.Location = new Point(57, 152);
    this.imgSWYellow.Name = "imgSWYellow";
    this.imgSWYellow.Size = new Size(24, 26);
    this.imgSWYellow.TabIndex = 97;
    this.imgSWYellow.TabStop = false;
    this.imgSWYellow.Visible = false;
    this.imgDRYellow.Image = (Image) Resources.yellow;
    this.imgDRYellow.Location = new Point(94, 257);
    this.imgDRYellow.Name = "imgDRYellow";
    this.imgDRYellow.Size = new Size(24, 26);
    this.imgDRYellow.TabIndex = 96 /*0x60*/;
    this.imgDRYellow.TabStop = false;
    this.imgDRYellow.Visible = false;
    this.imgDCYellow.Image = (Image) Resources.yellow;
    this.imgDCYellow.Location = new Point(94, 152);
    this.imgDCYellow.Name = "imgDCYellow";
    this.imgDCYellow.Size = new Size(24, 26);
    this.imgDCYellow.TabIndex = 95;
    this.imgDCYellow.TabStop = false;
    this.imgDCYellow.Visible = false;
    this.imgDLYellow.Image = (Image) Resources.yellow;
    this.imgDLYellow.Location = new Point(94, 41);
    this.imgDLYellow.Name = "imgDLYellow";
    this.imgDLYellow.Size = new Size(24, 26);
    this.imgDLYellow.TabIndex = 94;
    this.imgDLYellow.TabStop = false;
    this.imgDLYellow.Visible = false;
    this.imgWBRYellow.Image = (Image) Resources.yellow;
    this.imgWBRYellow.Location = new Point(160 /*0xA0*/, 257);
    this.imgWBRYellow.Name = "imgWBRYellow";
    this.imgWBRYellow.Size = new Size(24, 26);
    this.imgWBRYellow.TabIndex = 93;
    this.imgWBRYellow.TabStop = false;
    this.imgWBRYellow.Visible = false;
    this.imgDMYellow.Image = (Image) Resources.yellow;
    this.imgDMYellow.Location = new Point(160 /*0xA0*/, 152);
    this.imgDMYellow.Name = "imgDMYellow";
    this.imgDMYellow.Size = new Size(24, 26);
    this.imgDMYellow.TabIndex = 92;
    this.imgDMYellow.TabStop = false;
    this.imgDMYellow.Visible = false;
    this.imgWBLYellow.Image = (Image) Resources.yellow;
    this.imgWBLYellow.Location = new Point(160 /*0xA0*/, 41);
    this.imgWBLYellow.Name = "imgWBLYellow";
    this.imgWBLYellow.Size = new Size(24, 26);
    this.imgWBLYellow.TabIndex = 91;
    this.imgWBLYellow.TabStop = false;
    this.imgWBLYellow.Visible = false;
    this.imgMLYellow.Image = (Image) Resources.yellow;
    this.imgMLYellow.Location = new Point(225, 41);
    this.imgMLYellow.Name = "imgMLYellow";
    this.imgMLYellow.Size = new Size(24, 26);
    this.imgMLYellow.TabIndex = 90;
    this.imgMLYellow.TabStop = false;
    this.imgMLYellow.Visible = false;
    this.imgMCYellow.Image = (Image) Resources.yellow;
    this.imgMCYellow.Location = new Point(225, 152);
    this.imgMCYellow.Name = "imgMCYellow";
    this.imgMCYellow.Size = new Size(24, 26);
    this.imgMCYellow.TabIndex = 89;
    this.imgMCYellow.TabStop = false;
    this.imgMCYellow.Visible = false;
    this.imgMRYellow.Image = (Image) Resources.yellow;
    this.imgMRYellow.Location = new Point(225, 257);
    this.imgMRYellow.Name = "imgMRYellow";
    this.imgMRYellow.Size = new Size(24, 26);
    this.imgMRYellow.TabIndex = 88;
    this.imgMRYellow.TabStop = false;
    this.imgMRYellow.Visible = false;
    this.imgAMRYellow.Image = (Image) Resources.yellow;
    this.imgAMRYellow.Location = new Point(291, 257);
    this.imgAMRYellow.Name = "imgAMRYellow";
    this.imgAMRYellow.Size = new Size(24, 26);
    this.imgAMRYellow.TabIndex = 87;
    this.imgAMRYellow.TabStop = false;
    this.imgAMRYellow.Visible = false;
    this.imgGKweakYellow.Image = (Image) Resources.weakYellow;
    this.imgGKweakYellow.Location = new Point(31 /*0x1F*/, 152);
    this.imgGKweakYellow.Name = "imgGKweakYellow";
    this.imgGKweakYellow.Size = new Size(24, 26);
    this.imgGKweakYellow.TabIndex = 86;
    this.imgGKweakYellow.TabStop = false;
    this.imgGKweakYellow.Visible = false;
    this.imgSWweakYellow.Image = (Image) Resources.weakYellow;
    this.imgSWweakYellow.Location = new Point(57, 152);
    this.imgSWweakYellow.Name = "imgSWweakYellow";
    this.imgSWweakYellow.Size = new Size(24, 26);
    this.imgSWweakYellow.TabIndex = 85;
    this.imgSWweakYellow.TabStop = false;
    this.imgSWweakYellow.Visible = false;
    this.imgDRweakYellow.Image = (Image) Resources.weakYellow;
    this.imgDRweakYellow.Location = new Point(94, 257);
    this.imgDRweakYellow.Name = "imgDRweakYellow";
    this.imgDRweakYellow.Size = new Size(24, 26);
    this.imgDRweakYellow.TabIndex = 84;
    this.imgDRweakYellow.TabStop = false;
    this.imgDRweakYellow.Visible = false;
    this.imgDCweakYellow.Image = (Image) Resources.weakYellow;
    this.imgDCweakYellow.Location = new Point(94, 152);
    this.imgDCweakYellow.Name = "imgDCweakYellow";
    this.imgDCweakYellow.Size = new Size(24, 26);
    this.imgDCweakYellow.TabIndex = 83;
    this.imgDCweakYellow.TabStop = false;
    this.imgDCweakYellow.Visible = false;
    this.imgDLweakYellow.Image = (Image) Resources.weakYellow;
    this.imgDLweakYellow.Location = new Point(94, 41);
    this.imgDLweakYellow.Name = "imgDLweakYellow";
    this.imgDLweakYellow.Size = new Size(24, 26);
    this.imgDLweakYellow.TabIndex = 82;
    this.imgDLweakYellow.TabStop = false;
    this.imgDLweakYellow.Visible = false;
    this.imgWBRweakYellow.Image = (Image) Resources.weakYellow;
    this.imgWBRweakYellow.Location = new Point(160 /*0xA0*/, 257);
    this.imgWBRweakYellow.Name = "imgWBRweakYellow";
    this.imgWBRweakYellow.Size = new Size(24, 26);
    this.imgWBRweakYellow.TabIndex = 81;
    this.imgWBRweakYellow.TabStop = false;
    this.imgWBRweakYellow.Visible = false;
    this.imgDMweakYellow.Image = (Image) Resources.weakYellow;
    this.imgDMweakYellow.Location = new Point(160 /*0xA0*/, 152);
    this.imgDMweakYellow.Name = "imgDMweakYellow";
    this.imgDMweakYellow.Size = new Size(24, 26);
    this.imgDMweakYellow.TabIndex = 80 /*0x50*/;
    this.imgDMweakYellow.TabStop = false;
    this.imgDMweakYellow.Visible = false;
    this.imgWBLweakYellow.Image = (Image) Resources.weakYellow;
    this.imgWBLweakYellow.Location = new Point(160 /*0xA0*/, 41);
    this.imgWBLweakYellow.Name = "imgWBLweakYellow";
    this.imgWBLweakYellow.Size = new Size(24, 26);
    this.imgWBLweakYellow.TabIndex = 79;
    this.imgWBLweakYellow.TabStop = false;
    this.imgWBLweakYellow.Visible = false;
    this.imgMLweakYellow.Image = (Image) Resources.weakYellow;
    this.imgMLweakYellow.Location = new Point(225, 41);
    this.imgMLweakYellow.Name = "imgMLweakYellow";
    this.imgMLweakYellow.Size = new Size(24, 26);
    this.imgMLweakYellow.TabIndex = 78;
    this.imgMLweakYellow.TabStop = false;
    this.imgMLweakYellow.Visible = false;
    this.imgMCweakYellow.Image = (Image) Resources.weakYellow;
    this.imgMCweakYellow.Location = new Point(225, 152);
    this.imgMCweakYellow.Name = "imgMCweakYellow";
    this.imgMCweakYellow.Size = new Size(24, 26);
    this.imgMCweakYellow.TabIndex = 77;
    this.imgMCweakYellow.TabStop = false;
    this.imgMCweakYellow.Visible = false;
    this.imgMRweakYellow.Image = (Image) Resources.weakYellow;
    this.imgMRweakYellow.Location = new Point(225, 257);
    this.imgMRweakYellow.Name = "imgMRweakYellow";
    this.imgMRweakYellow.Size = new Size(24, 26);
    this.imgMRweakYellow.TabIndex = 76;
    this.imgMRweakYellow.TabStop = false;
    this.imgMRweakYellow.Visible = false;
    this.imgAMRweakYellow.Image = (Image) Resources.weakYellow;
    this.imgAMRweakYellow.Location = new Point(291, 257);
    this.imgAMRweakYellow.Name = "imgAMRweakYellow";
    this.imgAMRweakYellow.Size = new Size(24, 26);
    this.imgAMRweakYellow.TabIndex = 75;
    this.imgAMRweakYellow.TabStop = false;
    this.imgAMRweakYellow.Visible = false;
    this.imgAMLweakYellow.Image = (Image) Resources.weakYellow;
    this.imgAMLweakYellow.Location = new Point(291, 41);
    this.imgAMLweakYellow.Name = "imgAMLweakYellow";
    this.imgAMLweakYellow.Size = new Size(24, 26);
    this.imgAMLweakYellow.TabIndex = 74;
    this.imgAMLweakYellow.TabStop = false;
    this.imgAMLweakYellow.Visible = false;
    this.imgAMCweakYellow.Image = (Image) Resources.weakYellow;
    this.imgAMCweakYellow.Location = new Point(291, 152);
    this.imgAMCweakYellow.Name = "imgAMCweakYellow";
    this.imgAMCweakYellow.Size = new Size(24, 26);
    this.imgAMCweakYellow.TabIndex = 73;
    this.imgAMCweakYellow.TabStop = false;
    this.imgAMCweakYellow.Visible = false;
    this.imgAMLOrange.Image = (Image) Resources.orange;
    this.imgAMLOrange.Location = new Point(291, 41);
    this.imgAMLOrange.Name = "imgAMLOrange";
    this.imgAMLOrange.Size = new Size(24, 26);
    this.imgAMLOrange.TabIndex = 60;
    this.imgAMLOrange.TabStop = false;
    this.imgAMLOrange.Visible = false;
    this.imgAMCOrange.Image = (Image) Resources.orange;
    this.imgAMCOrange.Location = new Point(291, 152);
    this.imgAMCOrange.Name = "imgAMCOrange";
    this.imgAMCOrange.Size = new Size(24, 26);
    this.imgAMCOrange.TabIndex = 59;
    this.imgAMCOrange.TabStop = false;
    this.imgAMCOrange.Visible = false;
    this.imgSTweakGreen.Image = (Image) Resources.weakGreen;
    this.imgSTweakGreen.Location = new Point(361, 152);
    this.imgSTweakGreen.Name = "imgSTweakGreen";
    this.imgSTweakGreen.Size = new Size(24, 26);
    this.imgSTweakGreen.TabIndex = 46;
    this.imgSTweakGreen.TabStop = false;
    this.imgSTweakGreen.Visible = false;
    this.imgAMLweakGreen.Image = (Image) Resources.weakGreen;
    this.imgAMLweakGreen.Location = new Point(291, 41);
    this.imgAMLweakGreen.Name = "imgAMLweakGreen";
    this.imgAMLweakGreen.Size = new Size(24, 26);
    this.imgAMLweakGreen.TabIndex = 45;
    this.imgAMLweakGreen.TabStop = false;
    this.imgAMLweakGreen.Visible = false;
    this.imgAMLYellow.Image = (Image) Resources.yellow;
    this.imgAMLYellow.Location = new Point(291, 41);
    this.imgAMLYellow.Name = "imgAMLYellow";
    this.imgAMLYellow.Size = new Size(24, 26);
    this.imgAMLYellow.TabIndex = 32 /*0x20*/;
    this.imgAMLYellow.TabStop = false;
    this.imgAMLYellow.Visible = false;
    this.imgAMCYellow.Image = (Image) Resources.yellow;
    this.imgAMCYellow.Location = new Point(291, 152);
    this.imgAMCYellow.Name = "imgAMCYellow";
    this.imgAMCYellow.Size = new Size(24, 26);
    this.imgAMCYellow.TabIndex = 31 /*0x1F*/;
    this.imgAMCYellow.TabStop = false;
    this.imgAMCYellow.Visible = false;
    this.imgSTYellow.Image = (Image) Resources.yellow;
    this.imgSTYellow.Location = new Point(361, 152);
    this.imgSTYellow.Name = "imgSTYellow";
    this.imgSTYellow.Size = new Size(24, 26);
    this.imgSTYellow.TabIndex = 19;
    this.imgSTYellow.TabStop = false;
    this.imgSTYellow.Visible = false;
    this.imgSTGreen.Image = (Image) Resources.green;
    this.imgSTGreen.Location = new Point(361, 152);
    this.imgSTGreen.Name = "imgSTGreen";
    this.imgSTGreen.Size = new Size(24, 26);
    this.imgSTGreen.TabIndex = 18;
    this.imgSTGreen.TabStop = false;
    this.imgSTGreen.Visible = false;
    this.imgAMCGreen.Image = (Image) Resources.green;
    this.imgAMCGreen.Location = new Point(291, 152);
    this.imgAMCGreen.Name = "imgAMCGreen";
    this.imgAMCGreen.Size = new Size(24, 26);
    this.imgAMCGreen.TabIndex = 17;
    this.imgAMCGreen.TabStop = false;
    this.imgAMCGreen.Visible = false;
    this.imgSTweakYellow.Image = (Image) Resources.weakYellow;
    this.imgSTweakYellow.Location = new Point(361, 152);
    this.imgSTweakYellow.Name = "imgSTweakYellow";
    this.imgSTweakYellow.Size = new Size(24, 26);
    this.imgSTweakYellow.TabIndex = 4;
    this.imgSTweakYellow.TabStop = false;
    this.imgSTweakYellow.Visible = false;
    this.imgAMCweakGreen.Image = (Image) Resources.weakGreen;
    this.imgAMCweakGreen.Location = new Point(291, 152);
    this.imgAMCweakGreen.Name = "imgAMCweakGreen";
    this.imgAMCweakGreen.Size = new Size(24, 26);
    this.imgAMCweakGreen.TabIndex = 2;
    this.imgAMCweakGreen.TabStop = false;
    this.imgAMCweakGreen.Visible = false;
    this.imgAMLGreen.Image = (Image) Resources.green;
    this.imgAMLGreen.Location = new Point(291, 41);
    this.imgAMLGreen.Name = "imgAMLGreen";
    this.imgAMLGreen.Size = new Size(24, 26);
    this.imgAMLGreen.TabIndex = 1;
    this.imgAMLGreen.TabStop = false;
    this.imgAMLGreen.Visible = false;
    this.imgSTOrange.Image = (Image) Resources.orange;
    this.imgSTOrange.Location = new Point(361, 152);
    this.imgSTOrange.Name = "imgSTOrange";
    this.imgSTOrange.Size = new Size(24, 26);
    this.imgSTOrange.TabIndex = 0;
    this.imgSTOrange.TabStop = false;
    this.imgSTOrange.Visible = false;
    this.tableLayoutPanel3.Anchor = AnchorStyles.Left;
    this.tableLayoutPanel3.BackColor = Color.White;
    this.tableLayoutPanel3.ColumnCount = 2;
    this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57f));
    this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43f));
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDST, 1, 14);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDAMR, 1, 13);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDAMC, 1, 12);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDAML, 1, 11);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDMR, 1, 10);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDMC, 1, 9);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDML, 1, 8);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDDM, 1, 7);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDWBR, 1, 6);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDWBL, 1, 5);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDDR, 1, 4);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDDC, 1, 3);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDDL, 1, 2);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDSW, 1, 1);
    this.tableLayoutPanel3.Controls.Add((Control) this.label49, 0, 14);
    this.tableLayoutPanel3.Controls.Add((Control) this.label33, 0, 0);
    this.tableLayoutPanel3.Controls.Add((Control) this.label37, 0, 1);
    this.tableLayoutPanel3.Controls.Add((Control) this.label36, 0, 2);
    this.tableLayoutPanel3.Controls.Add((Control) this.label38, 0, 3);
    this.tableLayoutPanel3.Controls.Add((Control) this.label39, 0, 4);
    this.tableLayoutPanel3.Controls.Add((Control) this.label40, 0, 5);
    this.tableLayoutPanel3.Controls.Add((Control) this.label41, 0, 6);
    this.tableLayoutPanel3.Controls.Add((Control) this.label42, 0, 7);
    this.tableLayoutPanel3.Controls.Add((Control) this.label43, 0, 8);
    this.tableLayoutPanel3.Controls.Add((Control) this.label44, 0, 9);
    this.tableLayoutPanel3.Controls.Add((Control) this.label45, 0, 10);
    this.tableLayoutPanel3.Controls.Add((Control) this.label46, 0, 11);
    this.tableLayoutPanel3.Controls.Add((Control) this.label47, 0, 12);
    this.tableLayoutPanel3.Controls.Add((Control) this.label48, 0, 13);
    this.tableLayoutPanel3.Controls.Add((Control) this.numUDGK, 1, 0);
    this.tableLayoutPanel3.ForeColor = Color.Black;
    this.tableLayoutPanel3.Location = new Point(3, 19);
    this.tableLayoutPanel3.Name = "tableLayoutPanel3";
    this.tableLayoutPanel3.RowCount = 16 /*0x10*/;
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 27f));
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel3.Size = new Size(264, 411);
    this.tableLayoutPanel3.TabIndex = 2;
    this.numUDST.Location = new Point(153, 381);
    this.numUDST.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDST.Name = "numUDST";
    this.numUDST.Size = new Size(56, 21);
    this.numUDST.TabIndex = 51;
    this.numUDST.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDST.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDAMR.Location = new Point(153, 354);
    this.numUDAMR.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDAMR.Name = "numUDAMR";
    this.numUDAMR.Size = new Size(56, 21);
    this.numUDAMR.TabIndex = 50;
    this.numUDAMR.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDAMR.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDAMC.Location = new Point(153, 327);
    this.numUDAMC.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDAMC.Name = "numUDAMC";
    this.numUDAMC.Size = new Size(56, 21);
    this.numUDAMC.TabIndex = 49;
    this.numUDAMC.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDAMC.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDAML.Location = new Point(153, 300);
    this.numUDAML.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDAML.Name = "numUDAML";
    this.numUDAML.Size = new Size(56, 21);
    this.numUDAML.TabIndex = 48 /*0x30*/;
    this.numUDAML.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDAML.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDMR.Location = new Point(153, 273);
    this.numUDMR.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDMR.Name = "numUDMR";
    this.numUDMR.Size = new Size(56, 21);
    this.numUDMR.TabIndex = 47;
    this.numUDMR.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDMR.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDMC.Location = new Point(153, 246);
    this.numUDMC.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDMC.Name = "numUDMC";
    this.numUDMC.Size = new Size(56, 21);
    this.numUDMC.TabIndex = 46;
    this.numUDMC.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDMC.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDML.Location = new Point(153, 219);
    this.numUDML.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDML.Name = "numUDML";
    this.numUDML.Size = new Size(56, 21);
    this.numUDML.TabIndex = 45;
    this.numUDML.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDML.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDDM.Location = new Point(153, 192 /*0xC0*/);
    this.numUDDM.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDDM.Name = "numUDDM";
    this.numUDDM.Size = new Size(56, 21);
    this.numUDDM.TabIndex = 44;
    this.numUDDM.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDDM.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDWBR.Location = new Point(153, 165);
    this.numUDWBR.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDWBR.Name = "numUDWBR";
    this.numUDWBR.Size = new Size(56, 21);
    this.numUDWBR.TabIndex = 43;
    this.numUDWBR.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDWBR.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDWBL.Location = new Point(153, 138);
    this.numUDWBL.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDWBL.Name = "numUDWBL";
    this.numUDWBL.Size = new Size(56, 21);
    this.numUDWBL.TabIndex = 42;
    this.numUDWBL.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDWBL.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDDR.Location = new Point(153, 111);
    this.numUDDR.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDDR.Name = "numUDDR";
    this.numUDDR.Size = new Size(56, 21);
    this.numUDDR.TabIndex = 41;
    this.numUDDR.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDDR.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDDC.Location = new Point(153, 84);
    this.numUDDC.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDDC.Name = "numUDDC";
    this.numUDDC.Size = new Size(56, 21);
    this.numUDDC.TabIndex = 40;
    this.numUDDC.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDDC.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDDL.Location = new Point(153, 57);
    this.numUDDL.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDDL.Name = "numUDDL";
    this.numUDDL.Size = new Size(56, 21);
    this.numUDDL.TabIndex = 39;
    this.numUDDL.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDDL.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.numUDSW.Location = new Point(153, 30);
    this.numUDSW.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDSW.Name = "numUDSW";
    this.numUDSW.Size = new Size(56, 21);
    this.numUDSW.TabIndex = 38;
    this.numUDSW.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDSW.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.label49.Anchor = AnchorStyles.Left;
    this.label49.AutoSize = true;
    this.label49.BackColor = Color.White;
    this.label49.Location = new Point(3, 385);
    this.label49.Name = "label49";
    this.label49.Size = new Size(38, 13);
    this.label49.TabIndex = 36;
    this.label49.Text = "Striker";
    this.label33.Anchor = AnchorStyles.Left;
    this.label33.AutoSize = true;
    this.label33.BackColor = Color.White;
    this.label33.Location = new Point(3, 7);
    this.label33.Name = "label33";
    this.label33.Size = new Size(61, 13);
    this.label33.TabIndex = 22;
    this.label33.Text = "Goalkeeper";
    this.label37.Anchor = AnchorStyles.Left;
    this.label37.AutoSize = true;
    this.label37.BackColor = Color.White;
    this.label37.Location = new Point(3, 34);
    this.label37.Name = "label37";
    this.label37.Size = new Size(49, 13);
    this.label37.TabIndex = 24;
    this.label37.Text = "Sweeper";
    this.label36.Anchor = AnchorStyles.Left;
    this.label36.AutoSize = true;
    this.label36.BackColor = Color.White;
    this.label36.Location = new Point(3, 61);
    this.label36.Name = "label36";
    this.label36.Size = new Size(74, 13);
    this.label36.TabIndex = 23;
    this.label36.Text = "Defender Left";
    this.label38.Anchor = AnchorStyles.Left;
    this.label38.AutoSize = true;
    this.label38.BackColor = Color.White;
    this.label38.Location = new Point(3, 88);
    this.label38.Name = "label38";
    this.label38.Size = new Size(88, 13);
    this.label38.TabIndex = 25;
    this.label38.Text = "Defender Centre";
    this.label39.Anchor = AnchorStyles.Left;
    this.label39.AutoSize = true;
    this.label39.BackColor = Color.White;
    this.label39.Location = new Point(3, 115);
    this.label39.Name = "label39";
    this.label39.Size = new Size(80 /*0x50*/, 13);
    this.label39.TabIndex = 26;
    this.label39.Text = "Defender Right";
    this.label40.Anchor = AnchorStyles.Left;
    this.label40.AutoSize = true;
    this.label40.BackColor = Color.White;
    this.label40.Location = new Point(3, 142);
    this.label40.Name = "label40";
    this.label40.Size = new Size(78, 13);
    this.label40.TabIndex = 27;
    this.label40.Text = "Wing Back Left";
    this.label41.Anchor = AnchorStyles.Left;
    this.label41.AutoSize = true;
    this.label41.BackColor = Color.White;
    this.label41.Location = new Point(3, 169);
    this.label41.Name = "label41";
    this.label41.Size = new Size(84, 13);
    this.label41.TabIndex = 28;
    this.label41.Text = "Wing Back Right";
    this.label42.Anchor = AnchorStyles.Left;
    this.label42.AutoSize = true;
    this.label42.BackColor = Color.White;
    this.label42.Location = new Point(3, 196);
    this.label42.Name = "label42";
    this.label42.Size = new Size(104, 13);
    this.label42.TabIndex = 29;
    this.label42.Text = "Defensive Midfielder";
    this.label43.Anchor = AnchorStyles.Left;
    this.label43.AutoSize = true;
    this.label43.BackColor = Color.White;
    this.label43.Location = new Point(3, 223);
    this.label43.Name = "label43";
    this.label43.Size = new Size(75, 13);
    this.label43.TabIndex = 30;
    this.label43.Text = "Midfielder Left";
    this.label44.Anchor = AnchorStyles.Left;
    this.label44.AutoSize = true;
    this.label44.BackColor = Color.White;
    this.label44.Location = new Point(3, 250);
    this.label44.Name = "label44";
    this.label44.Size = new Size(89, 13);
    this.label44.TabIndex = 31 /*0x1F*/;
    this.label44.Text = "Midfielder Centre";
    this.label45.Anchor = AnchorStyles.Left;
    this.label45.AutoSize = true;
    this.label45.BackColor = Color.White;
    this.label45.Location = new Point(3, 277);
    this.label45.Name = "label45";
    this.label45.Size = new Size(81, 13);
    this.label45.TabIndex = 32 /*0x20*/;
    this.label45.Text = "Midfielder Right";
    this.label46.Anchor = AnchorStyles.Left;
    this.label46.AutoSize = true;
    this.label46.BackColor = Color.White;
    this.label46.Location = new Point(3, 304);
    this.label46.Name = "label46";
    this.label46.Size = new Size(123, 13);
    this.label46.TabIndex = 33;
    this.label46.Text = "Attacking Midfielder Left";
    this.label47.Anchor = AnchorStyles.Left;
    this.label47.AutoSize = true;
    this.label47.BackColor = Color.White;
    this.label47.Location = new Point(3, 331);
    this.label47.Name = "label47";
    this.label47.Size = new Size(137, 13);
    this.label47.TabIndex = 34;
    this.label47.Text = "Attacking Midfielder Centre";
    this.label48.Anchor = AnchorStyles.Left;
    this.label48.AutoSize = true;
    this.label48.BackColor = Color.White;
    this.label48.Location = new Point(3, 358);
    this.label48.Name = "label48";
    this.label48.Size = new Size(129, 13);
    this.label48.TabIndex = 35;
    this.label48.Text = "Attacking Midfielder Right";
    this.numUDGK.Location = new Point(153, 3);
    this.numUDGK.Maximum = new Decimal(new int[4]
    {
      20,
      0,
      0,
      0
    });
    this.numUDGK.Name = "numUDGK";
    this.numUDGK.Size = new Size(56, 21);
    this.numUDGK.TabIndex = 37;
    this.numUDGK.ValueChanged += new EventHandler(this.pitchBuilder_Leave);
    this.numUDGK.Leave += new EventHandler(this.pitchBuilder_Leave);
    this.tabContracts.Controls.Add((Control) this.label25);
    this.tabContracts.Controls.Add((Control) this.dgvContracts);
    this.tabContracts.Location = new Point(4, 22);
    this.tabContracts.Name = "tabContracts";
    this.tabContracts.Padding = new Padding(3);
    this.tabContracts.Size = new Size(1032, 540);
    this.tabContracts.TabIndex = 2;
    this.tabContracts.Text = "Contracts";
    this.tabContracts.UseVisualStyleBackColor = true;
    this.label25.AutoSize = true;
    this.label25.ForeColor = Color.FromArgb(192 /*0xC0*/, 0, 0);
    this.label25.Location = new Point(6, 3);
    this.label25.Name = "label25";
    this.label25.Size = new Size(445, 13);
    this.label25.TabIndex = 2;
    this.label25.Text = "* WARNING: Changes to this tab are saved automatically without pressing ths Save button";
    this.dgvContracts.AllowUserToAddRows = false;
    this.dgvContracts.AllowUserToDeleteRows = false;
    this.dgvContracts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.dgvContracts.Columns.AddRange((DataGridViewColumn) this.clmContractTeam, (DataGridViewColumn) this.clmContractChangeTeam, (DataGridViewColumn) this.clmContractWage, (DataGridViewColumn) this.clmContractEndDate);
    gridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
    gridViewCellStyle14.BackColor = SystemColors.Window;
    gridViewCellStyle14.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 161);
    gridViewCellStyle14.ForeColor = Color.Black;
    gridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
    gridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
    gridViewCellStyle14.WrapMode = DataGridViewTriState.False;
    this.dgvContracts.DefaultCellStyle = gridViewCellStyle14;
    this.dgvContracts.Location = new Point(6, 19);
    this.dgvContracts.Name = "dgvContracts";
    this.dgvContracts.RowHeadersVisible = false;
    this.dgvContracts.Size = new Size(1020, 515);
    this.dgvContracts.TabIndex = 1;
    this.dgvContracts.CellContentClick += new DataGridViewCellEventHandler(this.dgvContracts_CellContentClick);
    this.clmContractTeam.DataPropertyName = "Team";
    this.clmContractTeam.HeaderText = "Team";
    this.clmContractTeam.Name = "clmContractTeam";
    this.clmContractTeam.ReadOnly = true;
    this.clmContractTeam.Resizable = DataGridViewTriState.True;
    this.clmContractTeam.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.clmContractTeam.Width = 200;
    this.clmContractChangeTeam.HeaderText = "";
    this.clmContractChangeTeam.Name = "clmContractChangeTeam";
    this.clmContractChangeTeam.Resizable = DataGridViewTriState.True;
    this.clmContractChangeTeam.SortMode = DataGridViewColumnSortMode.Automatic;
    this.clmContractChangeTeam.Text = "...";
    this.clmContractChangeTeam.UseColumnTextForButtonValue = true;
    this.clmContractChangeTeam.Visible = false;
    this.clmContractChangeTeam.Width = 24;
    this.clmContractWage.DataPropertyName = "Wage";
    this.clmContractWage.HeaderText = "Wage";
    this.clmContractWage.Name = "clmContractWage";
    this.clmContractWage.Width = 120;
    this.clmContractEndDate.DataPropertyName = "EndDate";
    this.clmContractEndDate.HeaderText = "EndDate";
    this.clmContractEndDate.Name = "clmContractEndDate";
    this.clmContractEndDate.Resizable = DataGridViewTriState.True;
    this.clmContractEndDate.SortMode = DataGridViewColumnSortMode.NotSortable;
    this.tabRelations.Controls.Add((Control) this.label26);
    this.tabRelations.Controls.Add((Control) this.dgvRelations);
    this.tabRelations.Location = new Point(4, 22);
    this.tabRelations.Name = "tabRelations";
    this.tabRelations.Padding = new Padding(3);
    this.tabRelations.Size = new Size(1032, 540);
    this.tabRelations.TabIndex = 1;
    this.tabRelations.Text = "Relations";
    this.tabRelations.UseVisualStyleBackColor = true;
    this.label26.AutoSize = true;
    this.label26.ForeColor = Color.FromArgb(192 /*0xC0*/, 0, 0);
    this.label26.Location = new Point(6, 3);
    this.label26.Name = "label26";
    this.label26.Size = new Size(445, 13);
    this.label26.TabIndex = 3;
    this.label26.Text = "* WARNING: Changes to this tab are saved automatically without pressing ths Save button";
    this.lblPersonName.AutoSize = true;
    this.lblPersonName.BackColor = Color.Transparent;
    this.lblPersonName.Font = new Font("Tahoma", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 161);
    this.lblPersonName.Location = new Point(15, 16 /*0x10*/);
    this.lblPersonName.Name = "lblPersonName";
    this.lblPersonName.Size = new Size(114, 23);
    this.lblPersonName.TabIndex = 1;
    this.lblPersonName.Text = "Club Name";
    this.lblPersonID.AutoSize = true;
    this.lblPersonID.BackColor = Color.Transparent;
    this.lblPersonID.Location = new Point(16 /*0x10*/, 39);
    this.lblPersonID.Name = "lblPersonID";
    this.lblPersonID.Size = new Size(18, 13);
    this.lblPersonID.TabIndex = 2;
    this.lblPersonID.Text = "ID";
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
    this.btnSaveChanges.Location = new Point(941, 12);
    this.btnSaveChanges.Name = "btnSaveChanges";
    this.btnSaveChanges.Size = new Size(107, 36);
    this.btnSaveChanges.TabIndex = 3;
    this.btnSaveChanges.Text = "Save";
    this.btnSaveChanges.UseVisualStyleBackColor = true;
    this.btnSaveChanges.Click += new EventHandler(this.btnSaveChanges_Click);
    this.btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.btnRefresh.FlatStyle = FlatStyle.Flat;
    this.btnRefresh.Location = new Point(941, 54);
    this.btnRefresh.Name = "btnRefresh";
    this.btnRefresh.Size = new Size(107, 36);
    this.btnRefresh.TabIndex = 4;
    this.btnRefresh.Text = "Refresh";
    this.btnRefresh.UseVisualStyleBackColor = true;
    this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);
    this.btnHeal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.btnHeal.FlatStyle = FlatStyle.Flat;
    this.btnHeal.Location = new Point(715, 54);
    this.btnHeal.Name = "btnHeal";
    this.btnHeal.Size = new Size(107, 36);
    this.btnHeal.TabIndex = 5;
    this.btnHeal.Text = "Heal";
    this.btnHeal.UseVisualStyleBackColor = true;
    this.btnHeal.Visible = false;
    this.btnHeal.Click += new EventHandler(this.btnHeal_Click);
    this.btnDestroy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.btnDestroy.FlatStyle = FlatStyle.Flat;
    this.btnDestroy.Location = new Point(828, 54);
    this.btnDestroy.Name = "btnDestroy";
    this.btnDestroy.Size = new Size(107, 36);
    this.btnDestroy.TabIndex = 6;
    this.btnDestroy.Text = "Destroy";
    this.btnDestroy.UseVisualStyleBackColor = true;
    this.btnDestroy.Visible = false;
    this.btnDestroy.Click += new EventHandler(this.btnDestroy_Click);
    this.butRemoveBans.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.butRemoveBans.FlatStyle = FlatStyle.Flat;
    this.butRemoveBans.Location = new Point(602, 54);
    this.butRemoveBans.Name = "butRemoveBans";
    this.butRemoveBans.Size = new Size(107, 36);
    this.butRemoveBans.TabIndex = 7;
    this.butRemoveBans.Text = "Remove Bans";
    this.butRemoveBans.UseVisualStyleBackColor = true;
    this.butRemoveBans.Click += new EventHandler(this.butRemoveBans_Click);
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(1064, 660);
    this.Controls.Add((Control) this.butRemoveBans);
    this.Controls.Add((Control) this.btnDestroy);
    this.Controls.Add((Control) this.btnHeal);
    this.Controls.Add((Control) this.btnRefresh);
    this.Controls.Add((Control) this.btnSaveChanges);
    this.Controls.Add((Control) this.lblPersonID);
    this.Controls.Add((Control) this.lblPersonName);
    this.Controls.Add((Control) this.tabControl1);
    this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 161);
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.Name = nameof (frmPerson);
    this.StartPosition = FormStartPosition.CenterParent;
    this.Text = "Club Information";
    this.Paint += new PaintEventHandler(this.frmPerson_Paint);
    ((ISupportInitialize) this.dgvRelations).EndInit();
    this.tabControl1.ResumeLayout(false);
    this.tabProfile.ResumeLayout(false);
    this.groupBox4.ResumeLayout(false);
    this.tableLayoutPanel7.ResumeLayout(false);
    this.tableLayoutPanel7.PerformLayout();
    this.flowLayoutPanel5.ResumeLayout(false);
    this.flowLayoutPanel5.PerformLayout();
    this.numHappiness.EndInit();
    this.numHappinessMax.EndInit();
    this.numSquadNumber.EndInit();
    this.groupBox3.ResumeLayout(false);
    this.tableLayoutPanel4.ResumeLayout(false);
    this.tableLayoutPanel4.PerformLayout();
    this.flowLayoutPanel1.ResumeLayout(false);
    this.flowLayoutPanel1.PerformLayout();
    this.numCurentMatchFitness.EndInit();
    this.numMaxMatchFitness.EndInit();
    this.flowLayoutPanel9.ResumeLayout(false);
    this.flowLayoutPanel9.PerformLayout();
    this.numCurrentJadeness.EndInit();
    this.numMaxJadeness.EndInit();
    this.flowLayoutPanel10.ResumeLayout(false);
    this.flowLayoutPanel10.PerformLayout();
    this.numCurrentFitness.EndInit();
    this.numMaxFitness.EndInit();
    this.groupBox2.ResumeLayout(false);
    this.tableLayoutPanel6.ResumeLayout(false);
    this.tableLayoutPanel6.PerformLayout();
    this.flowLayoutPanel8.ResumeLayout(false);
    this.flowLayoutPanel8.PerformLayout();
    this.numWorldRep.EndInit();
    this.numWordRepMax.EndInit();
    this.flowLayoutPanel6.ResumeLayout(false);
    this.flowLayoutPanel6.PerformLayout();
    this.numCurrentRep.EndInit();
    this.numCurrentRepMax.EndInit();
    this.flowLayoutPanel7.ResumeLayout(false);
    this.flowLayoutPanel7.PerformLayout();
    this.numHomeRep.EndInit();
    this.numHomeRepMax.EndInit();
    this.groupBox1.ResumeLayout(false);
    this.tableLayoutPanel5.ResumeLayout(false);
    this.tableLayoutPanel5.PerformLayout();
    this.numPA.EndInit();
    this.numCA.EndInit();
    this.tableLayoutPanel1.ResumeLayout(false);
    this.tblInformation.ResumeLayout(false);
    this.tblInformation.PerformLayout();
    this.flowLayoutPanel2.ResumeLayout(false);
    this.flowLayoutPanel2.PerformLayout();
    this.numLeftFoot.EndInit();
    this.numRightFoot.EndInit();
    this.flowLayoutPanel3.ResumeLayout(false);
    this.flowLayoutPanel3.PerformLayout();
    this.numHeight.EndInit();
    this.flowLayoutPanel4.ResumeLayout(false);
    this.flowLayoutPanel4.PerformLayout();
    this.numWeight.EndInit();
    ((ISupportInitialize) this.dgvTechnical).EndInit();
    ((ISupportInitialize) this.dgvMental).EndInit();
    ((ISupportInitialize) this.dgvPhysical).EndInit();
    ((ISupportInitialize) this.dgvHidden).EndInit();
    this.tabPositions.ResumeLayout(false);
    this.tableLayoutPanel2.ResumeLayout(false);
    this.panel1.ResumeLayout(false);
    ((ISupportInitialize) this.imgWBRweakGreen).EndInit();
    ((ISupportInitialize) this.imgGKGreen).EndInit();
    ((ISupportInitialize) this.imgSWGreen).EndInit();
    ((ISupportInitialize) this.imgDRGreen).EndInit();
    ((ISupportInitialize) this.imgDCGreen).EndInit();
    ((ISupportInitialize) this.imgDLGreen).EndInit();
    ((ISupportInitialize) this.imgWBRGreen).EndInit();
    ((ISupportInitialize) this.imgDMGreen).EndInit();
    ((ISupportInitialize) this.imgWBLGreen).EndInit();
    ((ISupportInitialize) this.imgMRGreen).EndInit();
    ((ISupportInitialize) this.imgMCGreen).EndInit();
    ((ISupportInitialize) this.imgMLGreen).EndInit();
    ((ISupportInitialize) this.imgAMRGreen).EndInit();
    ((ISupportInitialize) this.imgGKweakGreen).EndInit();
    ((ISupportInitialize) this.imgSWweakGreen).EndInit();
    ((ISupportInitialize) this.imgDRweakGreen).EndInit();
    ((ISupportInitialize) this.imgDCweakGreen).EndInit();
    ((ISupportInitialize) this.imgDLweakGreen).EndInit();
    ((ISupportInitialize) this.imgWMRweakGreen).EndInit();
    ((ISupportInitialize) this.imgDMweakGreen).EndInit();
    ((ISupportInitialize) this.imgWBLweakGreen).EndInit();
    ((ISupportInitialize) this.imgMRweakGreen).EndInit();
    ((ISupportInitialize) this.imgMCweakGreen).EndInit();
    ((ISupportInitialize) this.imgMLweakGreen).EndInit();
    ((ISupportInitialize) this.imgAMRweakGreen).EndInit();
    ((ISupportInitialize) this.imgGKOrange).EndInit();
    ((ISupportInitialize) this.imgSWOrange).EndInit();
    ((ISupportInitialize) this.imgDROrange).EndInit();
    ((ISupportInitialize) this.imgDCOrange).EndInit();
    ((ISupportInitialize) this.imgDLOrange).EndInit();
    ((ISupportInitialize) this.imgWBROrange).EndInit();
    ((ISupportInitialize) this.imgDMOrange).EndInit();
    ((ISupportInitialize) this.imgWBLOrange).EndInit();
    ((ISupportInitialize) this.imgMROrange).EndInit();
    ((ISupportInitialize) this.imgMCOrange).EndInit();
    ((ISupportInitialize) this.imgMLOrange).EndInit();
    ((ISupportInitialize) this.imgAMROrange).EndInit();
    ((ISupportInitialize) this.imgGKYellow).EndInit();
    ((ISupportInitialize) this.imgSWYellow).EndInit();
    ((ISupportInitialize) this.imgDRYellow).EndInit();
    ((ISupportInitialize) this.imgDCYellow).EndInit();
    ((ISupportInitialize) this.imgDLYellow).EndInit();
    ((ISupportInitialize) this.imgWBRYellow).EndInit();
    ((ISupportInitialize) this.imgDMYellow).EndInit();
    ((ISupportInitialize) this.imgWBLYellow).EndInit();
    ((ISupportInitialize) this.imgMLYellow).EndInit();
    ((ISupportInitialize) this.imgMCYellow).EndInit();
    ((ISupportInitialize) this.imgMRYellow).EndInit();
    ((ISupportInitialize) this.imgAMRYellow).EndInit();
    ((ISupportInitialize) this.imgGKweakYellow).EndInit();
    ((ISupportInitialize) this.imgSWweakYellow).EndInit();
    ((ISupportInitialize) this.imgDRweakYellow).EndInit();
    ((ISupportInitialize) this.imgDCweakYellow).EndInit();
    ((ISupportInitialize) this.imgDLweakYellow).EndInit();
    ((ISupportInitialize) this.imgWBRweakYellow).EndInit();
    ((ISupportInitialize) this.imgDMweakYellow).EndInit();
    ((ISupportInitialize) this.imgWBLweakYellow).EndInit();
    ((ISupportInitialize) this.imgMLweakYellow).EndInit();
    ((ISupportInitialize) this.imgMCweakYellow).EndInit();
    ((ISupportInitialize) this.imgMRweakYellow).EndInit();
    ((ISupportInitialize) this.imgAMRweakYellow).EndInit();
    ((ISupportInitialize) this.imgAMLweakYellow).EndInit();
    ((ISupportInitialize) this.imgAMCweakYellow).EndInit();
    ((ISupportInitialize) this.imgAMLOrange).EndInit();
    ((ISupportInitialize) this.imgAMCOrange).EndInit();
    ((ISupportInitialize) this.imgSTweakGreen).EndInit();
    ((ISupportInitialize) this.imgAMLweakGreen).EndInit();
    ((ISupportInitialize) this.imgAMLYellow).EndInit();
    ((ISupportInitialize) this.imgAMCYellow).EndInit();
    ((ISupportInitialize) this.imgSTYellow).EndInit();
    ((ISupportInitialize) this.imgSTGreen).EndInit();
    ((ISupportInitialize) this.imgAMCGreen).EndInit();
    ((ISupportInitialize) this.imgSTweakYellow).EndInit();
    ((ISupportInitialize) this.imgAMCweakGreen).EndInit();
    ((ISupportInitialize) this.imgAMLGreen).EndInit();
    ((ISupportInitialize) this.imgSTOrange).EndInit();
    this.tableLayoutPanel3.ResumeLayout(false);
    this.tableLayoutPanel3.PerformLayout();
    this.numUDST.EndInit();
    this.numUDAMR.EndInit();
    this.numUDAMC.EndInit();
    this.numUDAML.EndInit();
    this.numUDMR.EndInit();
    this.numUDMC.EndInit();
    this.numUDML.EndInit();
    this.numUDDM.EndInit();
    this.numUDWBR.EndInit();
    this.numUDWBL.EndInit();
    this.numUDDR.EndInit();
    this.numUDDC.EndInit();
    this.numUDDL.EndInit();
    this.numUDSW.EndInit();
    this.numUDGK.EndInit();
    this.tabContracts.ResumeLayout(false);
    this.tabContracts.PerformLayout();
    ((ISupportInitialize) this.dgvContracts).EndInit();
    this.tabRelations.ResumeLayout(false);
    this.tabRelations.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();
  }
}
