// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.MainProcess
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

#nullable disable
namespace FMEditorLive.FMObjects;

public static class MainProcess
{
  private static IntPtr GameProcess;
  private static int MainVersionAddress;
  private static int GameIDAddress;
  private static int DateAddress;
  private static int BaseAddress;
  private static int ClubsArrayAddress;
  private static int NationsArrayAddress;
  private static int PersonsArrayAddress;
  private static int StadiumsArrayAddress;
  private static int TeamsArrayAddress;
  private static int ContinentsArrayAddress;
  private static int CitiesArrayAddress;
  private static int CompetitionsArrayAddress;
  private static int RegionsArrayAddress;
  private static int AgreementsArrayAddress;
  public static Club[] Clubs;
  public static Nation[] Nations;
  public static Team[] Teams;
  public static Stadium[] Stadiums;
  public static int GameID;

  [DllImport("kernel32.dll")]
  public static extern IntPtr OpenProcess(
    uint dwDesiredAccess,
    int bInheritHandle,
    uint dwProcessId);

  [DllImport("kernel32.dll")]
  private static extern bool ReadProcessMemory(
    IntPtr hProcess,
    IntPtr lpBaseAddress,
    [Out] byte[] lpBuffer,
    int dwSize,
    out int lpNumberOfBytesRead);

  [DllImport("kernel32.dll")]
  private static extern bool ReadProcessMemory(
    IntPtr hProcess,
    IntPtr lpBaseAddress,
    IntPtr lpBuffer,
    int dwSize,
    out int lpNumberOfBytesRead);

  [DllImport("kernel32.dll")]
  private static extern bool WriteProcessMemory(
    IntPtr hProcess,
    IntPtr lpBaseAddress,
    byte[] lpBuffer,
    uint nSize,
    out UIntPtr lpNumberOfBytesWritten);

  public static FMEditorLive.Framework.CurrencyManager CurrencyManager { get; private set; }

  public static List<Person> Persons { get; private set; }

