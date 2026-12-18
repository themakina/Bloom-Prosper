// Parse tracked source as data. Never load a target assembly, MSBuild project or generator.
using System.Text;  // ↳ Importiert System.Text
using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using Microsoft.CodeAnalysis;  // ↳ Importiert Microsoft.CodeAnalysis
using Microsoft.CodeAnalysis.CSharp;  // ↳ Importiert Microsoft.CodeAnalysis.CSharp
using Microsoft.CodeAnalysis.CSharp.Syntax;  // ↳ Importiert Microsoft.CodeAnalysis.CSharp.Syntax

static string Tokens(SyntaxNode? n) => n is null ? "" : string.Join(" ",n.DescendantTokens().Select(x=>x.Text));  // ↳ Definiert die lokale Funktion Tokens
static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));  // ↳ Definiert die lokale Funktion Hash
static string Args(BaseParameterListSyntax l)=>"("+string.Join(",",l.Parameters.Select(p=>p.Modifiers.ToString()+Tokens(p.Type)))+")";  // ↳ Definiert die lokale Funktion Args
static string Name(SyntaxNode n)=>n switch{  // ↳ Definiert die lokale Funktion Name
    BaseNamespaceDeclarationSyntax x=>x.Name.ToString(),  // ↳ Für BaseNamespaceDeclarationSy… gilt x.Name.ToString()
    TypeDeclarationSyntax x=>x.Identifier.Text+x.TypeParameterList,  // ↳ Für TypeDeclarationSyntax x gilt x.Identifier.Text+x.TypeParameterList
    MethodDeclarationSyntax x=>x.ExplicitInterfaceSpecifier?.ToString()+x.Identifier.Text+x.TypeParameterList+Args(x.ParameterList),  // ↳ Für MethodDeclarationSyntax x gilt x.ExplicitInterfaceSpecifier?.ToString()+x…
    ConstructorDeclarationSyntax x=>x.Identifier.Text+Args(x.ParameterList),  // ↳ Für ConstructorDeclarationSynt… gilt x.Identifier.Text+Args(x.ParameterList)
    DestructorDeclarationSyntax x=>"~"+x.Identifier.Text+"()",  // ↳ Für DestructorDeclarationSynta… gilt "~"+x.Identifier.Text+"()"
    OperatorDeclarationSyntax x=>"operator"+x.OperatorToken.Text+Args(x.ParameterList),  // ↳ Für OperatorDeclarationSyntax… gilt "operator"+x.OperatorToken.Text+Args(x…
    ConversionOperatorDeclarationSyntax x=>"operator "+x.Type+Args(x.ParameterList),  // ↳ Für ConversionOperatorDeclarat… gilt "operator "+x.Type+Args(x.ParameterList)
    LocalFunctionStatementSyntax x=>x.Identifier.Text+x.TypeParameterList+Args(x.ParameterList),  // ↳ Für LocalFunctionStatementSynt… gilt x.Identifier.Text+x.TypeParameterList+Args…
    AccessorDeclarationSyntax x=>x.Keyword.Text,  // ↳ Für AccessorDeclarationSyntax… gilt x.Keyword.Text
    PropertyDeclarationSyntax x=>x.ExplicitInterfaceSpecifier?.ToString()+x.Identifier.Text,  // ↳ Für PropertyDeclarationSyntax… gilt x.ExplicitInterfaceSpecifier?.ToString()+x…
    EventDeclarationSyntax x=>x.Identifier.Text,  // ↳ Für EventDeclarationSyntax x gilt x.Identifier.Text
    IndexerDeclarationSyntax x=>"this"+Args(x.ParameterList),  // ↳ Für IndexerDeclarationSyntax x gilt "this"+Args(x.ParameterList)
    _=>""  // ↳ Für _ gilt ""
};  // ↳ Ende von Name
if(args is ["--vergleich"]){Zeilen.Pruefe();return;}  // ↳ Führt den Zweig aus, wenn args is ["--vergleich"]
if(args is ["--zeilen"]){Zeilen.Schreibe();return;}  // ↳ Führt den Zweig aus, wenn args is ["--zeilen"]
if(args is ["--hilfe",var nativeRoot]){GuideAudit.Check(nativeRoot);return;}  // ↳ Führt den Zweig aus, wenn args is ["--hilfe",var nativeRoot]
var output=new List<object>();  // ↳ Initialisiert output mit ein neues Objekt vom Typ List<object>
foreach (var (file,src) in JsonSerializer.Deserialize<Dictionary<string,string>>(Console.OpenStandardInput())!){  // ↳ Setzt den Ausdruck fort
    var tree=CSharpSyntaxTree.ParseText(src,new CSharpParseOptions(LanguageVersion.Preview),file);  // ↳ Initialisiert tree mit CSharpSyntaxTree.ParseText(src,new…
    var root=tree.GetCompilationUnitRoot();  // ↳ Initialisiert root mit tree.GetCompilationUnitRoot()
    foreach(var error in tree.GetDiagnostics().Where(x=>x.Severity==DiagnosticSeverity.Error))  // ↳ Verarbeitet jedes error aus tree.GetDiagnostics().Where(x=>x.Severity=…
        throw new FormatException(error.ToString());  // ↳ Lehnt die Eingabe mit FormatException ab
    if(args is ["--types"]){output.AddRange(Structure.Types(root,file));continue;}  // ↳ Führt den Zweig aus, wenn args is ["--types"]
    foreach(var n in root.DescendantNodes()){  // ↳ Verarbeitet jedes n aus root.DescendantNodes()
        if(n is not (BaseMethodDeclarationSyntax or LocalFunctionStatementSyntax or AccessorDeclarationSyntax  // ↳ Wechselt zum nächsten Durchlauf, falls n is not (BaseMethodDeclarationSyntax or…
            or PropertyDeclarationSyntax{ExpressionBody:not null} or IndexerDeclarationSyntax{ExpressionBody:not null}  // ↳ Ergänzt die Bedingung n is not (BaseMethodDeclarationSyntax or…
            or TypeDeclarationSyntax{ParameterList:not null}))continue;  // ↳ Ergänzt die Bedingung n is not (BaseMethodDeclarationSyntax or…
        string symbol=string.Join(".",n.AncestorsAndSelf().Reverse().Select(Name).Where(s=>s!=""));  // ↳ Initialisiert symbol mit string.Join(".",n.AncestorsAndSelf()…
        SyntaxNode? body=n switch{  // ↳ Initialisiert body mit den passenden Fall für n
            BaseMethodDeclarationSyntax x=>(SyntaxNode?)x.Body??x.ExpressionBody,  // ↳ Für BaseMethodDeclarationSynta… gilt (SyntaxNode?)x.Body oder ersatzweise x.ExpressionBody
            LocalFunctionStatementSyntax x=>(SyntaxNode?)x.Body??x.ExpressionBody,  // ↳ Für LocalFunctionStatementSynt… gilt (SyntaxNode?)x.Body oder ersatzweise x.ExpressionBody
            AccessorDeclarationSyntax x=>(SyntaxNode?)x.Body??x.ExpressionBody,  // ↳ Für AccessorDeclarationSyntax… gilt (SyntaxNode?)x.Body oder ersatzweise x.ExpressionBody
            PropertyDeclarationSyntax x=>x.ExpressionBody,  // ↳ Für PropertyDeclarationSyntax… gilt x.ExpressionBody
            IndexerDeclarationSyntax x=>x.ExpressionBody,  // ↳ Für IndexerDeclarationSyntax x gilt x.ExpressionBody
            _=>null  // ↳ Für _ gilt null
        };  // ↳ Ende von Schleife über root.DescendantNodes()
        var text=Tokens(n);  // ↳ Initialisiert text mit Tokens(n)
        if(n is TypeDeclarationSyntax t){symbol+=".ctor"+Args(t.ParameterList!);text=Tokens(t.ParameterList);}  // ↳ Führt den Zweig aus, wenn n is TypeDeclarationSyntax t
        // Metadata for test-only entry probes in a separate source copy.
        int? insert=body switch{BlockSyntax block=>block.OpenBraceToken.Span.End,ArrowExpressionClauseSyntax arrow=>arrow.SpanStart,_=>null};  // ↳ Initialisiert insert mit den passenden Fall für body
        var expr=(body as ArrowExpressionClauseSyntax)?.Expression;  // ↳ Initialisiert expr mit (body as ArrowExpressionClauseSyntax)?…
        var skipReturn=n is ConstructorDeclarationSyntax or DestructorDeclarationSyntax ||  // ↳ Initialisiert skipReturn mit n is ConstructorDeclarationSyntax or…
            n is MethodDeclarationSyntax method && method.ReturnType.ToString()=="void" ||  // ↳ Verknüpft die Teilausdrücke mit &&
            n is LocalFunctionStatementSyntax local && local.ReturnType.ToString()=="void" ||  // ↳ Verknüpft die Teilausdrücke mit &&
            n is AccessorDeclarationSyntax acc && acc.Keyword.Text!="get" || expr is ThrowExpressionSyntax;  // ↳ Verknüpft die Teilausdrücke mit &&
        output.Add(new{file,symbol,shape=Structure.Describe(n,body),insert,expression=expr?.ToString(),skipReturn,property=n is PropertyDeclarationSyntax or IndexerDeclarationSyntax,end=n.Span.End,kind=n.Kind().ToString(),line=n.GetLocation().GetLineSpan().StartLinePosition.Line+1,  // ↳ Ergänzt new{file,symbol,shape=Structure… in output
            hash=Hash(text),body=body==null?"":Hash(Tokens(body))});  // ↳ Ergänzt die Argumente von output.Add
    }  // ↳ Ende von Schleife über root.DescendantNodes()
    var top=root.Members.OfType<GlobalStatementSyntax>().ToArray();  // ↳ Initialisiert top mit ein Array aus root.Members.OfType<GlobalStatementSyntax>…
    if(top.Length>0)output.Add(new{file,symbol="<Main>$",kind="TopLevel",line=top[0].GetLocation().GetLineSpan().StartLinePosition.Line+1,  // ↳ Ergänzt new{file,symbol="<Main>$",kind… in output, falls top.Length>0
        hash=Hash(string.Join("\n",top.Select(Tokens))),body=""});  // ↳ Ergänzt die Argumente von output.Add
}  // ↳ Ende des Blocks
Console.Write(JsonSerializer.Serialize(output));  // ↳ Gibt JsonSerializer.Serialize(output) aus
