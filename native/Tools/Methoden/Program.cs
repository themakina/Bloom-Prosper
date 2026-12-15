// Parse tracked source as data. Never load a target assembly, MSBuild project or generator.
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

static string Tokens(SyntaxNode? n) => n is null ? "" : string.Join(" ",n.DescendantTokens().Select(x=>x.Text));
static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
static string Args(BaseParameterListSyntax l)=>"("+string.Join(",",l.Parameters.Select(p=>p.Modifiers.ToString()+Tokens(p.Type)))+")";
static string Name(SyntaxNode n)=>n switch{
    BaseNamespaceDeclarationSyntax x=>x.Name.ToString(),
    TypeDeclarationSyntax x=>x.Identifier.Text+x.TypeParameterList,
    MethodDeclarationSyntax x=>x.ExplicitInterfaceSpecifier?.ToString()+x.Identifier.Text+x.TypeParameterList+Args(x.ParameterList),
    ConstructorDeclarationSyntax x=>x.Identifier.Text+Args(x.ParameterList),
    DestructorDeclarationSyntax x=>"~"+x.Identifier.Text+"()",
    OperatorDeclarationSyntax x=>"operator"+x.OperatorToken.Text+Args(x.ParameterList),
    ConversionOperatorDeclarationSyntax x=>"operator "+x.Type+Args(x.ParameterList),
    LocalFunctionStatementSyntax x=>x.Identifier.Text+x.TypeParameterList+Args(x.ParameterList),
    AccessorDeclarationSyntax x=>x.Keyword.Text,
    PropertyDeclarationSyntax x=>x.ExplicitInterfaceSpecifier?.ToString()+x.Identifier.Text,
    EventDeclarationSyntax x=>x.Identifier.Text,
    IndexerDeclarationSyntax x=>"this"+Args(x.ParameterList),
    _=>""
};
if(args is ["--hilfe",var nativeRoot]){GuideAudit.Check(nativeRoot);return;}
var output=new List<object>();
foreach (var (file,src) in JsonSerializer.Deserialize<Dictionary<string,string>>(Console.OpenStandardInput())!){
    var tree=CSharpSyntaxTree.ParseText(src,new CSharpParseOptions(LanguageVersion.Preview),file);
    var root=tree.GetCompilationUnitRoot();
    foreach(var error in tree.GetDiagnostics().Where(x=>x.Severity==DiagnosticSeverity.Error))
        throw new FormatException(error.ToString());
    if(args is ["--types"]){output.AddRange(Structure.Types(root,file));continue;}
    foreach(var n in root.DescendantNodes()){
        if(n is not (BaseMethodDeclarationSyntax or LocalFunctionStatementSyntax or AccessorDeclarationSyntax
            or PropertyDeclarationSyntax{ExpressionBody:not null} or IndexerDeclarationSyntax{ExpressionBody:not null}
            or TypeDeclarationSyntax{ParameterList:not null}))continue;
        string symbol=string.Join(".",n.AncestorsAndSelf().Reverse().Select(Name).Where(s=>s!=""));
        SyntaxNode? body=n switch{
            BaseMethodDeclarationSyntax x=>(SyntaxNode?)x.Body??x.ExpressionBody,
            LocalFunctionStatementSyntax x=>(SyntaxNode?)x.Body??x.ExpressionBody,
            AccessorDeclarationSyntax x=>(SyntaxNode?)x.Body??x.ExpressionBody,
            PropertyDeclarationSyntax x=>x.ExpressionBody,
            IndexerDeclarationSyntax x=>x.ExpressionBody,
            _=>null
        };
        var text=Tokens(n);
        if(n is TypeDeclarationSyntax t){symbol+=".ctor"+Args(t.ParameterList!);text=Tokens(t.ParameterList);}
        // Metadata for test-only entry probes in a separate source copy.
        int? insert=body switch{BlockSyntax block=>block.OpenBraceToken.Span.End,ArrowExpressionClauseSyntax arrow=>arrow.SpanStart,_=>null};
        var expr=(body as ArrowExpressionClauseSyntax)?.Expression;
        var skipReturn=n is ConstructorDeclarationSyntax or DestructorDeclarationSyntax ||
            n is MethodDeclarationSyntax method && method.ReturnType.ToString()=="void" ||
            n is LocalFunctionStatementSyntax local && local.ReturnType.ToString()=="void" ||
            n is AccessorDeclarationSyntax acc && acc.Keyword.Text!="get" || expr is ThrowExpressionSyntax;
        output.Add(new{file,symbol,shape=Structure.Describe(n,body),insert,expression=expr?.ToString(),skipReturn,property=n is PropertyDeclarationSyntax or IndexerDeclarationSyntax,end=n.Span.End,kind=n.Kind().ToString(),line=n.GetLocation().GetLineSpan().StartLinePosition.Line+1,
            hash=Hash(text),body=body==null?"":Hash(Tokens(body))});
    }
    var top=root.Members.OfType<GlobalStatementSyntax>().ToArray();
    if(top.Length>0)output.Add(new{file,symbol="<Main>$",kind="TopLevel",line=top[0].GetLocation().GetLineSpan().StartLinePosition.Line+1,
        hash=Hash(string.Join("\n",top.Select(Tokens))),body=""});
}
Console.Write(JsonSerializer.Serialize(output));