  public static void LoadGame(ProgressBar prgLoadProgress)
  {
    Process process;
    try
    {
      process = Process.GetProcessesByName("fm")[0];
      process.MainModule.BaseAddress.ToInt32();
    }
    catch
    {
      throw new Exception("Football Manager isn't running!");
    }
    FileVersionInfo fileVersionInfo = process.MainModule.FileVersionInfo;
    string fileDescription = fileVersionInfo.FileDescription;
    int int32 = Convert.ToInt32(fileDescription.Substring(fileDescription.LastIndexOf('f') + 1));
    if (fileVersionInfo.ProductMajorPart != 14 || fileVersionInfo.ProductMinorPart != 3 || fileVersionInfo.ProductBuildPart != 0 && fileVersionInfo.ProductBuildPart != 1)
      throw new Exception("This version of FM Editor Live only supports 14.3.0 and 14.3.1!");
    if (int32 == 474125)
    {
      MainProcess.MainVersionAddress = 26774932;
      MainProcess.GameIDAddress = 38537220;
      MainProcess.DateAddress = 38571628;
      PersonType.Player = new PersonType((ushort) 53508);
      PersonType.PlayerStaff = new PersonType((ushort) 16084);
      PersonType.Staff = new PersonType((ushort) 60268);
      PersonType.Human = new PersonType((ushort) 24716);
    }
    else
    {
      if (int32 != 487696)
        throw new Exception("Your Football Manager build is not supported. Visit www.fmscout.com (http://www.fmscout.com/q-8393-FM-Analyzer.html) and help us to fix this!");
      MainProcess.MainVersionAddress = 27553988;
      MainProcess.GameIDAddress = 38545420;
      MainProcess.DateAddress = 38579828;
      PersonType.Player = new PersonType((ushort) 62572);
      PersonType.PlayerStaff = new PersonType((ushort) 24812);
      PersonType.Staff = new PersonType((ushort) 3724);
      PersonType.Human = new PersonType((ushort) 33876);
    }
    MainProcess.BaseAddress = process.MainModule.BaseAddress.ToInt32();
    MainProcess.GameProcess = MainProcess.OpenProcess(2035711U, 1, (uint) process.Id);
    MainProcess.CurrentDate();
    MainProcess.ClubsArrayAddress = MainProcess.ReadInt(MainProcess.GimmeArray(28));
    MainProcess.NationsArrayAddress = MainProcess.ReadInt(MainProcess.GimmeArray(100));
    MainProcess.PersonsArrayAddress = MainProcess.ReadInt(MainProcess.GimmeArray(108));
    MainProcess.StadiumsArrayAddress = MainProcess.ReadInt(MainProcess.GimmeArray(140));
    MainProcess.TeamsArrayAddress = MainProcess.ReadInt(MainProcess.GimmeArray(164));
    MainProcess.ContinentsArrayAddress = MainProcess.ReadInt(MainProcess.GimmeArray(44));
    MainProcess.CitiesArrayAddress = MainProcess.ReadInt(MainProcess.GimmeArray(20));
    MainProcess.CompetitionsArrayAddress = MainProcess.ReadInt(MainProcess.GimmeArray(36));
    MainProcess.RegionsArrayAddress = MainProcess.ReadInt(MainProcess.GimmeArray(124));
    MainProcess.AgreementsArrayAddress = MainProcess.ReadInt(MainProcess.GimmeArray(196));
    int length1 = MainProcess.ReadArraySize(MainProcess.GimmeArray(28));
    int length2 = MainProcess.ReadArraySize(MainProcess.GimmeArray(100));
    int num = MainProcess.ReadArraySize(MainProcess.GimmeArray(108));
    int length3 = MainProcess.ReadArraySize(MainProcess.GimmeArray(140));
    int length4 = MainProcess.ReadArraySize(MainProcess.GimmeArray(164));
    MainProcess.ReadArraySize(MainProcess.GimmeArray(44));
    MainProcess.ReadArraySize(MainProcess.GimmeArray(20));
    MainProcess.ReadArraySize(MainProcess.GimmeArray(36));
    MainProcess.ReadArraySize(MainProcess.GimmeArray(124));
    MainProcess.ReadArraySize(MainProcess.GimmeArray(196));
    if (MainProcess.ClubsArrayAddress == 0)
      throw new Exception("No game loaded?");
    MainProcess.Clubs = new Club[length1];
    int clubsArrayAddress = MainProcess.ClubsArrayAddress;
    for (int index = 0; index < MainProcess.Clubs.Length; ++index)
    {
      MainProcess.Clubs[index] = new Club(MainProcess.ReadInt(clubsArrayAddress));
      clubsArrayAddress += 4;
    }
    MainProcess.Nations = new Nation[length2];
    int nationsArrayAddress = MainProcess.NationsArrayAddress;
    for (int index = 0; index < MainProcess.Nations.Length; ++index)
    {
      MainProcess.Nations[index] = new Nation(MainProcess.ReadInt(nationsArrayAddress));
      nationsArrayAddress += 4;
    }
    MainProcess.Teams = new Team[length4];
    int teamsArrayAddress = MainProcess.TeamsArrayAddress;
    for (int index = 0; index < MainProcess.Teams.Length; ++index)
    {
      MainProcess.Teams[index] = new Team(MainProcess.ReadInt(teamsArrayAddress));
      teamsArrayAddress += 4;
    }
    MainProcess.Stadiums = new Stadium[length3];
    int stadiumsArrayAddress = MainProcess.StadiumsArrayAddress;
    for (int index = 0; index < MainProcess.Stadiums.Length; ++index)
    {
      MainProcess.Stadiums[index] = new Stadium(MainProcess.ReadInt(stadiumsArrayAddress));
      stadiumsArrayAddress += 4;
    }
    MainProcess.Persons = new List<Person>();
    int personsArrayAddress = MainProcess.PersonsArrayAddress;
    for (int index = 0; index < num; ++index)
    {
      MainProcess.ReadInt(personsArrayAddress);
      PersonType personType = (PersonType) (ushort) MainProcess.ReadShort(MainProcess.ReadInt(personsArrayAddress));
      if (personType == PersonType.Player)
        MainProcess.Persons.Add((Person) Player.FromPerson(new Person(MainProcess.ReadInt(personsArrayAddress))));
      else if (personType == PersonType.Staff)
        MainProcess.Persons.Add((Person) Staff.FromPerson(new Person(MainProcess.ReadInt(personsArrayAddress))));
      else if (personType == PersonType.PlayerStaff)
        MainProcess.Persons.Add((Person) PlayerStaff.FromPerson(new Person(MainProcess.ReadInt(personsArrayAddress))));
      else if (personType == PersonType.Human)
        MainProcess.Persons.Add((Person) Staff.FromPerson(new Person(MainProcess.ReadInt(personsArrayAddress))));
      personsArrayAddress += 4;
    }
    MainProcess.CurrencyManager = new FMEditorLive.Framework.CurrencyManager();
  }

