using Microsoft.CodeAnalysis;  // ↳ Importiert Microsoft.CodeAnalysis
using Microsoft.CodeAnalysis.CSharp;  // ↳ Importiert Microsoft.CodeAnalysis.CSharp
using Microsoft.CodeAnalysis.CSharp.Syntax;  // ↳ Importiert Microsoft.CodeAnalysis.CSharp.Syntax
using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Text.RegularExpressions;  // ↳ Importiert System.Text.RegularExpressions

// Die Quelldateien sind Eingabedaten. Es werden weder Projektdateien noch Zielprogramme geladen.
internal static class Zeilen  // ↳ Definiert die Klasse Zeilen
{  // ↳ Beginn von Zeilen
    static readonly CSharpParseOptions Options = new(LanguageVersion.Preview);  // ↳ Initialisiert Options mit eine neue Instanz mit (LanguageVersion.Preview)
    static string Kurz(SyntaxNode? node, int limit = 42)  // ↳ Definiert Kurz mit Rückgabetyp string
    {  // ↳ Beginn von Kurz
        if(node == null) return "";  // ↳ Liefert "", falls node == null
        var text = Regex.Replace(node.WithoutTrivia().ToString(), @"\s+", " ");  // ↳ Initialisiert text mit Regex.Replace(node.WithoutTrivia()…
        if(text.Length <= limit) return text;  // ↳ Liefert text, falls text.Length <= limit
        int split = text.LastIndexOfAny([' ', ',', '.', '(', ')', '[', ']', '+', '='], limit);  // ↳ Initialisiert split mit text.LastIndexOfAny([' ', ',', '.', '(', '…
        if(split < limit / 2) split = limit;  // ↳ Setzt split auf limit, falls split < limit / 2
        if(char.IsHighSurrogate(text[split - 1])) split--;  // ↳ Verringert split um eins, falls char.IsHighSurrogate(text[split - 1])
        return text[..split].TrimEnd() + "…";  // ↳ Liefert text[..split].TrimEnd() + "…"
    }  // ↳ Ende von Kurz

    static string Name(SyntaxNode? node) => node switch  // ↳ Name liefert den passenden Fall für node
    {  // ↳ Beginn von Name
        BaseTypeDeclarationSyntax t => t.Identifier.ValueText,  // ↳ Für BaseTypeDeclarationSyntax… gilt t.Identifier.ValueText
        MethodDeclarationSyntax m => m.Identifier.ValueText,  // ↳ Für MethodDeclarationSyntax m gilt m.Identifier.ValueText
        LocalFunctionStatementSyntax f => f.Identifier.ValueText,  // ↳ Für LocalFunctionStatementSynt… gilt f.Identifier.ValueText
        ConstructorDeclarationSyntax c => c.Identifier.ValueText,  // ↳ Für ConstructorDeclarationSynt… gilt c.Identifier.ValueText
        PropertyDeclarationSyntax p => p.Identifier.ValueText,  // ↳ Für PropertyDeclarationSyntax… gilt p.Identifier.ValueText
        AccessorDeclarationSyntax a => a.Keyword.ValueText,  // ↳ Für AccessorDeclarationSyntax… gilt a.Keyword.ValueText
        ForStatementSyntax => "Zählschleife",  // ↳ Für ForStatementSyntax gilt "Zählschleife"
        ForEachStatementSyntax f => "Schleife über " + Kurz(f.Expression,28),  // ↳ Für ForEachStatementSyntax f gilt "Schleife über " + Kurz(f.Expression,28)
        WhileStatementSyntax => "while-Schleife",  // ↳ Für WhileStatementSyntax gilt "while-Schleife"
        IfStatementSyntax i => "Bedingung " + Kurz(i.Condition,32),  // ↳ Für IfStatementSyntax i gilt "Bedingung " + Kurz(i.Condition,32)
        ElseClauseSyntax => "Alternativzweig",  // ↳ Für ElseClauseSyntax gilt "Alternativzweig"
        AnonymousFunctionExpressionSyntax => "anonyme Funktion",  // ↳ Für AnonymousFunctionExpressio… gilt "anonyme Funktion"
        SwitchStatementSyntax s => "Fallunterscheidung für " + Kurz(s.Expression),  // ↳ Für SwitchStatementSyntax s gilt "Fallunterscheidung für " + Kurz(s…
        TryStatementSyntax => "geschützter Abschnitt",  // ↳ Für TryStatementSyntax gilt "geschützter Abschnitt"
        CatchClauseSyntax => "Fehlerbehandlung",  // ↳ Für CatchClauseSyntax gilt "Fehlerbehandlung"
        FinallyClauseSyntax => "Aufräumarbeiten",  // ↳ Für FinallyClauseSyntax gilt "Aufräumarbeiten"
        UsingStatementSyntax => "Ressourcenblock",  // ↳ Für UsingStatementSyntax gilt "Ressourcenblock"
        LockStatementSyntax => "gesperrter Abschnitt",  // ↳ Für LockStatementSyntax gilt "gesperrter Abschnitt"
        InitializerExpressionSyntax => "Anfangswerte",  // ↳ Für InitializerExpressionSynta… gilt "Anfangswerte"
        NamespaceDeclarationSyntax space => Kurz(space.Name),  // ↳ Für NamespaceDeclarationSyntax… gilt Kurz(space.Name)
        _ => ""  // ↳ Für _ gilt ""
    };  // ↳ Ende von Name

