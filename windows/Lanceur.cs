// Lanceur Windows : copie l'application contenue dans l'exe, puis l'ouvre dans sa propre fenêtre.
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Réviser le code de la route")]
[assembly: AssemblyProduct("Réviser le code de la route")]
[assembly: AssemblyVersion("1.0.1.0")]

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
            {
                // Profil réservé à l'application : elle marche même si JavaScript est désactivé
                // ou si une extension bloque les scripts dans l'Edge habituel, qui n'est pas modifié.
                string profil = Path.Combine(Path.GetDirectoryName(page), "profil");
                Process.Start(new ProcessStartInfo(edge,
                    "--app=\"" + new Uri(page).AbsoluteUri + "\" --user-data-dir=\"" + profil + "\"" +
                    " --no-first-run --no-default-browser-check --disable-sync --disable-extensions --disable-background-mode")
                    { UseShellExecute = false });
            }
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
            // Ne pas réécrire un fichier identique : une fenêtre est peut-être en train de le lire
            if (!Identiques(temp, page)) File.Copy(temp, page, true);
        }
        finally
        {
            File.Delete(temp);
        }
        return page;
    }

    static bool Identiques(string a, string b)
    {
        if (!File.Exists(b) || new FileInfo(a).Length != new FileInfo(b).Length) return false;
        using (SHA256 h = SHA256.Create())
        using (FileStream fa = File.OpenRead(a))
        using (FileStream fb = File.OpenRead(b))
            return BitConverter.ToString(h.ComputeHash(fa)) == BitConverter.ToString(h.ComputeHash(fb));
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