  public static int GimmeArray(int offset)
  {
    int num1 = MainProcess.ReadInt(MainProcess.ReadInt(MainProcess.BaseAddress + MainProcess.MainVersionAddress));
    int num2 = MainProcess.ReadInt((MainProcess.ReadInt(num1 + offset + 4) ^ MainProcess.ReadInt(num1 + offset)) + 84);
    MainProcess.GameID = MainProcess.ReadInt(MainProcess.BaseAddress + MainProcess.GameIDAddress);
    return num2;
  }

  public static int ReadArraySize(int ArrayPositionAddress)
  {
    return (MainProcess.ReadInt(ArrayPositionAddress + 4) - MainProcess.ReadInt(ArrayPositionAddress)) / 4;
  }

  public static DateTime ReadDate(int Address)
  {
    try
    {
      int num = (int) MainProcess.ReadShort(Address);
      DateTime dateTime = new DateTime((int) MainProcess.ReadShort(Address + 2), 1, 1);
      dateTime = dateTime.AddDays((double) num);
      return dateTime;
    }
    catch
    {
      return DateTime.Now;
    }
  }

  public static void WriteDate(int Address, DateTime Value)
  {
    MainProcess.WriteShort(Address, (short) (Value.DayOfYear - 1));
    MainProcess.WriteShort(Address + 2, (short) Value.Year);
  }

  public static string RemoveNonSpacing(string input)
  {
    return new string(input.Normalize(NormalizationForm.FormD).Where<char>((Func<char, bool>) (c => char.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)).ToArray<char>());
  }

  public static DateTime CurrentDate()
  {
    return MainProcess.ReadDate(MainProcess.BaseAddress + MainProcess.DateAddress);
  }

  public static List<Club> FindClub(string SearchClause)
  {
    if (MainProcess.ClubsArrayAddress != MainProcess.GimmeArray(28))
      MainProcess.LoadGame(new ProgressBar());
    List<Club> club = new List<Club>();
    for (int index = 0; index < MainProcess.Clubs.Length; ++index)
    {
      if (MainProcess.RemoveNonSpacing(MainProcess.Clubs[index].Name).ToLower().Contains(SearchClause.ToLower()))
        club.Add(MainProcess.Clubs[index]);
    }
    return club;
  }

  public static List<Team> FindTeam(string SearchClause)
  {
    if (MainProcess.ClubsArrayAddress != MainProcess.GimmeArray(164))
      MainProcess.LoadGame(new ProgressBar());
    List<Team> team = new List<Team>();
    for (int index = 0; index < MainProcess.Clubs.Length; ++index)
    {
      if (MainProcess.RemoveNonSpacing(MainProcess.Teams[index].Name).ToLower().Contains(SearchClause.ToLower()))
        team.Add(MainProcess.Teams[index]);
    }
    return team;
  }