    static string Aufruf(InvocationExpressionSyntax call)  // ↳ Definiert Aufruf mit Rückgabetyp string
    {  // ↳ Beginn von Aufruf
        string fn = call.Expression switch  // ↳ Initialisiert fn mit den passenden Fall für call.Expression
        {  // ↳ Beginn von Aufruf
            MemberAccessExpressionSyntax m => m.Name.Identifier.ValueText,  // ↳ Für MemberAccessExpressionSynt… gilt m.Name.Identifier.ValueText
            MemberBindingExpressionSyntax b => b.Name.Identifier.ValueText,  // ↳ Für MemberBindingExpressionSyn… gilt b.Name.Identifier.ValueText
            IdentifierNameSyntax id => id.Identifier.ValueText,  // ↳ Für IdentifierNameSyntax id gilt id.Identifier.ValueText
            GenericNameSyntax g => g.Identifier.ValueText,  // ↳ Für GenericNameSyntax g gilt g.Identifier.ValueText
            _ => Kurz(call.Expression,24)  // ↳ Für _ gilt Kurz(call.Expression,24)
        };  // ↳ Ende von Aufruf
        var args = call.ArgumentList.Arguments;  // ↳ Initialisiert args mit call.ArgumentList.Arguments
        string first = args.Count == 0 ? "" : Kurz(args[0].Expression,32);  // ↳ Initialisiert first mit je nach args.Count == 0 entweder "" oder Kurz(args[0]…
        var obj = call.Expression is MemberAccessExpressionSyntax access ? Kurz(access.Expression,25) : "";  // ↳ Initialisiert obj mit je nach call.Expression is… entweder Kurz(access… oder ""
        var who = obj == "" ? "" : " in " + obj;  // ↳ Initialisiert who mit je nach obj == "" entweder "" oder " in " + obj
        string label = args.Select(a => a.Expression).OfType<LiteralExpressionSyntax>()  // ↳ Initialisiert label mit args.Select(a => a… oder ersatzweise ""
            .FirstOrDefault(l => l.IsKind(SyntaxKind.StringLiteralExpression))?.Token.ValueText ?? "";  // ↳ Ergänzt die Argumente von args.Select(a => a…
        if(label.Length>58)label = "";  // ↳ Setzt label auf "", falls label.Length>58
        string what = label == "" ? first : "„" + label + "“";  // ↳ Initialisiert what mit je nach label == "" entweder first oder "„" + label + "“"
        return fn switch  // ↳ Liefert den passenden Fall für fn
        {  // ↳ Beginn von Aufruf
            "Check" or "Expect" or "Assert" or "Must" or "Require" or "Verify" => "Prüft " + what,  // ↳ Für "Check" or "Expect" or… gilt "Prüft " + what
            "Contains" or "ContainsKey" => "Sucht " + first + who,  // ↳ Für "Contains" or… gilt "Sucht " + first + who
            "Click" or "Hit" when label != "" => "Löst " + what + " im Test aus",  // ↳ Für "Click" or "Hit" gilt "Löst " + what + " im Test aus"
            "Button" when label != "" => "Bietet " + what + " als Aktion an",  // ↳ Für "Button" gilt "Bietet " + what + " als Aktion an"
            "Hint" or "Toast" when label != "" => "Zeigt den Hinweis " + what,  // ↳ Für "Hint" or "Toast" gilt "Zeigt den Hinweis " + what
            "T" when label != "" => "Zeichnet den Text " + what,  // ↳ Für "T" gilt "Zeichnet den Text " + what
            "Print" or "WriteLine" or "Write" => "Gibt " + what + " aus",  // ↳ Für "Print" or "WriteLine" or… gilt "Gibt " + what + " aus"
            "AddChild" => "Hängt " + first + " in den Szenenbaum ein",  // ↳ Für "AddChild" gilt "Hängt " + first + " in den Szenenbaum…
            "QueueFree" => "Merkt " + (obj == "" ? "den Knoten" : obj) + " zum Freigeben vor",  // ↳ Für "QueueFree" gilt "Merkt " + (obj == "" ? "den Knoten" : obj…
            "Add" when obj != "" => "Ergänzt " + first + who,  // ↳ Für "Add" gilt "Ergänzt " + first + who
            "Remove" when obj != "" => "Entfernt " + first + " aus " + obj,  // ↳ Für "Remove" gilt "Entfernt " + first + " aus " + obj
            "Clear" when obj != "" => "Leert " + obj,  // ↳ Für "Clear" gilt "Leert " + obj
            "Reload" => "Lädt " + (first == "" ? "den Zustand" : first) + " neu",  // ↳ Für "Reload" gilt "Lädt " + (first == "" ? "den Zustand" :…
            "Encode" => "Kodiert " + first, "Decode" => "Dekodiert " + first,  // ↳ Für "Encode" gilt "Kodiert " + first
            "Advance" when first != "" => "Rückt die Simulation um " + first + " vor",  // ↳ Für "Advance" gilt "Rückt die Simulation um " + first + "…
            "Accept" => "Prüft den Erfolg von " + first,  // ↳ Für "Accept" gilt "Prüft den Erfolg von " + first
            "No" when label != "" => "Meldet die Ablehnung " + what,  // ↳ Für "No" gilt "Meldet die Ablehnung " + what
            "Yes" when label != "" => "Meldet den Erfolg " + what,  // ↳ Für "Yes" gilt "Meldet den Erfolg " + what
            "Order" when label != "" => "Fordert die Aktion " + what + " an",  // ↳ Für "Order" gilt "Fordert die Aktion " + what + " an"
            "Save" => "Speichert über " + Kurz(call.Expression),  // ↳ Für "Save" gilt "Speichert über " + Kurz(call.Expression)
            "Dispose" => "Gibt " + (obj == "" ? "die Ressource" : obj) + " frei",  // ↳ Für "Dispose" gilt "Gibt " + (obj == "" ? "die Ressource" :…
            "Append" when obj != "" => "Hängt " + first + " an " + obj + " an",  // ↳ Für "Append" gilt "Hängt " + first + " an " + obj + " an"
            "Push" when obj != "" => "Legt " + first + " auf " + obj,  // ↳ Für "Push" gilt "Legt " + first + " auf " + obj
            _ => "Ruft " + (obj != "" && obj.Length < 18 ? obj + "." : "") + fn +  // ↳ Für _ gilt "Ruft " + (obj != "" && obj.Length < 18 ?…
                (args.Count == 1 && first.Length is > 0 and < 23 ? " mit " + first : "") + " auf"  // ↳ Vervollständigt den Rückgabewert von Aufruf
        };  // ↳ Ende von Aufruf
    }  // ↳ Ende von Aufruf

