#pragma warning disable RS1024 // Use 'SymbolEqualityComparer' when comparing symbols
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SmartEnumSubsetGenerator;

[Generator]
public class SmartEnumSubsetGenerator : ISourceGenerator
{
  public void Initialize(GeneratorInitializationContext context)
  {
    context.RegisterForSyntaxNotifications(() => new SmartEnumReceiver());
    // context.ReportDiagnostic(
    //   Diagnostic.Create(
    //   new DiagnosticDescriptor(
    //     "SMARTE000",
    //     "Générateur SmartEnum",
    //     "🔧 SmartEnumSubsetGenerator : Initialisation terminée.",
    //     DiagnosticSeverity.Info.ToString(),
    //     DiagnosticSeverity.Info,
    //     true
    //   ),
    //   Location.None
    //   )
    // );
  }

  public void Execute(GeneratorExecutionContext context)
  {
    context.ReportDiagnostic(
      Diagnostic.Create(
        new DiagnosticDescriptor(
          "SMARTE001",
          "Générateur SmartEnum",
          "🔧 SmartEnumSubsetGenerator : Début de l'exécution !",
          DiagnosticSeverity.Info.ToString(),
          DiagnosticSeverity.Info,
          true
        ),
        Location.None
      )
    );

    if (context.SyntaxReceiver is not SmartEnumReceiver receiver)
    {
      context.ReportDiagnostic(
        Diagnostic.Create(
          new DiagnosticDescriptor(
            "SMARTE002",
            "Générateur SmartEnum",
            "⚠️ Aucune classe candidate trouvée par le receiver.",
            DiagnosticSeverity.Warning.ToString(),
            DiagnosticSeverity.Warning,
            true
          ),
          Location.None
        )
      );
      return;
    }

    context.ReportDiagnostic(
      Diagnostic.Create(
        new DiagnosticDescriptor(
          "SMARTE003",
          "Générateur SmartEnum",
          $"📊 Nombre de classes candidates : {receiver.CandidateClasses.Count}",
          DiagnosticSeverity.Info.ToString(),
          DiagnosticSeverity.Info,
          true
        ),
        Location.None
      )
    );

    var compilation = context.Compilation;
    foreach (var classDecl in receiver.CandidateClasses)
    {
      var model = compilation.GetSemanticModel(classDecl.SyntaxTree);
      var symbol = model.GetDeclaredSymbol(classDecl);
      if (symbol == null)
      {
        context.ReportDiagnostic(
          Diagnostic.Create(
            new DiagnosticDescriptor(
              "SMARTE005",
              "Générateur SmartEnum",
              $"⚠️ Impossible de récupérer le symbole pour {classDecl.Identifier.Text}",
              DiagnosticSeverity.Warning.ToString(),
              DiagnosticSeverity.Warning,
              true
            ),
            Location.None
          )
        );
        continue;
      }

      context.ReportDiagnostic(
        Diagnostic.Create(
          new DiagnosticDescriptor(
            "SMARTE006",
            "Générateur SmartEnum",
            $"🔍 Traitement de la classe : {symbol.Name}",
            DiagnosticSeverity.Info.ToString(),
            DiagnosticSeverity.Info,
            true
          ),
          Location.None
        )
      );

      // Vérifie que c'est bien un SmartEnum
      var baseType = symbol.BaseType;
      if (baseType == null || !baseType.Name.StartsWith("SmartEnum") || baseType.TypeArguments.Length != 2)
      {
        context.ReportDiagnostic(
          Diagnostic.Create(
            new DiagnosticDescriptor(
              "SMARTE013",
              "Générateur SmartEnum",
              $"⚠️ Classe {symbol.Name} n'hérite pas de SmartEnum<TEnum, TValue>",
              DiagnosticSeverity.Warning.ToString(),
              DiagnosticSeverity.Warning,
              true
            ),
            Location.None
          )
        );
        continue;
      }
      var TValue = baseType.TypeArguments[1];

      // Récupère les champs statiques publics
      var fields = symbol
        .GetMembers()
        .OfType<IFieldSymbol>()
        .Where(f => f.IsStatic && f.IsReadOnly && f.DeclaredAccessibility == Accessibility.Public)
        .ToList();

      // Récupère les arguments des constructeurs pour chaque champ
      var fieldArgs = new Dictionary<IFieldSymbol, List<string>>();
      foreach (var field in fields)
      {
        var syntaxRef = field.DeclaringSyntaxReferences.FirstOrDefault();
        if (syntaxRef != null)
        {
          var declarator = syntaxRef.GetSyntax() as VariableDeclaratorSyntax;
          if (declarator?.Initializer?.Value is ObjectCreationExpressionSyntax objCreation)
          {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var args = objCreation.ArgumentList.Arguments.Select(a => a.ToString()).ToList();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            fieldArgs[field] = args;
          }
          else if (declarator?.Initializer?.Value is ImplicitObjectCreationExpressionSyntax implicitObj)
          {
            var args = implicitObj.ArgumentList.Arguments.Select(a => a.ToString()).ToList();
            fieldArgs[field] = args;
          }
        }
      }

      // Récupère les propriétés additionnelles
      var properties = symbol
        .GetMembers()
        .Where(m => m.Kind == SymbolKind.Property && m.DeclaredAccessibility == Accessibility.Public)
        .Cast<IPropertySymbol>()
        .ToList();

      foreach (var prop in properties)
      {
        context.ReportDiagnostic(
          Diagnostic.Create(
            new DiagnosticDescriptor(
              "SMARTE014",
              "Générateur SmartEnum",
              $"ℹ️ Propriété de la classe {symbol.Name} : {prop.Name}, {prop.Type}",
              DiagnosticSeverity.Info.ToString(),
              DiagnosticSeverity.Info,
              true
            ),
            Location.None
          )
        );
      }

      // Récupère les subsets pour chaque champ
      var fieldSubsets = new Dictionary<IFieldSymbol, List<string>>();
      foreach (var field in fields)
      {
        var subsets = field
          .GetAttributes()
          .Where(a => a.AttributeClass?.Name == "SmartEnumSubsetAttribute")
          .Select(a =>
          {
            var value = a.ConstructorArguments[0].Value;
            context.ReportDiagnostic(
              Diagnostic.Create(
                new DiagnosticDescriptor(
                  "SMARTE012",
                  "Générateur SmartEnum",
                  $"🔍 Valeur brute de l'attribut : {value?.GetType().Name} = {value?.ToString()}",
                  DiagnosticSeverity.Info.ToString(),
                  DiagnosticSeverity.Info,
                  true
                ),
                Location.None
              )
            );
            return value?.ToString() ?? string.Empty;
          })
          .Where(s => !string.IsNullOrEmpty(s))
          .ToList();
        if (subsets.Any())
        {
          fieldSubsets[field] = subsets;
        }
      }
      // Après avoir récupéré les champs et subsets :
      foreach (var field in fields)
      {
        context.ReportDiagnostic(
          Diagnostic.Create(
            new DiagnosticDescriptor(
              "SMARTE010",
              "Générateur SmartEnum",
              $"🔍 Champ trouvé : {field.Name}",
              DiagnosticSeverity.Info.ToString(),
              DiagnosticSeverity.Info,
              true
            ),
            Location.None
          )
        );

        if (fieldSubsets.TryGetValue(field, out var subsets))
        {
          foreach (var subset in subsets)
          {
            context.ReportDiagnostic(
              Diagnostic.Create(
                new DiagnosticDescriptor(
                  "SMARTE011",
                  "Générateur SmartEnum",
                  $"🔍 Subset trouvé pour {field.Name} : {subset}",
                  DiagnosticSeverity.Info.ToString(),
                  DiagnosticSeverity.Info,
                  true
                ),
                Location.None
              )
            );
          }
        }
      }
      // Après avoir construit fieldSubsets :
      foreach (var kvp in fieldSubsets)
      {
        context.ReportDiagnostic(
          Diagnostic.Create(
            new DiagnosticDescriptor(
              "SMARTE011",
              "Générateur SmartEnum",
              $"🔍 Subsets pour {kvp.Key.Name} : {string.Join(", ", kvp.Value)}",
              DiagnosticSeverity.Info.ToString(),
              DiagnosticSeverity.Info,
              true
            ),
            Location.None
          )
        );
      }
      // Génère une classe par subset
      var allSubsets = fieldSubsets.Values.SelectMany(s => s).Distinct().ToList();
      foreach (var subsetName in allSubsets)
      {
        var source = GenerateSubsetClass(symbol, subsetName, fields, fieldSubsets, properties, model, TValue, fieldArgs);
        context.AddSource($"{symbol.Name}.{subsetName}Enum.g.cs", source); // <-- Nom unique
        context.ReportDiagnostic(
          Diagnostic.Create(
            new DiagnosticDescriptor(
              "SMARTE008",
              "Générateur SmartEnum",
              $"✅ Fichier généré : {symbol.Name}.{subsetName}Enum.g.cs",
              DiagnosticSeverity.Info.ToString(),
              DiagnosticSeverity.Info,
              true
            ),
            Location.None
          )
        );
      }

      // Génère les méthodes d'extension
      var extensionSource = GenerateExtensionMethods(symbol, allSubsets, fieldSubsets);
      context.AddSource($"{symbol.Name}.Extensions.g.cs", extensionSource);
      context.ReportDiagnostic(
        Diagnostic.Create(
          new DiagnosticDescriptor(
            "SMARTE009",
            "Générateur SmartEnum",
            $"✅ Fichier généré : {symbol.Name}.Extensions.g.cs",
            DiagnosticSeverity.Info.ToString(),
            DiagnosticSeverity.Info,
            true
          ),
          Location.None
        )
      );
    }
  }

