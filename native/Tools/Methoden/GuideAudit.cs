using Microsoft.CodeAnalysis.CSharp;  // ↳ Importiert Microsoft.CodeAnalysis.CSharp
using Microsoft.CodeAnalysis.CSharp.Syntax;  // ↳ Importiert Microsoft.CodeAnalysis.CSharp.Syntax

// Validate the current Godot client without executing any of its handlers.
internal static class GuideAudit  // ↳ Definiert die Klasse GuideAudit
{  // ↳ Beginn von GuideAudit
    internal static void Check(string root){  // ↳ Definiert die Aktion Check
        int buttons=0,guards=0,fields=0;  // ↳ Legt buttons, guards, fields vom Typ int an
        var panels=new HashSet<string>();  // ↳ Initialisiert panels mit ein neues Objekt vom Typ HashSet<string>
        var context=new HashSet<string>();  // ↳ Initialisiert context mit ein neues Objekt vom Typ HashSet<string>
        var routes=new HashSet<string>();  // ↳ Initialisiert routes mit ein neues Objekt vom Typ HashSet<string>
        var targets=new HashSet<string>();  // ↳ Initialisiert targets mit ein neues Objekt vom Typ HashSet<string>
        var failures=new List<string>();  // ↳ Initialisiert failures mit ein neues Objekt vom Typ List<string>
        foreach(var dir in new[]{"Tal","TalCore"})  // ↳ Verarbeitet jedes dir aus new[]{"Tal","TalCore"}
        foreach(var file in Directory.EnumerateFiles(Path.Combine(root,dir),"*.cs")){  // ↳ Verarbeitet jedes file aus Directory.EnumerateFiles(Path.Combine(root…
            var tree=CSharpSyntaxTree.ParseText(File.ReadAllText(file));  // ↳ Initialisiert tree mit CSharpSyntaxTree.ParseText(File…
            var nodes=tree.GetRoot().DescendantNodes().ToArray();  // ↳ Initialisiert nodes mit ein Array aus tree.GetRoot().DescendantNodes()
            if(dir=="TalCore"){  // ↳ Führt den Zweig aus, wenn dir=="TalCore"
                foreach(var e in nodes.OfType<EnumDeclarationSyntax>().Where(x=>x.Identifier.Text=="Destination"))  // ↳ Verarbeitet jedes e aus nodes.OfType<EnumDeclarationSyntax>()…
                    foreach(var m in e.Members)targets.Add(m.Identifier.Text);  // ↳ Verarbeitet jedes m aus e.Members
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung dir=="TalCore"
            foreach(var method in nodes.OfType<MethodDeclarationSyntax>()){  // ↳ Verarbeitet jedes method aus nodes.OfType<MethodDeclarationSyntax>()
                if(method.Identifier.Text=="ContextTopic")  // ↳ Führt den Zweig aus, wenn method.Identifier.Text=="ContextTopic"
                    foreach(var word in method.DescendantNodes().OfType<LiteralExpressionSyntax>())context.Add(word.Token.ValueText);  // ↳ Verarbeitet jedes word aus method.DescendantNodes()…
                if(method.Identifier.Text=="Launch")  // ↳ Führt den Zweig aus, wenn method.Identifier.Text=="Launch"
                    foreach(var entry in method.DescendantNodes().OfType<CaseSwitchLabelSyntax>())routes.Add(entry.Value.ToString().Replace("Destination.",""));  // ↳ Verarbeitet jedes entry aus method.DescendantNodes()…
                if(method.Identifier.Text=="_Draw")  // ↳ Führt den Zweig aus, wenn method.Identifier.Text=="_Draw"
                    foreach(var entry in method.DescendantNodes().OfType<CaseSwitchLabelSyntax>())  // ↳ Verarbeitet jedes entry aus method.DescendantNodes()…
                        if(entry.Value is LiteralExpressionSyntax name)panels.Add(name.Token.ValueText);  // ↳ Ergänzt name.Token.ValueText in panels, falls entry.Value is LiteralExpressionSyntax…
            }  // ↳ Ende von Schleife über nodes.OfType<MethodDeclarati…
            foreach(var call in nodes.OfType<InvocationExpressionSyntax>()){  // ↳ Verarbeitet jedes call aus nodes.OfType<InvocationExpressionSyntax>()
                string id=call.Expression.ToString();  // ↳ Initialisiert id mit call.Expression.ToString()
                if(id is "RangeField" or "MeasureField" or "SearchField" or "Toggle" or "Choice"){fields++;continue;}  // ↳ Führt den Zweig aus, wenn id is "RangeField" or "MeasureField" or…
                if(id!="Button"||call.Ancestors().OfType<MethodDeclarationSyntax>().Any(m=>m.Identifier.Text=="Button"))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls id!="Button"||call.Ancestors()…
                buttons++;  // ↳ Erhöht buttons um eins
                var args=call.ArgumentList.Arguments;  // ↳ Initialisiert args mit call.ArgumentList.Arguments
                string Arg(string label,int i)=>args.FirstOrDefault(x=>x.NameColon?.Name.ToString()==label)?.Expression.ToString()??  // ↳ Definiert die lokale Funktion Arg
                    (i>=0&&args.Count>i&&args[i].NameColon==null?args[i].Expression.ToString():"");  // ↳ Ergänzt die Deklaration von Arg
                string blocked=Arg("blocked",-1);  // ↳ Initialisiert blocked mit Arg("blocked",-1)
                if(blocked!=""||Arg("enabled",7) is not ("" or "true")){  // ↳ Führt den Zweig aus, wenn blocked!=""||Arg("enabled",7) is not (""…
                    guards++;  // ↳ Erhöht guards um eins
                    if((blocked==""?Arg("advice",11):blocked) is "" or "null" or "\"\"")  // ↳ Ergänzt Path.GetFileName(file)+" ("+… in failures, falls (blocked==""?Arg("advice",11):blocked)…
                        failures.Add(Path.GetFileName(file)+" ("+(call.GetLocation().GetLineSpan().StartLinePosition.Line+1)+") ohne Sperrgrund");  // ↳ Ergänzt Path.GetFileName(file)+" ("+… in failures
                }  // ↳ Ende von Bedingung blocked!=""||Arg("enabled",7) is…
            }  // ↳ Ende von Schleife über nodes.OfType<InvocationExpre…
        }  // ↳ Ende von Schleife über Directory.EnumerateFiles…
        failures.AddRange(panels.Except(context).Select(x=>"Menü ohne Hilfe · "+x));  // ↳ Ruft failures.AddRange auf
        failures.AddRange(targets.Except(routes).Select(x=>"Sprungziel fehlt · "+x));  // ↳ Ruft failures.AddRange auf
        if(failures.Count>0||panels.Count==0||targets.Count==0||guards==0)  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls failures.Count>0||panels.Count=…
            throw new InvalidDataException("Bedienprüfung · "+string.Join(", ",failures));  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        Console.WriteLine($"OK BEDIENPRÜFUNG · {panels.Count} Menüfälle · {targets.Count} Navigationsziele · {buttons} Schaltflächenaufrufe, {guards} mit Sperrgrund · {fields} Feldaufrufe");  // ↳ Gibt $"OK BEDIENPRÜFUNG · {panels… aus
    }  // ↳ Ende von Check
}  // ↳ Ende von GuideAudit