    static string Wert(ExpressionSyntax? expr) => expr switch  // ↳ Wert liefert den passenden Fall für expr
    {  // ↳ Beginn von Wert
        null => "ohne Wert",  // ↳ Für null gilt "ohne Wert"
        InvocationExpressionSyntax {Expression: MemberAccessExpressionSyntax m} c => m.Name.Identifier.ValueText switch  // ↳ Für InvocationExpressionSyntax… gilt den passenden Fall für m.Name.Identifier.ValueText
        {  // ↳ Beginn von Wert
            "Min" when m.Expression is IdentifierNameSyntax {Identifier.ValueText:"Math" or "MathF" or "Mathf"} => "den kleineren Wert aus " + Kurz(c.ArgumentList),  // ↳ Für "Min" gilt "den kleineren Wert aus " + Kurz(c…
            "Max" when m.Expression is IdentifierNameSyntax {Identifier.ValueText:"Math" or "MathF" or "Mathf"} => "den größeren Wert aus " + Kurz(c.ArgumentList),  // ↳ Für "Max" gilt "den größeren Wert aus " + Kurz(c…
            "Clamp" => "den begrenzten Wert aus " + Kurz(c.ArgumentList),  // ↳ Für "Clamp" gilt "den begrenzten Wert aus " + Kurz(c…
            "Round" => "den gerundeten Wert aus " + Kurz(c.ArgumentList),  // ↳ Für "Round" gilt "den gerundeten Wert aus " + Kurz(c…
            "Ceiling" => "den aufgerundeten Wert aus " + Kurz(c.ArgumentList),  // ↳ Für "Ceiling" gilt "den aufgerundeten Wert aus " + Kurz(c…
            "Floor" => "den abgerundeten Wert aus " + Kurz(c.ArgumentList),  // ↳ Für "Floor" gilt "den abgerundeten Wert aus " + Kurz(c…
            "ToArray" => "ein Array aus " + Kurz(m.Expression),  // ↳ Für "ToArray" gilt "ein Array aus " + Kurz(m.Expression)
            "ToList" => "eine Liste aus " + Kurz(m.Expression),  // ↳ Für "ToList" gilt "eine Liste aus " + Kurz(m.Expression)
            "FirstOrDefault" => "den ersten Treffer oder den Standardwert aus " + Kurz(m.Expression,24),  // ↳ Für "FirstOrDefault" gilt "den ersten Treffer oder den Standardwert…
            "Single" => "den eindeutigen Treffer aus " + Kurz(m.Expression,28),  // ↳ Für "Single" gilt "den eindeutigen Treffer aus " + Kurz(m…
            "Any" => "ob es einen Treffer in " + Kurz(m.Expression,29) + " gibt",  // ↳ Für "Any" gilt "ob es einen Treffer in " + Kurz(m…
            "Sum" => "die Summe für " + Kurz(m.Expression),  // ↳ Für "Sum" gilt "die Summe für " + Kurz(m.Expression)
            "Where" => "die Auswahl nach " + Kurz(c.ArgumentList),  // ↳ Für "Where" gilt "die Auswahl nach " + Kurz(c.ArgumentList)
            _ => Kurz(c)  // ↳ Für _ gilt Kurz(c)
        },  // ↳ Ende von Wert
        BinaryExpressionSyntax b when b.IsKind(SyntaxKind.CoalesceExpression) => Kurz(b.Left,20) + " oder ersatzweise " + Kurz(b.Right,20),  // ↳ Für BinaryExpressionSyntax b gilt Kurz(b.Left,20) + " oder ersatzweise " +…
        ConditionalExpressionSyntax c => "je nach " + Kurz(c.Condition,25) + " entweder " + Kurz(c.WhenTrue,17) + " oder " + Kurz(c.WhenFalse,17),  // ↳ Für ConditionalExpressionSynta… gilt "je nach " + Kurz(c.Condition,25) + "…
        ObjectCreationExpressionSyntax o => "ein neues Objekt vom Typ " + Kurz(o.Type),  // ↳ Für ObjectCreationExpressionSy… gilt "ein neues Objekt vom Typ " + Kurz(o.Type)
        ImplicitObjectCreationExpressionSyntax o => "eine neue Instanz mit " + Kurz(o.ArgumentList),  // ↳ Für ImplicitObjectCreationExpr… gilt "eine neue Instanz mit " + Kurz(o…
        WithExpressionSyntax w => "eine Kopie von " + Kurz(w.Expression) + " mit angepassten Werten",  // ↳ Für WithExpressionSyntax w gilt "eine Kopie von " + Kurz(w.Expression) + "…
        SwitchExpressionSyntax s => "den passenden Fall für " + Kurz(s.GoverningExpression),  // ↳ Für SwitchExpressionSyntax s gilt "den passenden Fall für " + Kurz(s…
        _ => Kurz(expr)  // ↳ Für _ gilt Kurz(expr)
    };  // ↳ Ende von Wert

