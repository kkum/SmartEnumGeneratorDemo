using System.Reflection.Metadata;
using Ardalis.SmartEnum;
using Mapster;

namespace SmartEnums;

// Avec GenreEnfant
[SmartEnumRoot]
public sealed class MotherSmartEnum : SmartEnum<MotherSmartEnum, char>
{
  internal struct GenreEnfant
  {
    public const string FILLE = "Fille";
    public const string GARS = "Garcon";
  }

  public string Surnom { get; }
  public int Age { get; }

  [SmSubsetAttribute(GenreEnfant.FILLE)]
  public static readonly MotherSmartEnum Martine = new("Martine", 'M', "Titine", 51);

  [SmSubsetAttribute(GenreEnfant.GARS)]
  public static readonly MotherSmartEnum Jean = new("Jean", 'J', "Jon", 22);

  private MotherSmartEnum(string name, char value, string Surnom, int Age)
    : base(name, value)
  {
    this.Surnom = Surnom;
    this.Age = Age;
  }
}

public sealed partial class FilleEnum { }

public sealed partial class GarconEnum { }
