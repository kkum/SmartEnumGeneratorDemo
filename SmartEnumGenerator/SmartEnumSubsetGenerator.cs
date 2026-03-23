#pragma warning disable RS1024 // Use 'SymbolEqualityComparer' when comparing symbols
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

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

    if (!(context.SyntaxReceiver is SmartEnumReceiver receiver))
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

      // Ignore les classes non marquées avec [SmartEnumRoot]
      if (!symbol.GetAttributes().Any(a => a.AttributeClass?.Name == "SmartEnumRootAttribute"))
      {
        context.ReportDiagnostic(
          Diagnostic.Create(
            new DiagnosticDescriptor(
              "SMARTE007",
              "Générateur SmartEnum",
              $"ℹ️ Classe ignorée (non marquée avec [SmartEnumRoot]) : {symbol.Name}",
              DiagnosticSeverity.Info.ToString(),
              DiagnosticSeverity.Info,
              true
            ),
            Location.None
          )
        );
        continue;
      }

      // Récupère les champs statiques publics
      var fields = symbol
        .GetMembers()
        .OfType<IFieldSymbol>()
        .Where(f => f.IsStatic && f.IsReadOnly && f.DeclaredAccessibility == Accessibility.Public)
        .ToList();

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
          .Where(a => a.AttributeClass?.Name == "SmSubsetAttribute")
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
        var source = GenerateSubsetClass(symbol, subsetName, fields, fieldSubsets, properties, model);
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
      var extensionSource = GenerateExtensionMethods(symbol, allSubsets);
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
    SemanticModel semanticModel
  )
  {
    var subsetClassName = $"{subsetName}Enum";
    var subsetFields = fields.Where(f => fieldSubsets.TryGetValue(f, out var subsets) && subsets.Contains(subsetName));

    var sb = new StringBuilder();
    sb.AppendLine("// <auto-generated/>");
    sb.AppendLine("#nullable enable");
    sb.AppendLine("using Ardalis.SmartEnum;");
    sb.AppendLine($"namespace {rootSymbol.ContainingNamespace};");
    sb.AppendLine($"public sealed partial class {subsetClassName} : SmartEnum<{subsetClassName}, char>");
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
      var value = field.ConstantValue;
      var args = new List<string> { $"\"{name}\"", $"'{value}'" };

      // Récupère les valeurs des propriétés depuis l'initialisation du champ
      var declaration = field.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() as VariableDeclaratorSyntax;
      if (declaration?.Initializer?.Value is ObjectCreationExpressionSyntax objectCreation)
      {
        var ctorArgsList = objectCreation.ArgumentList?.Arguments.Skip(2).ToList();
        foreach (var prop in properties)
        {
          if (ctorArgsList?.Count > 0)
          {
            var arg = ctorArgsList.First();
            ctorArgsList.RemoveAt(0);
            args.Add(arg.ToString());
          }
          else
          {
            args.Add("default");
          }
        }
      }
      else
      {
        // Valeurs par défaut
        args.AddRange(properties.Select(p => "default"));
      }

      sb.AppendLine($"  public static readonly {subsetClassName} {name} = new({string.Join(", ", args)});");
    }

    // Constructeur
    sb.AppendLine();
    var constructorArgs = new List<string> { "string name", "char value" };
    constructorArgs.AddRange(properties.Select(p => $"{p.Type} {p.Name}"));
    sb.AppendLine($"  private {subsetClassName}({string.Join(", ", constructorArgs)})");
    sb.AppendLine("    : base(name, value)");
    sb.AppendLine("  {");
    foreach (var prop in properties)
    {
      sb.AppendLine($"    {prop.Name} = {prop.Name};");
    }
    sb.AppendLine("  }");
    sb.AppendLine("}");

    return sb.ToString();
  }

  private string GenerateExtensionMethods(INamedTypeSymbol rootSymbol, List<string> subsets)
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
      sb.AppendLine(
        $"    => {rootSymbol.Name}.GetAll().Any(x => x.Name == value.Name && x.GetAttributes().Any(a => a.AttributeClass?.Name == \"SmSubsetAttribute\" && a.ConstructorArguments[0].Value?.ToString() == \"{subset}\"));"
      );
      sb.AppendLine();
      sb.AppendLine($"  public static {subsetClassName}? To{subset}(this {rootSymbol.Name} value)");
      sb.AppendLine($"    => {subsetClassName}.GetAll().FirstOrDefault(x => x.Name == value.Name);");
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