  private string GenerateSubsetClass(
    INamedTypeSymbol rootSymbol,
    string subsetName,
    List<IFieldSymbol> fields,
    Dictionary<IFieldSymbol, List<string>> fieldSubsets,
    List<IPropertySymbol> properties,
    SemanticModel semanticModel,
    ITypeSymbol TValue,
    Dictionary<IFieldSymbol, List<string>> fieldArgs
  )
  {
    var subsetClassName = $"{subsetName}Enum";
    var subsetFields = fields.Where(f => fieldSubsets.TryGetValue(f, out var subsets) && subsets.Contains(subsetName));

    var sb = new StringBuilder();
    sb.AppendLine("// <auto-generated/>");
    sb.AppendLine("#nullable enable");
    sb.AppendLine("using Ardalis.SmartEnum;");
    sb.AppendLine("");
    sb.AppendLine($"namespace {rootSymbol.ContainingNamespace};");
    sb.AppendLine($"public sealed partial class {subsetClassName} : SmartEnum<{subsetClassName}, {TValue.ToDisplayString()}>");
    sb.AppendLine("{");

    // Propriétés additionnelles
    foreach (var prop in properties)
    {
      sb.AppendLine($"  public {prop.Type} {prop.Name} {{ get; }}");
    }

    // Champs statiques
    foreach (var field in subsetFields)
    {
      var name = field.Name;
      var args = fieldArgs[field];
      sb.AppendLine($"  public static readonly {subsetClassName} {name} = new({string.Join(", ", args)}); ");
    }

    // Constructeur
    sb.AppendLine();
    var fullConstructorArgs = new List<string> { "string name", $"{TValue.ToDisplayString()} value" };
    fullConstructorArgs.AddRange(properties.Select(p => $"{p.Type} {p.Name}"));
    sb.AppendLine($"  private {subsetClassName}({string.Join(", ", fullConstructorArgs)})");
    sb.AppendLine("    : base(name, value)");
    sb.AppendLine("  {");
    foreach (var prop in properties)
    {
      sb.AppendLine($"    this.{prop.Name} = {prop.Name};");
    }
    sb.AppendLine("  }");
    sb.AppendLine("}");

    return sb.ToString();
  }

