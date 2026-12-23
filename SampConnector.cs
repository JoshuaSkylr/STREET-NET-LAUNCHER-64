using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
namespace StreetNet {
    public static class SampConnector {
        public static void Play(string nick, string ipPort) {
            if(string.IsNullOrWhiteSpace(nick)) { MessageBox.Show("Isi nickname dulu bos!"); return; }
            SaveManager.Save(nick, ipPort);
            // Pisah IP dan Port
            string ip = ipPort; string port = "7777";
            if(ipPort.Contains(":")) { var p = ipPort.Split(':'); ip = p[0]; port = p[1]; }
            // Cari samp.dll / gta_sa.exe
            string exe = "gta_sa.exe";
            if(!File.Exists(exe)) { MessageBox.Show("GTA SA gak ketemu!\nTaro StreetNet.exe di folder GTA SA lu."); return; }
            try {
                // Cara SAMP connect: samp.exe -c -h ip -p port -n nick
                if(File.Exists("samp.exe")) {
                    Process.Start("samp.exe", $"-c -h {ip} -p {port} -n {nick}");
                } else {
                    // Fallback kalo belum ada samp.exe, buka gta biasa
                    Process.Start(exe, "-c " + ipPort);
                    MessageBox.Show("Connect ke " + ipPort + " sebagai " + nick + "\n\nKalo gak masuk server, install samp.exe di folder GTA lu dulu.");
                }
            } catch(Exception ex) { MessageBox.Show("Gagal connect: " + ex.Message); }
        }
    }
}
