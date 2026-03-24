using Ardalis.SmartEnum;
using SmartEnumSubsetGenerator.Attributes;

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

  [SmartEnumSubset(GenreEnfant.FILLE)]
  public static readonly MotherSmartEnum Martine = new("Martine", 'M', "Titine", 51);
  public static readonly MotherSmartEnum Jeanne = new("Jeanne", 'J', "jaja", 46);

  [SmartEnumSubset(GenreEnfant.GARS)]
  public static readonly MotherSmartEnum Marcel = new("Marcel", 'M', "Mal", 22);
  public static readonly MotherSmartEnum Jean = new("Jean", 'J', "Jon", 22);

  private MotherSmartEnum(string name, char value, string surnom, int age)
    : base(name, value)
  {
    Surnom = surnom;
    Age = age;
  }
}

public sealed partial class FilleEnum { }

public sealed partial class GarconEnum { }