  public static List<Nation> FindNation(string SearchClause)
  {
    if (MainProcess.NationsArrayAddress != MainProcess.GimmeArray(100))
      MainProcess.LoadGame(new ProgressBar());
    List<Nation> nation = new List<Nation>();
    for (int index = 0; index < MainProcess.Nations.Length; ++index)
    {
      if (MainProcess.RemoveNonSpacing(MainProcess.Nations[index].Name).ToLower().Contains(SearchClause.ToLower()))
        nation.Add(MainProcess.Nations[index]);
    }
    return nation;
  }

  public static List<Person> FindPerson(string SearchClause)
  {
    if (MainProcess.PersonsArrayAddress != MainProcess.GimmeArray(108))
      MainProcess.LoadGame(new ProgressBar());
    List<Person> person = new List<Person>();
    for (int index = 0; index < MainProcess.Persons.Count; ++index)
    {
      try
      {
        if (MainProcess.RemoveNonSpacing(MainProcess.Persons[index].CompleteName).ToLower().Contains(SearchClause.ToLower()))
          person.Add(MainProcess.Persons[index]);
      }
      catch (Exception ex)
      {
        int num = (int) MessageBox.Show(string.Format("Problem on personID {0} with flag {1:x}: {1}", (object) MainProcess.Persons[index].ID, (object) MainProcess.Persons[index].Flag, (object) ex.Message.ToString()));
      }
    }
    return person;
  }

  public static List<Person> FindPersonExact(string SearchClause)
  {
    if (MainProcess.PersonsArrayAddress != MainProcess.GimmeArray(108))
      MainProcess.LoadGame(new ProgressBar());
    List<Person> personExact = new List<Person>();
    for (int index = 0; index < MainProcess.Persons.Count; ++index)
    {
      try
      {
        if (MainProcess.RemoveNonSpacing(MainProcess.Persons[index].CompleteName).ToLower().Equals(SearchClause.ToLower()))
          personExact.Add(MainProcess.Persons[index]);
      }
      catch
      {
        int num = (int) MessageBox.Show($"Problem on personID {MainProcess.Persons[index].ID} with flag {MainProcess.Persons[index].Flag:x}");
      }
    }
    return personExact;
  }

  public static List<Stadium> FindStadium(string SearchClause)
  {
    if (MainProcess.StadiumsArrayAddress != MainProcess.GimmeArray(140))
      MainProcess.LoadGame(new ProgressBar());
    List<Stadium> stadium = new List<Stadium>();
    for (int index = 0; index < MainProcess.Stadiums.Length; ++index)
    {
      if (MainProcess.RemoveNonSpacing(MainProcess.Stadiums[index].Name).ToLower().Contains(SearchClause.ToLower()))
        stadium.Add(MainProcess.Stadiums[index]);
    }
    return stadium;
  }

  public static List<Person> FindPerson(Dictionary<string, object> Filters)
  {
    if (MainProcess.PersonsArrayAddress != MainProcess.GimmeArray(108))
      MainProcess.LoadGame(new ProgressBar());
    List<Person> person = new List<Person>();
    for (int index = 0; index < MainProcess.Persons.Count; ++index)
    {
      try
      {
        bool flag = false;
        foreach (KeyValuePair<string, object> filter in Filters)
        {
          if (!MainProcess.CompareValue((object) MainProcess.Persons[index], filter.Key, filter.Value))
            flag = true;
        }
        if (!flag)
          person.Add(MainProcess.Persons[index]);
      }
      catch
      {
        int num = (int) MessageBox.Show($"Problem on personID {MainProcess.Persons[index].ID} with flag {MainProcess.Persons[index].Flag:x}");
      }
    }
    return person;
  }

