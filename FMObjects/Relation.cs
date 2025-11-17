// Decompiled with JetBrains decompiler
// Type: FMEditorLive.FMObjects.Relation
// Assembly: FMEditorLive, Version=2.1.1.36137, Culture=neutral, PublicKeyToken=null
// MVID: 78A1C5B4-51DD-4127-8694-40EA33C83318
// Assembly location: C:\Users\tanne\Downloads\FMELv2.1.1\FMEL 2014 2.1.1\FMEditorLive.exe

using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;

#nullable disable
namespace FMEditorLive.FMObjects;

[TypeConverter(typeof (Relation.RelationConverter))]
public class Relation
{
  private const int offReferenceObject = 4;
  private const int offReferenceObjectType = 0;
  private const int offRelationType = 1;
  private const int offAmount = 2;
  private int memAddress;
  public static Dictionary<ushort, string> CompleteType = new Dictionary<ushort, string>()
  {
    {
      (ushort) 1,
      "Likes Person"
    },
    {
      (ushort) 2,
      "Dislikes Person"
    },
    {
      (ushort) 3,
      "Likes Club"
    },
    {
      (ushort) 4,
      "Dislikes Club"
    },
    {
      (ushort) 5,
      "Rival Club"
    },
    {
      (ushort) 9,
      "Other Nationality"
    },
    {
      (ushort) 10,
      "International Retirement"
    },
    {
      (ushort) 25,
      "UEFA Registration"
    },
    {
      (ushort) 537,
      "Libertadores Registration"
    },
    {
      (ushort) 2073,
      "League Registration"
    },
    {
      (ushort) 4121,
      "Club World Championship Registration"
    },
    {
      (ushort) 4889,
      "Training Camp Registration"
    },
    {
      (ushort) 65305,
      "International Registration"
    },
    {
      (ushort) 56,
      "Played For"
    },
    {
      (ushort) 67,
      "Played At Competition"
    },
    {
      (ushort) 2115,
      "Played At League"
    },
    {
      (ushort) 4163,
      "Played At Club World Championship"
    },
    {
      (ushort) 326,
      "Trained in Nation (15-21)"
    },
    {
      (ushort) 582,
      "Trained in Nation (0-21)"
    },
    {
      (ushort) 71,
      "Unknown (Nation)"
    },
    {
      (ushort) 328,
      "Trained At Club (15-21)"
    },
    {
      (ushort) 584,
      "Trained At Club (0-21)"
    },
    {
      (ushort) 81,
      "Unknown2 (Nation)"
    },
    {
      (ushort) 103,
      "Unknown (Team)"
    },
    {
      (ushort) 105,
      "Unknown (Club)"
    },
    {
      ushort.MaxValue,
      "Unknown"
    }
  };

  public Relation(int MemoryAddress) => this.memAddress = MemoryAddress;

  public int MemoryAddress => this.memAddress;

  public GenericObject ReferenceObject
  {
    get
    {
      switch (this.ReferenceType)
      {
        case Relation.ReferenceObjectType.Club:
          return (GenericObject) new Club(MainProcess.ReadInt(this.memAddress + 4));
        case Relation.ReferenceObjectType.Nation:
          return (GenericObject) new Nation(MainProcess.ReadInt(this.memAddress + 4));
        case Relation.ReferenceObjectType.Person:
          return (GenericObject) new Person(MainProcess.ReadInt(this.memAddress + 4));
        case Relation.ReferenceObjectType.Team:
          return (GenericObject) new Team(MainProcess.ReadInt(this.memAddress + 4));
        default:
          return (GenericObject) null;
      }
    }
    set => MainProcess.WriteInt(this.memAddress + 4, value.MemoryAddress);
  }

  public Relation.ReferenceObjectType ReferenceType
  {
    get => (Relation.ReferenceObjectType) MainProcess.ReadByte(this.memAddress);
    set => MainProcess.WriteByte(this.memAddress, (byte) value);
  }

