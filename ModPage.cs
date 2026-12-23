using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
namespace StreetNet {
    public class ModPage : Panel {
        Label st1, st2, st3;
        Button btn1, btn2, btn3;
        public ModPage() {
            this.Size = new Size(720, 600); this.BackColor = Color.Black;
            this.Controls.Add(new Label(){ Text="MOD", Font=new Font("Arial Black",18), ForeColor=Color.White, Location=new Point(30,30), AutoSize=true });
            this.Controls.Add(new Label(){ Text="Cek loader GTA SA lu. Kalo X, klik INSTALL.", ForeColor=Color.Gray, Location=new Point(30,65), AutoSize=true });

            this.Controls.Add(ModRow("Mode Modifikasi", "CLEO - Buat mod .cs", 120, out st1, out btn1, "INSTALL CLEO"));
            this.Controls.Add(ModRow("MoonLoader", "moonloader.asi - Buat script .lua", 200, out st2, out btn2, "INSTALL MOONLOADER"));
            this.Controls.Add(ModRow("Mod Loader", "modloader - Ganti mobil tanpa timpa file ori", 280, out st3, out btn3, "INSTALL MODLOADER"));

            btn1.Click += (s,e) => Install("CLEO", "https://cleo.li");
            btn2.Click += (s,e) => Install("MoonLoader", "https://www.blast.hk/moonloader/");
            btn3.Click += (s,e) => Install("ModLoader", "https://github.com/thelink2012/modloader");

            var refresh = new Button(){ Text="🔄 CEK ULANG", Location=new Point(30,380), Size=new Size(660,40), BackColor=Color.FromArgb(197,0,232), ForeColor=Color.White, Font=new Font("Arial",11,FontStyle.Bold), FlatStyle=FlatStyle.Flat };
            refresh.Click += (s,e) => CekStatus();
            this.Controls.Add(refresh);
            CekStatus();
        }
        Panel ModRow(string nama, string desc, int y, out Label status, out Button installBtn, string btnText) {
            var p = new Panel(){ Location=new Point(30,y), Size=new Size(660,60), BackColor=Color.FromArgb(25,25,25) };
            p.Controls.Add(new Label(){ Text=nama, Font=new Font("Arial",12,FontStyle.Bold), ForeColor=Color.White, Location=new Point(15,8), AutoSize=true });
            p.Controls.Add(new Label(){ Text=desc, Font=new Font("Arial",9), ForeColor=Color.Gray, Location=new Point(15,32), AutoSize=true });
            status = new Label(){ Text="X", Font=new Font("Arial Black",22), ForeColor=Color.Red, Location=new Point(500,10), AutoSize=true };
            installBtn = new Button(){ Text=btnText, Location=new Point(540,15), Size=new Size(105,30), BackColor=Color.FromArgb(109,255,0), ForeColor=Color.Black, Font=new Font("Arial",7,FontStyle.Bold), FlatStyle=FlatStyle.Flat };
            p.Controls.Add(status); p.Controls.Add(installBtn);
            return p;
        }
        void Install(string nama, string link) {
            var hasil = MessageBox.Show(nama + " belum kepasang.\n\nMau buka link download resminya sekarang?\n\nHabis download, extract ke folder GTA SA, terus klik CEK ULANG.", "Install " + nama, MessageBoxButtons.YesNo);
            if(hasil == DialogResult.Yes) { try { Process.Start(new ProcessStartInfo(link){ UseShellExecute=true }); } catch {} }
        }
        void CekStatus() {
            bool modif = Directory.Exists("CLEO") || File.Exists("cleo.asi");
            bool moon = File.Exists("moonloader.asi") || Directory.Exists("moonloader");
            bool loader = Directory.Exists("modloader") || File.Exists("modloader.asi");
            SetStatus(st1, btn1, modif); SetStatus(st2, btn2, moon); SetStatus(st3, btn3, loader);
        }
        void SetStatus(Label lbl, Button btn, bool ada) {
            if(ada) { lbl.Text = "✓"; lbl.ForeColor = Color.FromArgb(109,255,0); btn.Text = "TERPASANG"; btn.BackColor = Color.Gray; btn.Enabled = false; }
            else { lbl.Text = "X"; lbl.ForeColor = Color.Red; btn.Enabled = true; btn.BackColor = Color.FromArgb(109,255,0); }
        }
    }
}
