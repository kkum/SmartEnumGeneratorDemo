using System;

namespace SmartEnumGenerator.Attributes;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
public sealed class SmartEnumSubsetAttribute : Attribute
{
  public object Subset { get; }

  public SmartEnumSubsetAttribute(object subset) => Subset = subset;
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class SmartEnumRootAttribute : Attribute { }
