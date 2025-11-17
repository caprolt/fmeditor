// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.Person
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;
using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (PersonConverter))]
[DefaultProperty("LastName")]
public class Person : GenericObject
{
  private short offBirthday = 44;
  private short offFirstName = 56;
  private short offLastName = 60;
  private short offNickName = 64 /*0x40*/;
  private short offDisplayName = 68;
  private short offNationality = 72;
  private short offRelations = 84;
  private short offContracts = 120;
  private short offTeam = 308;
  private short offPersonAttributes = 70;

  public Person(int MemoryAddress)
    : base(MemoryAddress)
  {
    this.memAddress = MemoryAddress;
    if (!(this.Type == PersonType.Player))
      return;
    this.offBirthday -= (short) 4;
    this.offFirstName -= (short) 4;
    this.offLastName -= (short) 4;
    this.offNickName -= (short) 4;
    this.offDisplayName -= (short) 4;
    this.offNationality -= (short) 4;
    this.offRelations -= (short) 4;
    this.offContracts -= (short) 4;
    this.offPersonAttributes -= (short) 4;
  }

  public ushort Flag => (ushort) MainProcess.ReadShort(this.memAddress);

  public PersonAttributes PersonAttributes
  {
    get => new PersonAttributes(this.memAddress + (int) this.offPersonAttributes);
  }

  [System.ComponentModel.DisplayName("First Name")]
  [Category("Information")]
  public string FirstName
  {
    get
    {
      int Address = MainProcess.ReadInt(this.memAddress + (int) this.offFirstName);
      return !PersonType.IsUnknown(this.Type) && Address > 0 ? MainProcess.ReadPersonName(Address) : "No";
    }
  }

  [Category("Information")]
  [System.ComponentModel.DisplayName("Last Name")]
  public string LastName
  {
    get
    {
      return !PersonType.IsUnknown(this.Type) ? MainProcess.ReadPersonName(MainProcess.ReadInt(this.memAddress + (int) this.offLastName)) : nameof (Person);
    }
  }

  [Category("Information")]
  [System.ComponentModel.DisplayName("Nick Name")]
  public string NickName
  {
    get
    {
      int Address = MainProcess.ReadInt(this.memAddress + (int) this.offNickName);
      return !PersonType.IsUnknown(this.Type) && Address > 0 ? MainProcess.ReadPersonName(Address) : "";
    }
  }

  private bool HasNickName => MainProcess.ReadInt(this.memAddress + (int) this.offNickName) > 0;

  [Category("Information")]
  public DateTime Birthday
  {
    get => MainProcess.ReadDate(this.memAddress + (int) this.offBirthday);
    set => MainProcess.WriteDate(this.memAddress + (int) this.offBirthday, value);
  }

  [Category("Information")]
  public byte Age
  {
    get
    {
      DateTime dateTime = MainProcess.CurrentDate();
      byte age = (byte) (dateTime.Year - this.Birthday.Year);
      if (this.Birthday > dateTime.AddYears((int) -age))
        --age;
      return age;
    }
  }

  [Category("Information")]
  public string CompleteName
  {
    get
    {
      if (!this.HasNickName)
        return $"{this.FirstName} {this.LastName}";
      return $"{this.FirstName} {this.LastName} {this.NickName}";
    }
  }

  public override string Name => this.CompleteName;

  [System.ComponentModel.DisplayName("Display Name")]
  [Category("Information")]
  public string DisplayName
  {
    get => this.HasNickName ? this.NickName : $"{this.LastName}, {this.FirstName}";
  }

  [Category("Information")]
  public Nation Nationality
  {
    get => new Nation(MainProcess.ReadInt(this.memAddress + (int) this.offNationality));
    set => MainProcess.WriteInt(this.memAddress + (int) this.offNationality, value.MemoryAddress);
  }

  [Category("Information")]
  public int NationalityAddress
  {
    get => MainProcess.ReadInt(this.memAddress + (int) this.offNationality);
    set => MainProcess.WriteInt(this.memAddress + (int) this.offNationality, value);
  }

  [Category("Contract")]
  public bool isClubContracted => this.Contracts != null && this.Contracts.Length > 0;

  [System.ComponentModel.DisplayName("Current Team")]
  [Category("Contract")]
  public Team CurrentTeam
  {
    get => this.isClubContracted ? this.Contracts[0].Team : (Team) null;
    set
    {
      if (!this.isClubContracted)
        return;
      MainProcess.WriteInt(this.memAddress + (int) this.offTeam, value.MemoryAddress);
    }
  }

  [System.ComponentModel.DisplayName("Current Club")]
  [Category("Contract")]
  public Club CurrentClub
  {
    get
    {
      if (!this.isClubContracted)
        return (Club) null;
      return this.CurrentTeam != null ? this.CurrentTeam.Club : (Club) null;
    }
  }

  public Kit TextKit
  {
    get
    {
      if (!this.isClubContracted)
        return this.Nationality.TextKit;
      return this.CurrentTeam != null ? this.CurrentTeam.Club.TextKit : this.Nationality.TextKit;
    }
  }

  [Category("Data")]
  public int PersonMemoryAddress => this.memAddress;

  public PersonType Type => (PersonType) this.Flag;

  public override string ToString() => $"{this.FirstName} {this.LastName}";

  private int RelationsCount
  {
    get
    {
      return (MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + (int) this.offRelations) + 4) - MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + (int) this.offRelations))) / 12;
    }
  }

  public Relation[] Relations
  {
    get
    {
      Relation[] relations = new Relation[this.RelationsCount];
      for (int index = 0; index < relations.Length; ++index)
        relations[index] = new Relation(MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + (int) this.offRelations)) + index * 12);
      return relations;
    }
  }

  private int ContractCount
  {
    get => MainProcess.ReadInt(this.memAddress + (int) this.offContracts) <= 0 ? 0 : 1;
  }

  public Contract[] Contracts
  {
    get
    {
      if (this.ContractCount <= 0)
        return (Contract[]) null;
      Contract[] contracts = new Contract[this.ContractCount];
      contracts[0] = new Contract(MainProcess.ReadInt(this.memAddress + (int) this.offContracts));
      return contracts;
    }
  }

  [Category("Reputation")]
  [System.ComponentModel.DisplayName("Home Reputation")]
  public virtual short HomeReputation { get; set; }

  [Category("Reputation")]
  [System.ComponentModel.DisplayName("Current Reputation")]
  public virtual short CurrentReputation { get; set; }

  [System.ComponentModel.DisplayName("World Reputation")]
  [Category("Reputation")]
  public virtual short WorldReputation { get; set; }
}
