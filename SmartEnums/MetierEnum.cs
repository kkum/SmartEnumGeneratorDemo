using Ardalis.SmartEnum;
using SmartEnumSubsetGenerator.Attributes;

namespace SmartEnums;

[SmartEnumRoot]
public sealed class MetierEnum : SmartEnum<MetierEnum, string>
{
  internal struct TypeMetierSubset
  {
    public const string MANOLO = "MetierManuel";
    public const string INTELLO = "MetierIntellectuel";
  }

  public string Abbreviation { get; }
  public int Code { get; }

  [SmartEnumSubset(TypeMetierSubset.MANOLO)]
  [SmartEnumSubset(TypeMetierSubset.INTELLO)]
  public static readonly MetierEnum Realisateur = new("Réalisateur", "R", "Réal", 1);

  [SmartEnumSubset(TypeMetierSubset.INTELLO)]
  public static readonly MetierEnum Producteur = new("Producteur", "P", "Prod`", 1);

  [SmartEnumSubset(TypeMetierSubset.MANOLO)]
  public static readonly MetierEnum Monteur = new("Monteur", "M", "Mon", 2);

  private MetierEnum(string name, string value, string abbreviation, int code)
    : base(name, value)
  {
    Abbreviation = abbreviation;
    Code = code;
  }
}