    static string Aenderung(AssignmentExpressionSyntax a)  // ↳ Definiert Aenderung mit Rückgabetyp string
    {  // ↳ Beginn von Aenderung
        var left = Kurz(a.Left,30);  // ↳ Initialisiert left mit Kurz(a.Left,30)
        var right = Kurz(a.Right,30);  // ↳ Initialisiert right mit Kurz(a.Right,30)
        return a.OperatorToken.Text switch  // ↳ Liefert den passenden Fall für a.OperatorToken.Text
        {  // ↳ Beginn von Aenderung
            "+=" => "Ergänzt " + left + " um " + right,  // ↳ Für "+=" gilt "Ergänzt " + left + " um " + right
            "-=" => "Zieht " + right + " von " + left + " ab",  // ↳ Für "-=" gilt "Zieht " + right + " von " + left + " ab"
            "*=" => "Multipliziert " + left + " mit " + right,  // ↳ Für "*=" gilt "Multipliziert " + left + " mit " + right
            "/=" => "Teilt " + left + " durch " + right,  // ↳ Für "/=" gilt "Teilt " + left + " durch " + right
            "??=" => "Setzt " + left + " nur dann auf " + right + ", wenn der Wert fehlt",  // ↳ Für "??=" gilt "Setzt " + left + " nur dann auf " + right…
            "=" => "Setzt " + left + " auf " + Wert(a.Right),  // ↳ Für "=" gilt "Setzt " + left + " auf " + Wert(a.Right)
            _ => "Aktualisiert " + left + " über " + a.OperatorToken.Text + " mit " + right  // ↳ Für _ gilt "Aktualisiert " + left + " über " + a…
        };  // ↳ Ende von Aenderung
    }  // ↳ Ende von Aenderung

    static string Aktion(SyntaxNode? n) => n switch  // ↳ Aktion liefert den passenden Fall für n
    {  // ↳ Beginn von Aktion
        ExpressionStatementSyntax x => Aktion(x.Expression),  // ↳ Für ExpressionStatementSyntax… gilt Aktion(x.Expression)
        AssignmentExpressionSyntax a => Aenderung(a),  // ↳ Für AssignmentExpressionSyntax… gilt Aenderung(a)
        InvocationExpressionSyntax call => Aufruf(call),  // ↳ Für InvocationExpressionSyntax… gilt Aufruf(call)
        ReturnStatementSyntax {Expression: null} => "Beendet den Aufruf",  // ↳ Für ReturnStatementSyntax… gilt "Beendet den Aufruf"
        ReturnStatementSyntax {Expression: {} e} => e is InvocationExpressionSyntax call && call.Expression.ToString() is "Yes" or "No"  // ↳ Für ReturnStatementSyntax… gilt je nach e is InvocationExpression… entweder Aufruf(call) oder "Liefert " + Wert…
            ? Aufruf(call) : "Liefert " + Wert(e),  // ↳ Ergänzt die Deklaration von Aktion
        ThrowStatementSyntax t => t.Expression == null ? "Gibt den Fehler weiter" : "Bricht mit " + Kurz(t.Expression) + " ab",  // ↳ Für ThrowStatementSyntax t gilt je nach t.Expression == null entweder "Gibt den Fehler… oder "Bricht mit " +…
        ContinueStatementSyntax => "Wechselt zum nächsten Durchlauf",  // ↳ Für ContinueStatementSyntax gilt "Wechselt zum nächsten Durchlauf"
        BreakStatementSyntax => "Verlässt den aktuellen Fall oder die Schleife",  // ↳ Für BreakStatementSyntax gilt "Verlässt den aktuellen Fall oder die…
        YieldStatementSyntax y => y.Expression == null ? "Beendet die Folge" : "Gibt " + Kurz(y.Expression) + " als nächsten Wert aus",  // ↳ Für YieldStatementSyntax y gilt je nach y.Expression == null entweder "Beendet die… oder "Gibt " + Kurz(y…
        PostfixUnaryExpressionSyntax p when p.IsKind(SyntaxKind.PostIncrementExpression) => "Erhöht " + Kurz(p.Operand) + " um eins",  // ↳ Für PostfixUnaryExpressionSynt… gilt "Erhöht " + Kurz(p.Operand) + " um eins"
        PostfixUnaryExpressionSyntax p when p.IsKind(SyntaxKind.PostDecrementExpression) => "Verringert " + Kurz(p.Operand) + " um eins",  // ↳ Für PostfixUnaryExpressionSynt… gilt "Verringert " + Kurz(p.Operand) + " um…
        _ => ""  // ↳ Für _ gilt ""
    };  // ↳ Ende von Aktion