  public static bool CompareValue(object Obj, string PropertyName, object CompareValue)
  {
    string[] strArray = PropertyName.Split('.');
    object obj = Obj;
    for (int index = 0; index < strArray.Length; ++index)
    {
      if (obj == null)
        return false;
      obj = obj.GetType().GetProperty(strArray[index]).GetValue(obj, (object[]) null);
    }
    if (!(obj.GetType() == typeof (string)))
    {
      if (!(CompareValue.GetType() == typeof (string)))
      {
        try
        {
          return obj == CompareValue;
        }
        catch
        {
          return false;
        }
      }
    }
    return obj.ToString().ToUpper().Contains(CompareValue.ToString().ToUpper());
  }

  public static object GetValue(object Obj, string PropertyName)
  {
    string[] strArray = PropertyName.Split('.');
    object obj = Obj;
    for (int index = 0; index < strArray.Length; ++index)
    {
      if (obj == null)
        return (object) "-";
      try
      {
        obj = obj.GetType().GetProperty(strArray[index]).GetValue(obj, (object[]) null);
      }
      catch
      {
        return (object) "NO PROPERTY";
      }
    }
    return obj;
  }

  public static Person GetPerson(int ID)
  {
    for (int index = 0; index < MainProcess.Persons.Count; ++index)
    {
      if (MainProcess.Persons[index].ID == ID)
        return MainProcess.Persons[index];
    }
    throw new Exception("Person not found");
  }

  public static Club GetClub(int SearchID)
  {
    for (int index = 0; index < MainProcess.Clubs.Length; ++index)
    {
      if (MainProcess.Clubs[index].ID == SearchID)
        return MainProcess.Clubs[index];
    }
    throw new Exception("Club not found");
  }

  public static Nation GetNation(int SearchID)
  {
    for (int index = 0; index < MainProcess.Nations.Length; ++index)
    {
      if (MainProcess.Nations[index].ID == SearchID)
        return MainProcess.Nations[index];
    }
    throw new Exception("Nation not found");
  }

  public static Stadium GetStadium(int SearchID)
  {
    for (int index = 0; index < MainProcess.Stadiums.Length; ++index)
    {
      if (MainProcess.Stadiums[index].ID == SearchID)
        return MainProcess.Stadiums[index];
    }
    throw new Exception("Stadium not found");
  }

  public static int ReadInt(int Address)
  {
    try
    {
      byte[] lpBuffer = new byte[4];
      if (!MainProcess.ReadProcessMemory(MainProcess.GameProcess, (IntPtr) Address, lpBuffer, 4, out int _))
        throw new Exception("Could not read from memory!");
      return BitConverter.ToInt32(lpBuffer, 0);
    }
    catch
    {
      return 0;
    }
  }

  public static bool WriteInt(int Address, int Value)
  {
    byte[] bytes = BitConverter.GetBytes(Value);
    return MainProcess.WriteProcessMemory(MainProcess.GameProcess, (IntPtr) Address, bytes, 4U, out UIntPtr _);
  }

  public static short ReadShort(int Address)
  {
    try
    {
      byte[] lpBuffer = new byte[2];
      MainProcess.ReadProcessMemory(MainProcess.GameProcess, (IntPtr) Address, lpBuffer, 2, out int _);
      return BitConverter.ToInt16(lpBuffer, 0);
    }
    catch
    {
      return 0;
    }
  }

  public static bool WriteShort(int Address, short Value)
  {
    byte[] bytes = BitConverter.GetBytes(Value);
    return MainProcess.WriteProcessMemory(MainProcess.GameProcess, (IntPtr) Address, bytes, 2U, out UIntPtr _);
  }

  public static byte ReadByte(int Address)
  {
    try
    {
      byte[] lpBuffer = new byte[1];
      MainProcess.ReadProcessMemory(MainProcess.GameProcess, (IntPtr) Address, lpBuffer, 1, out int _);
      return lpBuffer[0];
    }
    catch
    {
      return 0;
    }
  }

  public static bool WriteByte(int Address, byte Value)
  {
    byte[] bytes = BitConverter.GetBytes((short) Value);
    return MainProcess.WriteProcessMemory(MainProcess.GameProcess, (IntPtr) Address, bytes, 1U, out UIntPtr _);
  }

