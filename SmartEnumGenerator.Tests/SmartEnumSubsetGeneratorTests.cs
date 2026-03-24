using Microsoft.CodeAnalysis.Testing;
using Xunit;
using VerifyCS = CSharpSourceGeneratorVerifier<SmartEnumSubsetGenerator>;

namespace SmartEnumGenerator.Tests;

public class SmartEnumSubsetGeneratorTests
{
  [Fact]
  public async Task GenerateSubsetClasses()
  {
    var source =
      @"
using System;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
public sealed class SmartEnumSubsetAttribute : Attribute
{
    public TypeMetierSubset Subset { get; }
    public SmartEnumSubsetAttribute(TypeMetierSubset subset) => Subset = subset;
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class SmartEnumRootAttribute : Attribute { }

public enum TypeMetierSubset { MetierManuel, MetierIntellectuel }

public abstract class SmartEnum<TEnum, TValue> where TEnum : SmartEnum<TEnum, TValue>
{
    public string Name { get; }
    public TValue Value { get; }
    protected SmartEnum(string name, TValue value) { Name = name; Value = value; }
}

[SmartEnumRoot]
public sealed class MetierEnum : SmartEnum<MetierEnum, char>
{
    public string Abbreviation { get; }
    public int Code { get; }

    [SmartEnumSubset(TypeMetierSubset.MetierManuel)]
    [SmartEnumSubset(TypeMetierSubset.MetierIntellectuel)]
    public static readonly MetierEnum Realisateur = new(\""Realisateur\"", 'R', \""Réal\"", 1);

    [SmartEnumSubset(TypeMetierSubset.MetierManuel)]
    public static readonly MetierEnum Monteur = new(\""Monteur\"", 'M', \""Mon\"", 2);

    private MetierEnum(string name, char value, string abbreviation, int code)
        : base(name, value) { Abbreviation = abbreviation; Code = code; }
}
";

    var test = new VerifyCS.Test
    {
      TestState =
      {
        Sources = { source },
        GeneratedSources =
        {
          ("MetierEnum_MetierManuel.g.cs", s => Assert.Contains("public sealed class MetierEnumMetierManuel", s)),
          ("MetierEnum_MetierIntellectuel.g.cs", s => Assert.Contains("public sealed class MetierEnumMetierIntellectuel", s)),
          ("MetierEnum_Extensions.g.cs", s => Assert.Contains("public static bool IsMetierManuel", s)),
        },
      },
    };

    await test.RunAsync();
  }
}