    static string Deklaration(VariableDeclarationSyntax v)  // ↳ Definiert Deklaration mit Rückgabetyp string
    {  // ↳ Beginn von Deklaration
        var names = string.Join(", ",v.Variables.Select(x=>x.Identifier.ValueText));  // ↳ Initialisiert names mit string.Join(", ",v.Variables.Select(x=>x…
        if(v.Variables.Count!=1 || v.Variables[0].Initializer is not {} start)  // ↳ Liefert "Legt " + names + " vom Typ " + Kurz(v…, falls v.Variables.Count!=1 || v.Variables[0]…
            return "Legt " + names + " vom Typ " + Kurz(v.Type) + " an";  // ↳ Liefert "Legt " + names + " vom Typ " + Kurz(v…
        return "Initialisiert " + names + " mit " + Wert(start.Value);  // ↳ Liefert "Initialisiert " + names + " mit " + Wert…
    }  // ↳ Ende von Deklaration

    static string Zweig(IfStatementSyntax i)  // ↳ Definiert Zweig mit Rückgabetyp string
    {  // ↳ Beginn von Zweig
        string action = Aktion(i.Statement);  // ↳ Initialisiert action mit Aktion(i.Statement)
        string condition = Kurz(i.Condition,40);  // ↳ Initialisiert condition mit Kurz(i.Condition,40)
        return action == "" ? "Führt den Zweig aus, wenn " + condition :  // ↳ Liefert je nach action == "" entweder "Führt den Zweig… oder action + ", falls…
            action + ", falls " + condition;  // ↳ Verknüpft die Teilausdrücke mit +
    }  // ↳ Ende von Zweig

