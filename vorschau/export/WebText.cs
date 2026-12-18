using System.Runtime.InteropServices.JavaScript;  // ↳ Importiert System.Runtime.InteropServices.JavaScript
using System.Runtime.Versioning;  // ↳ Importiert System.Runtime.Versioning
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu
internal static partial class WebText {  // ↳ Definiert die Klasse WebText
    internal static string Nfkc(string text) => OperatingSystem.IsBrowser() ? Native(text) : text.Normalize(System.Text.NormalizationForm.FormKC);  // ↳ Nfkc liefert je nach OperatingSystem.IsBrowser… entweder Native(text) oder text.Normalize…
    [SupportedOSPlatform("browser")]  // ↳ Definiert Native mit Rückgabetyp string
    [JSImport("globalThis.bloomNfkc")]  // ↳ Kennzeichnet die Deklaration mit JSImport("globalThis.bloomNfkc")
    private static partial string Native(string text);  // ↳ Ergänzt die Deklaration von Native
}  // ↳ Ende von WebText