  private string GenerateExtensionMethods(INamedTypeSymbol rootSymbol, List<string> subsets, Dictionary<IFieldSymbol, List<string>> fieldSubsets)
  {
    var sb = new StringBuilder();
    sb.AppendLine("// <auto-generated/>");
    sb.AppendLine("#nullable enable");
    sb.AppendLine("using Ardalis.SmartEnum;");
    sb.AppendLine($"namespace {rootSymbol.ContainingNamespace};");
    sb.AppendLine($"public static partial class {rootSymbol.Name}Extensions");
    sb.AppendLine("{");

    foreach (var subset in subsets)
    {
      var subsetClassName = $"{subset}Enum";
      sb.AppendLine($"  public static bool Is{subset}(this {rootSymbol.Name} value)");
      sb.AppendLine($"    => value.To{subset}() != null;");
      sb.AppendLine();
      sb.AppendLine($"  public static {subsetClassName}? To{subset}(this {rootSymbol.Name} value)");
      sb.AppendLine("  {");
      sb.AppendLine("    switch (value.Name)");
      sb.AppendLine("    {");
      var subsetFields = fieldSubsets.Where(kvp => kvp.Value.Contains(subset)).Select(kvp => kvp.Key);
      foreach (var field in subsetFields)
      {
        sb.AppendLine($"      case \"{field.Name}\": return {subsetClassName}.{field.Name};");
      }
      sb.AppendLine("      default: return null;");
      sb.AppendLine("    }");
      sb.AppendLine("  }");
      sb.AppendLine();
    }

    sb.AppendLine("}");
    return sb.ToString();
  }

  private class SmartEnumReceiver : ISyntaxReceiver
  {
    public List<ClassDeclarationSyntax> CandidateClasses { get; } = new();

    public void OnVisitSyntaxNode(SyntaxNode syntaxNode)
    {
      if (syntaxNode is ClassDeclarationSyntax cds && cds.AttributeLists.Count > 0)
      {
        CandidateClasses.Add(cds);
      }
    }
  }
}

#pragma warning restore RS1024