    static string Erklaere(SyntaxNode n) => n switch  // ↳ Erklaere liefert den passenden Fall für n
    {  // ↳ Beginn von Erklaere
        UsingDirectiveSyntax u when u.Alias != null => "Verwendet " + Kurz(u.Alias.Name) + " als Kürzel für " + Kurz(u.Name),  // ↳ Für UsingDirectiveSyntax u gilt "Verwendet " + Kurz(u.Alias.Name) + " als…
        UsingDirectiveSyntax u => "Importiert " + Kurz(u.Name),  // ↳ Für UsingDirectiveSyntax u gilt "Importiert " + Kurz(u.Name)
        BaseNamespaceDeclarationSyntax b => "Ordnet die Typen dem Namensraum " + Kurz(b.Name) + " zu",  // ↳ Für BaseNamespaceDeclarationSy… gilt "Ordnet die Typen dem Namensraum " + Kurz…
        BaseTypeDeclarationSyntax b => "Definiert " + b.Keyword() + " " + Name(b) + (b.BaseList==null ? "" : " mit " + Kurz(b.BaseList.Types.First())),  // ↳ Für BaseTypeDeclarationSyntax… gilt "Definiert " + b.Keyword() + " " + Name(b)…
        MethodDeclarationSyntax m when m.ExpressionBody != null => Name(m) + " liefert " + Wert(m.ExpressionBody.Expression),  // ↳ Für MethodDeclarationSyntax m gilt Name(m) + " liefert " + Wert(m…
        MethodDeclarationSyntax m => m.ReturnType.ToString()=="void" ? "Definiert die Aktion " + Name(m) : "Definiert " + Name(m) + " mit Rückgabetyp " + Kurz(m.ReturnType),  // ↳ Für MethodDeclarationSyntax m gilt je nach m.ReturnType.ToString()=… entweder "Definiert die… oder "Definiert " +…
        LocalFunctionStatementSyntax m => "Definiert die lokale Funktion " + Name(m),  // ↳ Für LocalFunctionStatementSynt… gilt "Definiert die lokale Funktion " + Name(m)
        ConstructorDeclarationSyntax c => "Initialisiert eine Instanz von " + Name(c),  // ↳ Für ConstructorDeclarationSynt… gilt "Initialisiert eine Instanz von " + Name(c…
        PropertyDeclarationSyntax p when p.ExpressionBody != null => Name(p) + " liefert " + Wert(p.ExpressionBody.Expression),  // ↳ Für PropertyDeclarationSyntax… gilt Name(p) + " liefert " + Wert(p…
        PropertyDeclarationSyntax p => "Definiert die Eigenschaft " + Name(p) + " vom Typ " + Kurz(p.Type),  // ↳ Für PropertyDeclarationSyntax… gilt "Definiert die Eigenschaft " + Name(p) + "…
        ParameterSyntax p => "Übernimmt " + p.Identifier.ValueText + (p.Type == null ? "" : " vom Typ " + Kurz(p.Type)),  // ↳ Für ParameterSyntax p gilt "Übernimmt " + p.Identifier.ValueText + (p…
        AttributeListSyntax a => "Kennzeichnet die Deklaration mit " + Kurz(a.Attributes.First()),  // ↳ Für AttributeListSyntax a gilt "Kennzeichnet die Deklaration mit " + Kurz…
        EnumMemberDeclarationSyntax e => "Definiert den Auswahlwert " + e.Identifier.ValueText,  // ↳ Für EnumMemberDeclarationSynta… gilt "Definiert den Auswahlwert " + e…
        FieldDeclarationSyntax f => Deklaration(f.Declaration),  // ↳ Für FieldDeclarationSyntax f gilt Deklaration(f.Declaration)
        LocalDeclarationStatementSyntax d => Deklaration(d.Declaration),  // ↳ Für LocalDeclarationStatementS… gilt Deklaration(d.Declaration)
        IfStatementSyntax i => Zweig(i),  // ↳ Für IfStatementSyntax i gilt Zweig(i)
        ElseClauseSyntax {Statement: IfStatementSyntax i} => "Sonst gilt die Bedingung " + Kurz(i.Condition),  // ↳ Für ElseClauseSyntax… gilt "Sonst gilt die Bedingung " + Kurz(i…
        ElseClauseSyntax => "Führt den Alternativzweig aus",  // ↳ Für ElseClauseSyntax gilt "Führt den Alternativzweig aus"
        ForEachStatementSyntax f => "Verarbeitet jedes " + f.Identifier.Text + " aus " + Kurz(f.Expression),  // ↳ Für ForEachStatementSyntax f gilt "Verarbeitet jedes " + f.Identifier.Text +…
        ForStatementSyntax f => "Wiederholt den Schritt, solange " + (f.Condition==null ? "kein Abbruch erfolgt" : Kurz(f.Condition)),  // ↳ Für ForStatementSyntax f gilt "Wiederholt den Schritt, solange " + (f…
        WhileStatementSyntax w => "Wiederholt den Block, solange " + Kurz(w.Condition),  // ↳ Für WhileStatementSyntax w gilt "Wiederholt den Block, solange " + Kurz(w…
        DoStatementSyntax => "Durchläuft den Block mindestens einmal",  // ↳ Für DoStatementSyntax gilt "Durchläuft den Block mindestens einmal"
        UsingStatementSyntax u => "Begrenzt die Lebensdauer von " + Kurz(u.Declaration ?? (SyntaxNode?)u.Expression),  // ↳ Für UsingStatementSyntax u gilt "Begrenzt die Lebensdauer von " + Kurz(u…
        LockStatementSyntax l => "Schützt den Zugriff über " + Kurz(l.Expression),  // ↳ Für LockStatementSyntax l gilt "Schützt den Zugriff über " + Kurz(l…
        TryStatementSyntax => "Beginnt den Abschnitt mit Fehlerbehandlung",  // ↳ Für TryStatementSyntax gilt "Beginnt den Abschnitt mit…
        CatchClauseSyntax c => "Behandelt " + (c.Declaration == null ? "aufgetretene Fehler" : Kurz(c.Declaration.Type)),  // ↳ Für CatchClauseSyntax c gilt "Behandelt " + (c.Declaration == null ?…
        FinallyClauseSyntax => "Führt die Abschlussarbeiten auch im Fehlerfall aus",  // ↳ Für FinallyClauseSyntax gilt "Führt die Abschlussarbeiten auch im…
        SwitchStatementSyntax s => "Wählt den Fall für " + Kurz(s.Expression),  // ↳ Für SwitchStatementSyntax s gilt "Wählt den Fall für " + Kurz(s.Expression)
        SwitchExpressionArmSyntax a => "Für " + Kurz(a.Pattern,26) + " gilt " + Wert(a.Expression),  // ↳ Für SwitchExpressionArmSyntax… gilt "Für " + Kurz(a.Pattern,26) + " gilt " +…
        CaseSwitchLabelSyntax s => "Behandelt den Wert " + Kurz(s.Value),  // ↳ Für CaseSwitchLabelSyntax s gilt "Behandelt den Wert " + Kurz(s.Value)
        DefaultSwitchLabelSyntax => "Behandelt alle übrigen Werte",  // ↳ Für DefaultSwitchLabelSyntax gilt "Behandelt alle übrigen Werte"
        ArgumentSyntax a => "Übergibt " + Kurz(a.Expression),  // ↳ Für ArgumentSyntax a gilt "Übergibt " + Kurz(a.Expression)
        BinaryExpressionSyntax b => "Verknüpft die Teilausdrücke mit " + b.OperatorToken.Text,  // ↳ Für BinaryExpressionSyntax b gilt "Verknüpft die Teilausdrücke mit " + b…
        ArrowExpressionClauseSyntax a => "Bestimmt das Ergebnis aus " + Kurz(a.Expression),  // ↳ Für ArrowExpressionClauseSynta… gilt "Bestimmt das Ergebnis aus " + Kurz(a…
        _ => Aktion(n)  // ↳ Für _ gilt Aktion(n)
    };  // ↳ Ende von Erklaere

    static string Keyword(this BaseTypeDeclarationSyntax decl) => decl switch  // ↳ Keyword liefert den passenden Fall für decl
    {  // ↳ Beginn von Keyword
        EnumDeclarationSyntax => "die Aufzählung",  // ↳ Für EnumDeclarationSyntax gilt "die Aufzählung"
        RecordDeclarationSyntax => "den Datensatz",  // ↳ Für RecordDeclarationSyntax gilt "den Datensatz"
        InterfaceDeclarationSyntax => "die Schnittstelle",  // ↳ Für InterfaceDeclarationSyntax gilt "die Schnittstelle"
        StructDeclarationSyntax => "die Wertstruktur",  // ↳ Für StructDeclarationSyntax gilt "die Wertstruktur"
        _ => "die Klasse"  // ↳ Für _ gilt "die Klasse"
    };  // ↳ Ende von Keyword

