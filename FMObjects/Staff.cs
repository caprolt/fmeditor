// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.Staff
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.ComponentModel;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (PersonConverter))]
public class Staff : Person
{
  private const short offCoachingAttributes = 4;
  private const short offNationKnowledge = 68;
  private const short offHomeReputation = 108;
  private const short offCurrentReputation = 110;
  private const short offWorldReputation = 112 /*0x70*/;
  private const short offStaffRoles = 216;
  private new int memAddress;

  public Staff(int MemoryAddress)
    : this(MemoryAddress, MemoryAddress + 132)
  {
  }

  public Staff(int MemoryAddress, int PersonMemoryAddress)
    : base(PersonMemoryAddress)
  {
    this.memAddress = MemoryAddress;
  }

  public ushort StaffFlag => (ushort) MainProcess.ReadShort(this.memAddress);

  public NationKnowledge[] Knowledge
  {
    get
    {
      int length = (MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + 68) + 4) - MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + 68))) / 4;
      NationKnowledge[] knowledge = new NationKnowledge[length];
      for (int index = 0; index < length; ++index)
      {
        int MemoryAddress = MainProcess.ReadInt(MainProcess.ReadInt(MainProcess.ReadInt(this.memAddress + 68)) + index * 4);
        knowledge[index] = new NationKnowledge(MemoryAddress);
      }
      return knowledge;
    }
  }

  public override short CurrentReputation
  {
    get => MainProcess.ReadShort(this.memAddress + 110);
    set => MainProcess.WriteShort(this.memAddress + 110, value);
  }

  public override short HomeReputation
  {
    get => MainProcess.ReadShort(this.memAddress + 108);
    set => MainProcess.WriteShort(this.memAddress + 108, value);
  }

  public override short WorldReputation
  {
    get => MainProcess.ReadShort(this.memAddress + 112 /*0x70*/);
    set => MainProcess.WriteShort(this.memAddress + 112 /*0x70*/, value);
  }

  public static Staff FromPerson(Person person) => new Staff(person.PersonMemoryAddress - 132);

  public CoachingAttributes CoachingAttributes => new CoachingAttributes(this.memAddress + 4);

  public StaffRoles StaffRoles => new StaffRoles(this.memAddress + 216);
}
