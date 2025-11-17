// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.Player
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;
using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (PersonConverter))]
public class Player : Person
{
  private const short offPlayingAttributes = 140;
  private const short offInjuries = 216;
  private const short offFitness = 300;
  private const short offMatchFitness = 304;
  private const short offJadedness = 302;
  private const short offHomeReputation = 306;
  private const short offCurrentReputation = 308;
  private const short offWorldReputation = 310;
  private const short offCA = 312;
  private const short offPA = 314;
  private const short offWeight = 316;
  private const short offHeight = 318;
  private const short offDeclaredNation = 328;
  private const short offisBanned = 12;
  private const short offPreferedMoves = 480;
  private const short offValue = 252;
  private new int memAddress;

  public Player(int MemoryAddress)
    : this(MemoryAddress, MemoryAddress + 332)
  {
  }

  public Player(int MemoryAddress, int PersonMemoryAddress)
    : base(PersonMemoryAddress)
  {
    this.memAddress = MemoryAddress;
  }

  public ushort PlayerFlag => (ushort) MainProcess.ReadShort(this.memAddress);

  public short Weight
  {
    get => MainProcess.ReadShort(this.memAddress + 316);
    set => MainProcess.WriteShort(this.memAddress + 316, value);
  }

  public short Height
  {
    get => MainProcess.ReadShort(this.memAddress + 318);
    set => MainProcess.WriteShort(this.memAddress + 318, value);
  }

  public PlayingAttributes PlayingAttribute => new PlayingAttributes(this.memAddress + 140);

  public string PositionString => this.PlayingAttribute.Position;

  public string ShortPositionString => this.PlayingAttribute.ShortPosition;

  [Category("Physical")]
  public short MatchFitness
  {
    get => MainProcess.ReadShort(this.memAddress + 304);
    set => MainProcess.WriteShort(this.memAddress + 304, value);
  }

  [Category("Physical")]
  public short Fitness
  {
    get => MainProcess.ReadShort(this.memAddress + 300);
    set => MainProcess.WriteShort(this.memAddress + 300, value);
  }

  [Category("Physical")]
  public short Jadedness
  {
    get => MainProcess.ReadShort(this.memAddress + 302);
    set => MainProcess.WriteShort(this.memAddress + 302, value);
  }

  [Category("Physical")]
  public short Condition
  {
    get
    {
      return (short) Math.Min(((double) this.Fitness * 0.86 + (double) this.MatchFitness * 0.14) / 100.0, 100.0);
    }
  }

  [Category("Ability")]
  [System.ComponentModel.DisplayName("Current Ability")]
  public short CurrentAbility
  {
    get => MainProcess.ReadEncryptedShort(this.memAddress + 312);
    set => MainProcess.WriteEncryptedShort(this.memAddress + 312, value);
  }

  [Category("Ability")]
  [System.ComponentModel.DisplayName("Potential Ability")]
  public short PotentialAbility
  {
    get => MainProcess.ReadEncryptedShort3(this.memAddress + 314);
    set => MainProcess.WriteEncryptedShort3(this.memAddress + 314, value);
  }

  public int banNumber
  {
    get
    {
      int num1 = MainProcess.ReadInt(this.memAddress + 216);
      int num2 = MainProcess.ReadInt(num1 + 12);
      return (MainProcess.ReadInt(num1 + 12 + 4) - num2) / 4;
    }
  }

  [Category("Physical")]
  public bool isInjured
  {
    get
    {
      return MainProcess.ReadInt(this.memAddress + 216) != 0 && MainProcess.ReadArraySize(MainProcess.ReadInt(this.memAddress + 216)) > 0;
    }
  }

  public bool isBanned
  {
    get
    {
      int num1 = MainProcess.ReadInt(this.memAddress + 216);
      int num2 = MainProcess.ReadInt(num1 + 12);
      return this.banNumber != 0 && MainProcess.ReadArraySize(num1 + 12 + 4 - num2) / 4 > 0;
    }
  }

  [System.ComponentModel.DisplayName("Declared for Nation")]
  public bool declaredNation
  {
    get => MainProcess.ReadInt(this.memAddress + 328) == 1;
    set
    {
      if (!value)
        MainProcess.WriteByte(this.memAddress + 328, (byte) 0);
      else
        MainProcess.WriteByte(this.memAddress + 328, (byte) 1);
    }
  }

  public int playerValue
  {
    get => MainProcess.CurrencyManager.ToCurrency(MainProcess.ReadInt(this.memAddress + 252));
    set
    {
      MainProcess.WriteBalance(this.memAddress + 252, MainProcess.CurrencyManager.FromCurrency(value));
    }
  }

  public void removeBans()
  {
    int num1 = MainProcess.ReadInt(this.memAddress + 216);
    int num2 = MainProcess.ReadInt(num1 + 12);
    MainProcess.WriteInt(num1 + 12 + 4 - num2, 0);
  }

  public void Heal()
  {
    MainProcess.WriteInt(this.memAddress + 216, 0);
    this.Fitness = (short) 10000;
    this.MatchFitness = (short) 10000;
    this.Jadedness = (short) -500;
  }

  public void Destroy()
  {
    this.Fitness = (short) 1000;
    this.MatchFitness = (short) 1000;
    this.Jadedness = (short) 10000;
  }

  public override short CurrentReputation
  {
    get => MainProcess.ReadShort(this.memAddress + 308);
    set => MainProcess.WriteShort(this.memAddress + 308, value);
  }

  public override short HomeReputation
  {
    get => MainProcess.ReadShort(this.memAddress + 306);
    set => MainProcess.WriteShort(this.memAddress + 306, value);
  }

  public override short WorldReputation
  {
    get => MainProcess.ReadShort(this.memAddress + 310);
    set => MainProcess.WriteShort(this.memAddress + 310, value);
  }

  public static Player FromPerson(Person person) => new Player(person.PersonMemoryAddress - 332);
}