  public static Color ReadColor(int Address)
  {
    try
    {
      byte[] lpBuffer = new byte[4];
      MainProcess.ReadProcessMemory(MainProcess.GameProcess, (IntPtr) Address, lpBuffer, 4, out int _);
      return Color.FromArgb((int) lpBuffer[3], (int) lpBuffer[2], (int) lpBuffer[1], (int) lpBuffer[0]);
    }
    catch
    {
      return Color.Black;
    }
  }

  public static bool WriteColor(int Address, Color value)
  {
    return MainProcess.WriteInt(Address, value.ToArgb());
  }

  public static string ReadString(int Address)
  {
    try
    {
      byte[] lpBuffer = new byte[2];
      int lpNumberOfBytesRead;
      MainProcess.ReadProcessMemory(MainProcess.GameProcess, (IntPtr) (Address + 1), lpBuffer, 2, out lpNumberOfBytesRead);
      int dwSize = (int) BitConverter.ToInt16(lpBuffer, 0) * 2;
      byte[] numArray = new byte[dwSize];
      MainProcess.ReadProcessMemory(MainProcess.GameProcess, (IntPtr) (Address + 4), numArray, dwSize, out lpNumberOfBytesRead);
      return Encoding.Unicode.GetString(numArray);
    }
    catch
    {
      return string.Empty;
    }
  }

  public static bool WriteString(int Address, string Value)
  {
    byte[] lpBuffer = new byte[2];
    MainProcess.ReadProcessMemory(MainProcess.GameProcess, (IntPtr) (Address + 1), lpBuffer, 2, out int _);
    int nSize = (int) BitConverter.ToInt16(lpBuffer, 0) * 2;
    byte[] numArray = new byte[nSize];
    if (nSize < Encoding.Unicode.GetBytes(Value).Length)
      Encoding.Unicode.GetBytes(Value, 0, nSize / 2, numArray, 0);
    else
      numArray = Encoding.Unicode.GetBytes(Value);
    return MainProcess.WriteProcessMemory(MainProcess.GameProcess, (IntPtr) (Address + 4), numArray, (uint) nSize, out UIntPtr _);
  }

  public static string ReadPersonName(int Address)
  {
    try
    {
      byte[] lpBuffer = new byte[2];
      Address = MainProcess.ReadInt(Address + 12);
      int lpNumberOfBytesRead;
      MainProcess.ReadProcessMemory(MainProcess.GameProcess, (IntPtr) (Address + 1), lpBuffer, 2, out lpNumberOfBytesRead);
      int dwSize = (int) BitConverter.ToInt16(lpBuffer, 0) * 2;
      byte[] numArray = new byte[dwSize];
      MainProcess.ReadProcessMemory(MainProcess.GameProcess, (IntPtr) (Address + 4), numArray, dwSize, out lpNumberOfBytesRead);
      return Encoding.Unicode.GetString(numArray);
    }
    catch
    {
      return string.Empty;
    }
  }

  public static int ReadBalance(int FinancesAddress)
  {
    try
    {
      int bits = FinancesAddress & 31 /*0x1F*/;
      return (int) ~MainProcess.rol(MainProcess.rol((uint) MainProcess.ReadInt(FinancesAddress), bits) ^ 85136142U, 9);
    }
    catch
    {
      return 0;
    }
  }

  public static bool WriteBalance(int FinancesAddress, int NewBalance)
  {
    uint num1 = (uint) NewBalance;
    int bits = FinancesAddress & 31 /*0x1F*/;
    uint num2 = MainProcess.ror(MainProcess.ror(~num1, 9) ^ 85136142U, bits);
    return MainProcess.WriteInt(FinancesAddress, (int) num2);
  }

  public static int ReadCapacity(int CapacityAddress)
  {
    int bits = CapacityAddress & 31 /*0x1F*/;
    return (int) ~MainProcess.ror(~(MainProcess.rol((uint) MainProcess.ReadInt(CapacityAddress), bits) ^ 4209831153U), 23);
  }

