using System;

namespace SmartEnums;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
public sealed class SmSubsetAttribute : Attribute
{
  public object Subset { get; }

  public SmSubsetAttribute(object subset) => Subset = subset;
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class SmartEnumRootAttribute : Attribute { }