    // Der erste Token bestimmt die Anweisung. In Rohtexten bleibt jede Einrückung unverändert.
    static string Hinweis(SyntaxToken token,string scope)  // ↳ Definiert Hinweis mit Rückgabetyp string
    {  // ↳ Beginn von Hinweis
        if(token.Parent == null) return "";  // ↳ Liefert "", falls token.Parent == null
        var ancestors = token.Parent.AncestorsAndSelf().ToArray();  // ↳ Initialisiert ancestors mit ein Array aus token.Parent.AncestorsAndSelf()
        if(token.IsKind(SyntaxKind.CloseBraceToken) || token.IsKind(SyntaxKind.OpenBraceToken))  // ↳ Führt den Zweig aus, wenn token.IsKind(SyntaxKind.CloseBraceToken)…
        {  // ↳ Beginn von Bedingung token.IsKind(SyntaxKind…
            var part = ancestors.Select(Name).FirstOrDefault(name => name.Length > 0) ?? scope;  // ↳ Initialisiert part mit ancestors.Select… oder ersatzweise scope
            return (token.Text == "}" ? "Ende" : "Beginn") + (part=="" ? " des Blocks" : " von " + part);  // ↳ Liefert (token.Text == "}" ? "Ende" : "Beginn") +…
        }  // ↳ Ende von Bedingung token.IsKind(SyntaxKind…
        foreach(var n in ancestors.Reverse())  // ↳ Verarbeitet jedes n aus ancestors.Reverse()
        {  // ↳ Beginn von Schleife über ancestors.Reverse()
            if(n.SpanStart != token.SpanStart || n is CompilationUnitSyntax or GlobalStatementSyntax) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls n.SpanStart != token.SpanStart || n is…
            var text = Erklaere(n);  // ↳ Initialisiert text mit Erklaere(n)
            if(text != "") return text;  // ↳ Liefert text, falls text != ""
        }  // ↳ Ende von Schleife über ancestors.Reverse()
        var context = ancestors.FirstOrDefault(n=>n is StatementSyntax or MemberDeclarationSyntax or InvocationExpressionSyntax);  // ↳ Initialisiert context mit den ersten Treffer oder den Standardwert aus ancestors
        if(context is InvocationExpressionSyntax call) return "Ergänzt die Argumente von " + Kurz(call.Expression,28);  // ↳ Liefert "Ergänzt die Argumente von " + Kurz(call…, falls context is InvocationExpressionSyntax…
        if(context is ReturnStatementSyntax) return "Vervollständigt den Rückgabewert von " + scope;  // ↳ Liefert "Vervollständigt den Rückgabewert von " +…, falls context is ReturnStatementSyntax
        if(context is IfStatementSyntax i) return "Ergänzt die Bedingung " + Kurz(i.Condition);  // ↳ Liefert "Ergänzt die Bedingung " + Kurz(i…, falls context is IfStatementSyntax i
        if(context is LocalDeclarationStatementSyntax d) return "Ergänzt den Wert für " + d.Declaration.Variables.First().Identifier.Text;  // ↳ Liefert "Ergänzt den Wert für " + d.Declaration…, falls context is LocalDeclarationStatementSynt…
        if(context is FieldDeclarationSyntax f) return "Ergänzt das Feld " + f.Declaration.Variables.First().Identifier.Text;  // ↳ Liefert "Ergänzt das Feld " + f.Declaration…, falls context is FieldDeclarationSyntax f
        if(context is ExpressionStatementSyntax {Expression: AssignmentExpressionSyntax a}) return "Vervollständigt die Zuweisung an " + Kurz(a.Left);  // ↳ Liefert "Vervollständigt die Zuweisung an " + Kurz…, falls context is ExpressionStatementSyntax…
        if(context != null && Name(context) != "")return "Ergänzt die Deklaration von " + Name(context);  // ↳ Liefert "Ergänzt die Deklaration von " + Name…, falls context != null && Name(context) != ""
        return "Setzt " + (scope.Length>0 ? scope : "den Ausdruck") + " fort";  // ↳ Liefert "Setzt " + (scope.Length>0 ? scope : "den…
    }  // ↳ Ende von Hinweis

