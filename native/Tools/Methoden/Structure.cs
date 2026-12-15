using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Syntax only. A navigation aid for review, not a grading formula.
// Branching of a local function belongs to that function, not its caller.
internal static class Structure
{
    static bool Branch(SyntaxNode node) => node is IfStatementSyntax or ForStatementSyntax
        or CommonForEachStatementSyntax or WhileStatementSyntax or DoStatementSyntax
        or ConditionalExpressionSyntax or CatchClauseSyntax or SwitchExpressionArmSyntax
        or SwitchSectionSyntax;
    static bool Connective(SyntaxNode node) => node.IsKind(SyntaxKind.LogicalAndExpression)
        || node.IsKind(SyntaxKind.LogicalOrExpression) || node.IsKind(SyntaxKind.CoalesceExpression);
    static int Lines(SyntaxNode node)
    {
        var span = node.GetLocation().GetLineSpan();
        return 1 + span.EndLinePosition.Line - span.StartLinePosition.Line;
    }
    internal static object Describe(SyntaxNode root,SyntaxNode? body)
    {
        int decisions=0,depth=0,weight=0;
        if(body is not null)
        {
            foreach(var n in body.DescendantNodesAndSelf(n=>n is not LocalFunctionStatementSyntax))
            {
                if(Connective(n)) { decisions++;weight++;continue; }
                if(!Branch(n))continue;
                decisions++;
                int d=1+n.Ancestors().TakeWhile(a=>a!=root).Count(Branch);
                depth=Math.Max(depth,d);
                weight+=d;
            }
        }
        return new {lines=Lines(root),cc=1+decisions,depth,weight,
            type=string.Join(".",root.AncestorsAndSelf().OfType<TypeDeclarationSyntax>().Reverse().Select(t=>t.Identifier.ValueText)),
            tokens=body?.DescendantTokens().Count()??0};
    }

    internal static IEnumerable<object> Types(SyntaxNode root,string file)
    {
        foreach(var t in root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
        {
            string name=string.Join(".",t.AncestorsAndSelf().OfType<BaseTypeDeclarationSyntax>()
                .Reverse().Select(n=>n.Identifier.ValueText));
            string space=string.Join(".",t.Ancestors().OfType<BaseNamespaceDeclarationSyntax>()
                .Reverse().Select(n=>n.Name.ToString()));
            var refs=t.DescendantNodes(n=>n==t||n is not BaseTypeDeclarationSyntax)
                .OfType<IdentifierNameSyntax>().Select(n=>n.Identifier.ValueText).Distinct().Order().ToArray();
            yield return new {file,name,space,lines=Lines(t),refs};
        }
    }
}