  public static bool WriteCapacity(int CapacityAddress, int NewCapacity)
  {
    uint num1 = (uint) NewCapacity;
    int bits = CapacityAddress & 31 /*0x1F*/;
    uint num2 = MainProcess.ror(~MainProcess.rol(~num1, 23) ^ 4209831153U, bits);
    return MainProcess.WriteInt(CapacityAddress, (int) num2);
  }

  public static short ReadEncryptedShort(int ReputationAddress)
  {
    int bits = ReputationAddress & 15;
    return (short) (ushort) MainProcess.ror_short((uint) (ushort) ((uint) (ushort) MainProcess.ror_short((uint) (ushort) ((uint) (ushort) MainProcess.ror_short((uint) (ushort) MainProcess.ReadShort(ReputationAddress), bits) ^ 19263U), 11) ^ (uint) ushort.MaxValue), 12);
  }

  public static bool WriteEncryptedShort(int ReputationAddress, short newrep)
  {
    int bits = ReputationAddress & 15;
    ushort num = (ushort) MainProcess.rol_short((uint) (ushort) ((uint) (ushort) MainProcess.rol_short((uint) (ushort) ((uint) (ushort) MainProcess.rol_short((uint) (ushort) newrep, 12) ^ (uint) ushort.MaxValue), 11) ^ 19263U), bits);
    return MainProcess.WriteShort(ReputationAddress, (short) num);
  }

  public static short ReadEncryptedShort2(int ReputationAddress)
  {
    int bits = ReputationAddress & 15;
    return (short) ~(ushort) MainProcess.rol_short((uint) (ushort) ((uint) (ushort) MainProcess.rol_short((uint) (ushort) MainProcess.ReadShort(ReputationAddress), bits) ^ 4878U), 9);
  }

  public static bool WriteEncryptedShort2(int ReputationAddress, short newrep)
  {
    int bits = ReputationAddress & 15;
    ushort num = (ushort) MainProcess.ror_short((uint) (ushort) ((uint) (ushort) MainProcess.ror_short((uint) ~(ushort) newrep, 9) ^ 4878U), bits);
    return MainProcess.WriteShort(ReputationAddress, (short) num);
  }

  public static short ReadEncryptedShort3(int ReputationAddress)
  {
    int bits = ReputationAddress & 15;
    return (short) (ushort) ((uint) (ushort) MainProcess.ror_short((uint) (ushort) MainProcess.ReadShort(ReputationAddress), bits) ^ 45304U);
  }

  public static bool WriteEncryptedShort3(int ReputationAddress, short value)
  {
    int bits = ReputationAddress & 15;
    ushort num = (ushort) MainProcess.rol_short((uint) (ushort) ((uint) (ushort) value ^ 45304U), bits);
    return MainProcess.WriteShort(ReputationAddress, (short) num);
  }

  private static uint ror(uint original, int bits)
  {
    return original >> bits | original << 32 /*0x20*/ - bits;
  }

  private static uint rol(uint original, int bits)
  {
    return original << bits | original >> 32 /*0x20*/ - bits;
  }

  private static uint ror_short(uint original, int bits)
  {
    return original >> bits | original << 16 /*0x10*/ - bits;
  }

  private static uint rol_short(uint original, int bits)
  {
    return original << bits | original >> 16 /*0x10*/ - bits;
  }

  [Flags]
  private enum ProcessAccessFlags : uint
  {
    All = 2035711, // 0x001F0FFF
    Terminate = 1,
    CreateThread = 2,
    VMOperation = 8,
    VMRead = 16, // 0x00000010
    VMWrite = 32, // 0x00000020
    DupHandle = 64, // 0x00000040
    SetInformation = 512, // 0x00000200
    QueryInformation = 1024, // 0x00000400
    Synchronize = 1048576, // 0x00100000
  }
}