  private Relation.ReferenceObjectType GetRefObjectTypeForRelationType(
    Relation.RelationType relation)
  {
    switch (relation)
    {
      case Relation.RelationType.LikesPerson:
      case Relation.RelationType.DeslikesPerson:
        return Relation.ReferenceObjectType.Person;
      case Relation.RelationType.LikesClub:
      case Relation.RelationType.DeslikesClub:
      case Relation.RelationType.RivalClub:
      case Relation.RelationType.Unknown2:
        return Relation.ReferenceObjectType.Club;
      case Relation.RelationType.SecondNationality:
      case Relation.RelationType.TrainedInNation:
        return Relation.ReferenceObjectType.Nation;
      case Relation.RelationType.PlayedFor:
      case Relation.RelationType.PlayedAtCompetition:
      case Relation.RelationType.TrainedAtClub:
      case Relation.RelationType.Unknown:
        return Relation.ReferenceObjectType.Team;
      default:
        return Relation.ReferenceObjectType.None;
    }
  }

  public Relation.RelationType Type
  {
    get => (Relation.RelationType) MainProcess.ReadByte(this.memAddress + 1);
    set
    {
      MainProcess.WriteByte(this.memAddress + 1, (byte) value);
      if (this.ReferenceType == this.GetRefObjectTypeForRelationType(value))
        return;
      this.ReferenceType = this.GetRefObjectTypeForRelationType(value);
    }
  }

  public string FullType
  {
    get
    {
      ushort key = (ushort) MainProcess.ReadShort(this.memAddress + 1);
      if (Relation.CompleteType.ContainsKey(key))
        return Relation.CompleteType[key];
      return Relation.CompleteType.ContainsKey((ushort) ((uint) key & (uint) byte.MaxValue)) ? Relation.CompleteType[(ushort) ((uint) key & (uint) byte.MaxValue)] : "Unknown";
    }
    set
    {
      if (!Relation.CompleteType.ContainsValue(value))
        return;
      foreach (KeyValuePair<ushort, string> keyValuePair in Relation.CompleteType)
      {
        if (keyValuePair.Value == value)
        {
          this.Type = (Relation.RelationType) ((int) keyValuePair.Key & (int) byte.MaxValue);
          if (keyValuePair.Key > (ushort) byte.MaxValue)
            this.Amount = (byte) ((uint) keyValuePair.Key / 256U /*0x0100*/);
        }
      }
    }
  }

  public byte Amount
  {
    get => MainProcess.ReadByte(this.memAddress + 2);
    set => MainProcess.WriteByte(this.memAddress + 2, value);
  }

  public enum ReferenceObjectType
  {
    None,
    Club,
    Nation,
    Person,
    Team,
  }

  public enum RelationType
  {
    LikesPerson = 1,
    DeslikesPerson = 2,
    LikesClub = 3,
    DeslikesClub = 4,
    RivalClub = 5,
    SecondNationality = 9,
    InternationalRetirement = 10, // 0x0000000A
    SquadRegistration = 25, // 0x00000019
    PlayedFor = 56, // 0x00000038
    PlayedAtCompetition = 67, // 0x00000043
    TrainedInNation = 70, // 0x00000046
    UnknownInternational = 71, // 0x00000047
    TrainedAtClub = 72, // 0x00000048
    UnknownInternational2 = 81, // 0x00000051
    Unknown = 103, // 0x00000067
    Unknown2 = 105, // 0x00000069
  }

  public class RelationConverter : ExpandableObjectConverter
  {
    public override bool CanConvertTo(ITypeDescriptorContext context, System.Type destinationType)
    {
      return destinationType == typeof (Relation) || base.CanConvertTo(context, destinationType);
    }

    public override object ConvertTo(
      ITypeDescriptorContext context,
      CultureInfo culture,
      object value,
      System.Type destinationType)
    {
      if (!(destinationType == typeof (string)) || !(value is Relation))
        return base.ConvertTo(context, culture, value, destinationType);
      Relation relation = (Relation) value;
      string str = relation.Type.ToString() + " ";
      if (relation.ReferenceObject is GenericClub)
        str += relation.ReferenceObject.Name;
      else if (relation.ReferenceObject is Team)
        str += relation.ReferenceObject.Name;
      else if (relation.ReferenceObject is Person)
        str = $"{str}{((Person) relation.ReferenceObject).FirstName} {((Person) relation.ReferenceObject).LastName}";
      return (object) $"{str}: {(object) relation.Amount}";
    }
  }
}
