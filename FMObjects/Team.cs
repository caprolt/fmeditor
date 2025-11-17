// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.Team
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.Collections.Generic;
using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (TeamConverter))]
public class Team(int MemoryAddress) : GenericObject(MemoryAddress)
{
  private const short offClub = 16 /*0x10*/;
  private const short offTeamType = 28;
  private const short offPlayers = 40;
  private const short offStadium = 72;
  private const short offManager = 76;
  private const short offReputation = 108;
  private const short offMatchPeperation = 156;

  public short Reputation
  {
    get => MainProcess.ReadEncryptedShort2(this.memAddress + 108);
    set => MainProcess.WriteEncryptedShort2(this.memAddress + 108, value);
  }

  public Player[] Players
  {
    get
    {
      int num = (MainProcess.ReadInt(this.memAddress + 40 + 4) - MainProcess.ReadInt(this.memAddress + 40)) / 4;
      List<Player> playerList = new List<Player>();
      for (int index = 0; index < num; ++index)
      {
        int MemoryAddress = MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + 40) + index * 4) + 4;
        Player player = new Player(MemoryAddress);
        if (player.Type == PersonType.Player)
          playerList.Add(player);
        else if (new PlayerStaff(MemoryAddress).Type == PersonType.PlayerStaff)
          playerList.Add((Player) new PlayerStaff(MemoryAddress));
      }
      return playerList.ToArray();
    }
  }

  public FMEditorLive.MatchPreparation[] MatchPreparation
  {
    get
    {
      FMEditorLive.MatchPreparation[] matchPreparation = new FMEditorLive.MatchPreparation[3];
      for (int index = 0; index <= 2; ++index)
      {
        int MemoryAddress = MainProcess.ReadInt(MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + 156)) + index * 4);
        matchPreparation[index] = new FMEditorLive.MatchPreparation(MemoryAddress);
      }
      return matchPreparation;
    }
  }

  public Stadium Stadium
  {
    get
    {
      int MemoryAddress = MainProcess.ReadInt(this.memAddress + 72);
      return MemoryAddress > 0 ? new Stadium(MemoryAddress) : (Stadium) null;
    }
  }

  public override string Name => $"{this.Club.Name} ({this.TeamType.ToString()})";

  public Staff Manager
  {
    get
    {
      Staff manager = new Staff(MainProcess.ReadInt(this.memAddress + 76));
      if (manager.Type != PersonType.Staff)
        manager = (Staff) new Human(MainProcess.ReadInt(this.memAddress + 76));
      return manager;
    }
  }

  public Club Club => new Club(MainProcess.ReadInt(this.memAddress + 16 /*0x10*/));

  public TeamType TeamType => (TeamType) MainProcess.ReadByte(this.memAddress + 28);

  public byte TypeTypeNum => MainProcess.ReadByte(this.memAddress + 28);

  public override string ToString() => this.Name;
}
