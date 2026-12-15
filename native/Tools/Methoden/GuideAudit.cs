using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Validate the current Godot client without executing any of its handlers.
internal static class GuideAudit
{
    internal static void Check(string root){
        int buttons=0,guards=0,fields=0;
        var panels=new HashSet<string>();
        var context=new HashSet<string>();
        var routes=new HashSet<string>();
        var targets=new HashSet<string>();
        var failures=new List<string>();
        foreach(var dir in new[]{"Tal","TalCore"})
        foreach(var file in Directory.EnumerateFiles(Path.Combine(root,dir),"*.cs")){
            var tree=CSharpSyntaxTree.ParseText(File.ReadAllText(file));
            var nodes=tree.GetRoot().DescendantNodes().ToArray();
            if(dir=="TalCore"){
                foreach(var e in nodes.OfType<EnumDeclarationSyntax>().Where(x=>x.Identifier.Text=="Destination"))
                    foreach(var m in e.Members)targets.Add(m.Identifier.Text);
                continue;
            }
            foreach(var method in nodes.OfType<MethodDeclarationSyntax>()){
                if(method.Identifier.Text=="ContextTopic")
                    foreach(var word in method.DescendantNodes().OfType<LiteralExpressionSyntax>())context.Add(word.Token.ValueText);
                if(method.Identifier.Text=="Launch")
                    foreach(var entry in method.DescendantNodes().OfType<CaseSwitchLabelSyntax>())routes.Add(entry.Value.ToString().Replace("Destination.",""));
                if(method.Identifier.Text=="_Draw")
                    foreach(var entry in method.DescendantNodes().OfType<CaseSwitchLabelSyntax>())
                        if(entry.Value is LiteralExpressionSyntax name)panels.Add(name.Token.ValueText);
            }
            foreach(var call in nodes.OfType<InvocationExpressionSyntax>()){
                string id=call.Expression.ToString();
                if(id is "RangeField" or "MeasureField" or "SearchField" or "Toggle" or "Choice"){fields++;continue;}
                if(id!="Button"||call.Ancestors().OfType<MethodDeclarationSyntax>().Any(m=>m.Identifier.Text=="Button"))continue;
                buttons++;
                var args=call.ArgumentList.Arguments;
                string Arg(string label,int i)=>args.FirstOrDefault(x=>x.NameColon?.Name.ToString()==label)?.Expression.ToString()??
                    (i>=0&&args.Count>i&&args[i].NameColon==null?args[i].Expression.ToString():"");
                string blocked=Arg("blocked",-1);
                if(blocked!=""||Arg("enabled",7) is not ("" or "true")){
                    guards++;
                    if((blocked==""?Arg("advice",11):blocked) is "" or "null" or "\"\"")
                        failures.Add(Path.GetFileName(file)+" ("+(call.GetLocation().GetLineSpan().StartLinePosition.Line+1)+") ohne Sperrgrund");
                }
            }
        }
        failures.AddRange(panels.Except(context).Select(x=>"Menü ohne Hilfe · "+x));
        failures.AddRange(targets.Except(routes).Select(x=>"Sprungziel fehlt · "+x));
        if(failures.Count>0||panels.Count==0||targets.Count==0||guards==0)
            throw new InvalidDataException("Bedienprüfung · "+string.Join(", ",failures));
        Console.WriteLine($"OK BEDIENPRÜFUNG · {panels.Count} Menüfälle · {targets.Count} Navigationsziele · {buttons} Schaltflächenaufrufe, {guards} mit Sperrgrund · {fields} Feldaufrufe");
    }
}
