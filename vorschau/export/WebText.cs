using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
namespace Tal;
internal static partial class WebText {
    internal static string Nfkc(string text) => OperatingSystem.IsBrowser() ? Native(text) : text.Normalize(System.Text.NormalizationForm.FormKC);
    [SupportedOSPlatform("browser")]
    [JSImport("globalThis.bloomNfkc")]
    private static partial string Native(string text);
}
