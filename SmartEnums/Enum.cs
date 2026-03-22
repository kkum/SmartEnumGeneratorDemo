using Ardalis.SmartEnum;

namespace SmartEnums;

[SmartEnumRoot]
public sealed class MetierEnum : SmartEnum<MetierEnum, char>
{
  internal enum TypeMetierSubset
  {
    MetierManuel,
    MetierIntellectuel,
  }

  public string Abbreviation { get; }
  public int Code { get; }

  [SmSubset(TypeMetierSubset.MetierManuel)]
  [SmSubset(TypeMetierSubset.MetierIntellectuel)]
  public static readonly MetierEnum Realisateur = new("Realisateur", 'R', "Réal", 1);

  [SmSubset(TypeMetierSubset.MetierManuel)]
  public static readonly MetierEnum Monteur = new("Monteur", 'M', "Mon", 2);

  private MetierEnum(string name, char value, string abbreviation, int code)
    : base(name, value)
  {
    Abbreviation = abbreviation;
    Code = code;
  }
}

// Avec GenreEnfant
[SmartEnumRoot]
public sealed class MotherSmartEnum : SmartEnum<MotherSmartEnum, char>
{
  internal enum GenreEnfant
  {
    Fille,
    Garcon,
  }

  public string Surnom { get; }
  public int Age { get; }

  [SmSubset(GenreEnfant.Fille)]
  public static readonly MotherSmartEnum Martine = new("Martine", 'M', "Titine", 51);

  [SmSubset(GenreEnfant.Garcon)]
  public static readonly MotherSmartEnum Jean = new("Jean", 'J', "Jon", 22);

  private MotherSmartEnum(string name, char value, string Surnom, int Age)
    : base(name, value)
  {
    this.Surnom = Surnom;
    this.Age = Age;
  }
}
