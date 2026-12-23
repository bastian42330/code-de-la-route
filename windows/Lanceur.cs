// Lanceur Windows : copie l'application contenue dans l'exe, puis l'ouvre dans sa propre fenêtre.
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Réviser le code de la route")]
[assembly: AssemblyProduct("Réviser le code de la route")]
[assembly: AssemblyVersion("1.0.0.0")]

static class Lanceur
{
    [STAThread]
    static void Main()
    {
        try
        {
            string page = Extraire();
            string edge = TrouverEdge();
            if (edge != null)
                Process.Start(new ProcessStartInfo(edge, "--app=\"" + new Uri(page).AbsoluteUri + "\"") { UseShellExecute = false });
            else
                Process.Start(page); // sans Edge : navigateur par défaut
        }
        catch (Exception e)
        {
            MessageBox.Show("L'application n'a pas pu s'ouvrir.\n\n" + e.Message, "Réviser le code de la route",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    static string Extraire()
    {
        string dossier = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CodeDeLaRoute");
        Directory.CreateDirectory(dossier);
        string page = Path.Combine(dossier, "code-de-la-route.html");
        string temp = Path.Combine(dossier, Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            using (Stream source = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.gz"))
            using (GZipStream gz = new GZipStream(source, CompressionMode.Decompress))
            using (FileStream sortie = File.Create(temp))
                gz.CopyTo(sortie);
            File.Copy(temp, page, true);
        }
        finally
        {
            File.Delete(temp);
        }
        return page;
    }

    static string TrouverEdge()
    {
        const string cle = @"\SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\msedge.exe";
        foreach (string racine in new[] { "HKEY_CURRENT_USER", "HKEY_LOCAL_MACHINE" })
        {
            string chemin = Registry.GetValue(racine + cle, "", null) as string;
            if (chemin != null && File.Exists(chemin.Trim('"'))) return chemin.Trim('"');
        }
        return null;
    }
}