    static object[] Analysiere(string file,string source)  // ↳ Definiert Analysiere mit Rückgabetyp object[]
    {  // ↳ Beginn von Analysiere
        var tree = CSharpSyntaxTree.ParseText(source,Options,file);  // ↳ Initialisiert tree mit CSharpSyntaxTree.ParseText(source,Options…
        var root = tree.GetCompilationUnitRoot();  // ↳ Initialisiert root mit tree.GetCompilationUnitRoot()
        if(tree.GetDiagnostics().FirstOrDefault(d=>d.Severity==DiagnosticSeverity.Error) is {} error)  // ↳ Lehnt die Eingabe mit FormatException ab, falls tree.GetDiagnostics().FirstOrDefault(d…
            throw new FormatException(error.ToString());  // ↳ Lehnt die Eingabe mit FormatException ab
        var lines = tree.GetText().Lines;  // ↳ Initialisiert lines mit tree.GetText().Lines
        var entries = new object[lines.Count];  // ↳ Initialisiert entries mit new object[lines.Count]
        var protectedLines = new HashSet<int>();  // ↳ Initialisiert protectedLines mit ein neues Objekt vom Typ HashSet<int>
        foreach(var trivia in root.DescendantTrivia())  // ↳ Verarbeitet jedes trivia aus root.DescendantTrivia()
        {  // ↳ Beginn von Schleife über root.DescendantTrivia()
            if(trivia.IsKind(SyntaxKind.WhitespaceTrivia) || trivia.IsKind(SyntaxKind.EndOfLineTrivia))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls trivia.IsKind(SyntaxKind…
            var span = trivia.GetLocation().GetLineSpan();  // ↳ Initialisiert span mit trivia.GetLocation().GetLineSpan()
            for(int i=span.StartLinePosition.Line; i<span.EndLinePosition.Line; i++) protectedLines.Add(i);  // ↳ Wiederholt den Schritt, solange i<span.EndLinePosition.Line
        }  // ↳ Ende von Schleife über root.DescendantTrivia()
        foreach(var token in root.DescendantTokens())  // ↳ Verarbeitet jedes token aus root.DescendantTokens()
        {  // ↳ Beginn von Schleife über root.DescendantTokens()
            var span = token.GetLocation().GetLineSpan();  // ↳ Initialisiert span mit token.GetLocation().GetLineSpan()
            var index = span.StartLinePosition.Line;  // ↳ Initialisiert index mit span.StartLinePosition.Line
            for(int i=index;i<span.EndLinePosition.Line;i++)protectedLines.Add(i);  // ↳ Wiederholt den Schritt, solange i<span.EndLinePosition.Line
            if(entries[index]!=null || token.Span.IsEmpty || token.Parent==null) continue;  // ↳ Wechselt zum nächsten Durchlauf, falls entries[index]!=null || token.Span…
            var owner = token.Parent.AncestorsAndSelf().FirstOrDefault(n=>n is BaseMethodDeclarationSyntax  // ↳ Initialisiert owner mit den ersten Treffer oder den Standardwert aus token.Parent…
                or LocalFunctionStatementSyntax or BaseTypeDeclarationSyntax or PropertyDeclarationSyntax);  // ↳ Ergänzt die Argumente von token.Parent.AncestorsAndSel…
            var scope = Name(owner);  // ↳ Initialisiert scope mit Name(owner)
            var text = Hinweis(token,scope);  // ↳ Initialisiert text mit Hinweis(token,scope)
            entries[index] = new[]{scope,text};  // ↳ Setzt entries[index] auf new[]{scope,text}
        }  // ↳ Ende von Schleife über root.DescendantTokens()
        return lines.Select(line=> (object)new { keep=protectedLines.Contains(line.LineNumber),note=entries[line.LineNumber] }).ToArray();  // ↳ Liefert ein Array aus lines.Select(line=> (object)new { keep…
    }  // ↳ Ende von Analysiere

    internal static void Pruefe()  // ↳ Definiert die Aktion Pruefe
    {  // ↳ Beginn von Pruefe
        var pairs = JsonSerializer.Deserialize<Dictionary<string,string[]>>(Console.OpenStandardInput())!;  // ↳ Initialisiert pairs mit JsonSerializer.Deserialize<Dictionary<stri…
        foreach(var (file, versions) in pairs)  // ↳ Setzt Pruefe fort
        {  // ↳ Beginn von Pruefe
            foreach(var options in new[]{Options, Options.WithPreprocessorSymbols("DEBUG","PREVIOUS_STAND")})  // ↳ Verarbeitet jedes options aus new[]{Options, Options…
            {  // ↳ Beginn von Schleife über new[]{Options, Options…
                var a = CSharpSyntaxTree.ParseText(versions[0],options,file);  // ↳ Initialisiert a mit CSharpSyntaxTree.ParseText(versions[0]…
                var b = CSharpSyntaxTree.ParseText(versions[1],options,file);  // ↳ Initialisiert b mit CSharpSyntaxTree.ParseText(versions[1]…
                if(!a.IsEquivalentTo(b) || !a.GetRoot().DescendantTokens().Select(t=>t.Text)  // ↳ Lehnt die Eingabe mit FormatException ab, falls !a.IsEquivalentTo(b) || !a.GetRoot()…
                        .SequenceEqual(b.GetRoot().DescendantTokens().Select(t=>t.Text)))  // ↳ Ergänzt die Argumente von a.GetRoot().DescendantTokens…
                    throw new FormatException("Abweichende C#-Semantik in " + file);  // ↳ Lehnt die Eingabe mit FormatException ab
            }  // ↳ Ende von Schleife über new[]{Options, Options…
        }  // ↳ Ende von Pruefe
        Console.WriteLine($"OK · {pairs.Count} C#-Dateien mit identischer Syntax und Tokenfolge in beiden Konfigurationen");  // ↳ Gibt $"OK · {pairs.Count} C#-Dateien… aus
    }  // ↳ Ende von Pruefe

    internal static void Schreibe()  // ↳ Definiert die Aktion Schreibe
    {  // ↳ Beginn von Schreibe
        var files = JsonSerializer.Deserialize<Dictionary<string,string>>(Console.OpenStandardInput())!;  // ↳ Initialisiert files mit JsonSerializer.Deserialize<Dictionary<stri…
        Console.Write(JsonSerializer.Serialize(files.ToDictionary(k=>k.Key,k=>Analysiere(k.Key,k.Value))));  // ↳ Gibt JsonSerializer.Serialize(files… aus
    }  // ↳ Ende von Schreibe
}  // ↳ Ende von Zeilen
