using Ardalis.SmartEnum;
using SmartEnumGenerator.Attributes;

namespace SmartEnums;

[SmartEnumRoot]
public sealed class MetierEnum : SmartEnum<MetierEnum, string>
{
  internal struct TypeMetierSubset
  {
    public const string METIER_MANUEL = "MetierManuel";
    public const string METIER_INTELLO = "MetierIntello";
  }

  public string Abbreviation { get; }
  public int Code { get; }

  [SmartEnumSubset(TypeMetierSubset.METIER_MANUEL)]
  [SmartEnumSubset(TypeMetierSubset.METIER_INTELLO)]
  public static readonly MetierEnum Realisateur = new("Realisateur", "r", "Réal", 1);

  [SmartEnumSubset(TypeMetierSubset.METIER_INTELLO)]
  public static readonly MetierEnum Producteur = new("Realisateur", "P", "Réal", 1);
  [SmartEnumSubset(TypeMetierSubset.METIER_MANUEL)]
  public static readonly MetierEnum Monteur = new("Monteur", "M", "Mon", 2);

  private MetierEnum(string name, string value, string abbreviation, int code)
    : base(name, value)
  {
    Abbreviation = abbreviation;
    Code = code;
  }
}
