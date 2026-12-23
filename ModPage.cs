using System.Drawing;
using System.Windows.Forms;
using System.IO;
namespace StreetNet {
    public class ModPage : Panel {
        Label st1, st2, st3;
        public ModPage() {
            this.Size = new Size(720, 600); this.BackColor = Color.Black;
            this.Controls.Add(new Label(){ Text="MOD", Font=new Font("Arial Black",18), ForeColor=Color.White, Location=new Point(30,30), AutoSize=true });
            this.Controls.Add(new Label(){ Text="Cek apakah GTA SA lu udah siap mod apa belum.", ForeColor=Color.Gray, Location=new Point(30,65), AutoSize=true });

            // 1. MODE MODIFIKASI
            this.Controls.Add(ModRow("Mode Modifikasi", "Folder modifikasi / CLEO", 120, out st1));
            // 2. MOONLOADER - lu tulisnya monetloader, ini kan maksudnya MoonLoader?
            this.Controls.Add(ModRow("MoonLoader", "moonloader.asi - Buat script .lua", 200, out st2));
            // 3. MOD LOADER
            this.Controls.Add(ModRow("Mod Loader", "modloader folder - Buat ganti mobil / map tanpa timpa file ori", 280, out st3));

            var refresh = new Button(){ Text="🔄 CEK ULANG", Location=new Point(30,380), Size=new Size(660,40), BackColor=Color.FromArgb(197,0,232), ForeColor=Color.White, Font=new Font("Arial",11,FontStyle.Bold), FlatStyle=FlatStyle.Flat };
            refresh.Click += (s,e) => CekStatus();
            this.Controls.Add(refresh);

            this.Controls.Add(new Label(){ Text="✓ = Udah kepasang, tinggal PLAY", ForeColor=Color.FromArgb(109,255,0), Location=new Point(30,440), AutoSize=true });
            this.Controls.Add(new Label(){ Text="X = Belum ada, nanti di Tahap 3 gua kasih tombol Install otomatis", ForeColor=Color.Red, Location=new Point(30,465), AutoSize=true });

            CekStatus();
        }

        Panel ModRow(string nama, string desc, int y, out Label status) {
            var p = new Panel(){ Location=new Point(30,y), Size=new Size(660,60), BackColor=Color.FromArgb(25,25,25) };
            p.Controls.Add(new Label(){ Text=nama, Font=new Font("Arial",12,FontStyle.Bold), ForeColor=Color.White, Location=new Point(15,8), AutoSize=true });
            p.Controls.Add(new Label(){ Text=desc, Font=new Font("Arial",9), ForeColor=Color.Gray, Location=new Point(15,32), AutoSize=true });
            status = new Label(){ Text="X", Font=new Font("Arial Black",22), ForeColor=Color.Red, Location=new Point(600,10), AutoSize=true };
            p.Controls.Add(status);
            return p;
        }

        void CekStatus() {
            // Cek Mode Modifikasi = ada folder CLEO / ada cleo.asi
            bool modif = Directory.Exists("CLEO") || File.Exists("cleo.asi");
            SetStatus(st1, modif);

            // Cek MoonLoader = ada moonloader.asi + folder moonloader
            bool moon = File.Exists("moonloader.asi") || Directory.Exists("moonloader");
            SetStatus(st2, moon);

            // Cek Mod Loader = ada modloader folder + modloader.asi
            bool loader = Directory.Exists("modloader") || File.Exists("modloader.asi");
            SetStatus(st3, loader);
        }

        void SetStatus(Label lbl, bool ada) {
            if(ada) { lbl.Text = "✓"; lbl.ForeColor = Color.FromArgb(109,255,0); }
            else { lbl.Text = "X"; lbl.ForeColor = Color.Red; }
        }
    }
}
