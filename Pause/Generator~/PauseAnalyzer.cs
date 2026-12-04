using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace RiseOn.Utils.Pause.Generator {
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class PauseAnalyzer : DiagnosticAnalyzer {
        private static readonly DiagnosticDescriptor direct = new("PAUSE004", "Direct pause state write", "Use {0}.Pause() and dispose its handle; a direct write can bypass live requests. For intentional time scaling, suppress PAUSE004 locally", "RiseOn.Utils.Pause", DiagnosticSeverity.Warning, true);
        private static readonly DiagnosticDescriptor register = new("PAUSE005", "Manual pause registration", "Implement {0}; its registration is generated before scene loading", "RiseOn.Utils.Pause", DiagnosticSeverity.Error, true);

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(direct, register);

        public override void Initialize(AnalysisContext context) {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterCompilationStartAction(start => {
                if (start.Compilation.AssemblyName is "RiseOn.Utils.Pause" || start.Compilation.GetTypeByMetadataName("RiseOn.Utils.Pause.IGameplayPauseHandler") == null) return;
                start.RegisterSyntaxNodeAction(CheckWrite, SyntaxKind.SimpleAssignmentExpression, SyntaxKind.AddAssignmentExpression, SyntaxKind.SubtractAssignmentExpression,
                    SyntaxKind.MultiplyAssignmentExpression, SyntaxKind.DivideAssignmentExpression, SyntaxKind.ModuloAssignmentExpression, SyntaxKind.AndAssignmentExpression,
                    SyntaxKind.OrAssignmentExpression, SyntaxKind.ExclusiveOrAssignmentExpression, SyntaxKind.LeftShiftAssignmentExpression, SyntaxKind.RightShiftAssignmentExpression,
                    SyntaxKind.PreIncrementExpression, SyntaxKind.PreDecrementExpression, SyntaxKind.PostIncrementExpression, SyntaxKind.PostDecrementExpression);
                start.RegisterSyntaxNodeAction(node => {
                    var call = (InvocationExpressionSyntax)node.Node;
                    if (node.SemanticModel.GetSymbolInfo(call).Symbol is not IMethodSymbol method || method.Name is not "RegisterGenerated") return;
                    string type = method.ContainingType.ToDisplayString();
                    if (type is "RiseOn.Utils.Pause.IGameplayPauseHandler" or "RiseOn.Utils.Pause.IAudioPauseHandler") node.ReportDiagnostic(Diagnostic.Create(register, call.GetLocation(), type));
                }, SyntaxKind.InvocationExpression);
            });

            static void CheckWrite(SyntaxNodeAnalysisContext context) {
                ExpressionSyntax target = context.Node switch {
                    AssignmentExpressionSyntax assignment => assignment.Left,
                    PrefixUnaryExpressionSyntax prefix => prefix.Operand,
                    PostfixUnaryExpressionSyntax postfix => postfix.Operand,
                    _ => null
                };
                if (target == null || context.SemanticModel.GetSymbolInfo(target).Symbol is not IPropertySymbol property) return;
                string seam = (property.ContainingType.ToDisplayString(), property.Name) switch {
                    ("UnityEngine.Time", "timeScale") => "IGameplayPauseHandler",
                    ("UnityEngine.AudioListener", "pause") => "IAudioPauseHandler",
                    _ => null
                };
                if (seam == null) return;
                // The adapter owns its seam's underlying state; game callers still receive diagnostics.
                var owner = context.ContainingSymbol?.ContainingType;
                if (owner != null) foreach (var contract in owner.AllInterfaces) {
                    if (contract.ToDisplayString() == "RiseOn.Utils.Pause." + seam) return;
                }
                context.ReportDiagnostic(Diagnostic.Create(direct, target.GetLocation(), seam));
            }
        }
    }
}