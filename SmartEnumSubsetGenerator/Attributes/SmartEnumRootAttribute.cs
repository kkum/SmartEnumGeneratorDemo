using System;

namespace SmartEnumSubsetGenerator.Attributes;

/// <summary>
/// Place this attribute onto an Ardalis.SmartEnumtype to cause its member decorated
/// with the SmartEnumSubset Attribute to be automatically generated.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class SmartEnumRootAttribute : Attribute { }
