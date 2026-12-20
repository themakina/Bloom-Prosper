using System.Buffers.Binary;  // ↳ Reihenfolge der vier Schlüsselbytes unabhängig vom Gerät festlegen
using System.Globalization;  // ↳ Zahlen ohne regionale Formate lesen und anzeigen
using System.Security.Cryptography;  // ↳ Standardverfahren für einen reproduzierbaren Textschlüssel
using System.Text;  // ↳ Gleichwertige Unicode-Schreibweisen vor dem Kodieren vereinheitlichen
namespace Tal;  // ↳ Eingabe bleibt auf der Seite der Spieloberfläche

internal readonly record struct SeedInput(string Text,uint Number,string? Error)  // ↳ Vorschau und Bestätigung prüfen mit derselben Regel
{  // ↳ Beginn der Eingabeprüfung
    internal string Preview=>Error??"Zum Nachspielen · "+Number.ToString(CultureInfo.InvariantCulture);  // ↳ Zum Teilen genügt die gespeicherte Zahl
    internal static SeedInput Read(string raw){  // ↳ Der Rohtext dient nur dem Vergleich mit dem sichtbaren Eingabefeld
        var text=raw.Trim();  // ↳ Beim Einfügen keine äußeren Leerzeichen übernehmen
        if(text.Length==0)return new(raw,0,"Gib eine Zahl oder einen Text ein.");  // ↳ Leere Eingaben erzeugen keinen Hof
        if(uint.TryParse(text,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out uint seed))return new(raw,seed,null);  // ↳ Gültige Zahlenschlüssel einschließlich Null bestehen unverändert fort
        var digits=text[0] is '+' or '-'?text.AsSpan(1):text.AsSpan();  // ↳ Auch negative Zahlen und übergroße Zahlen mit Vorzeichen prüfen
        bool numeric=!digits.IsEmpty;  // ↳ Ein einzelnes Zeichen kann bereits ein Textschlüssel sein
        foreach(var rune in digits.EnumerateRunes())if(!Rune.IsDigit(rune)){numeric=false;break;}  // ↳ Reine Ziffernfolgen niemals als Text umdeuten
        if(numeric)return new(raw,0,"Zahl von 0 bis 4294967295 mit Ziffern von 0 bis 9 eingeben.");  // ↳ Ungültige Zahlenschlüssel sichtbar ablehnen
        if(text.Length>128)return new(raw,0,"Bitte den Text auf höchstens 128 Zeichen kürzen.");  // ↳ Lange eingefügte Texte offen ablehnen statt unbemerkt abschneiden
        var bytes=Encoding.UTF8.GetBytes(text.Normalize(NormalizationForm.FormC));  // ↳ Beispielsweise beide Schreibweisen von ü identisch abbilden
        uint key=BinaryPrimitives.ReadUInt32BigEndian(SHA256.HashData(bytes));  // ↳ Erste vier Bytes des SHA-256-Werts mit höchstwertigem Byte zuerst
        return new(raw,key,null);  // ↳ Ausschließlich die Zahl wird an die Weltanlage übergeben
    }  // ↳ Ende der Schlüsselberechnung
}  // ↳ Ende der Eingabeprüfung
