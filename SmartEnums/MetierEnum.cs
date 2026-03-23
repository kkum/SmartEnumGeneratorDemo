using Ardalis.SmartEnum;

namespace SmartEnums;

[SmartEnumRoot]
public sealed class MetierEnum : SmartEnum<MetierEnum, char>
{
  internal struct TypeMetierSubset
  {
    public const string METIER_MANUEL = "MetierManuel";
    public const string METIER_INTELLO = "MetierIntello";
  }

  public string Abbreviation { get; }
  public int Code { get; }

  [SmSubsetAttribute(TypeMetierSubset.METIER_MANUEL)]
  [SmSubsetAttribute(TypeMetierSubset.METIER_INTELLO)]
  public static readonly MetierEnum Realisateur = new("Realisateur", 'R', "Réal", 1);

  [SmSubsetAttribute(TypeMetierSubset.METIER_MANUEL)]
  public static readonly MetierEnum Monteur = new("Monteur", 'M', "Mon", 2);

  private MetierEnum(string name, char value, string abbreviation, int code)
    : base(name, value)
  {
    Abbreviation = abbreviation;
    Code = code;
  }
}
