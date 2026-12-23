using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
namespace StreetNet {
    public class MainForm : Form {
        Panel sidebar, mainPanel;
        MultiplayerPage pageMulti;
        public MainForm() {
            this.Text = "Street Net Launcher"; this.Size = new Size(920, 600); this.BackColor = Color.Black;
            this.StartPosition = FormStartPosition.CenterScreen; this.FormBorderStyle = FormBorderStyle.FixedSingle; this.MaximizeBox = false;
            sidebar = new Panel(){ Location=new Point(0,0), Size=new Size(200,600), BackColor=Color.FromArgb(15,15,15) };
            sidebar.Controls.Add(new Label(){ Text="STREET.", Font=new Font("Arial Black",18,FontStyle.Bold), ForeColor=Color.FromArgb(197,0,232), Location=new Point(20,20), AutoSize=true });
            sidebar.Controls.Add(new Label(){ Text=".NET", Font=new Font("Arial Black",18,FontStyle.Bold), ForeColor=Color.FromArgb(109,255,0), Location=new Point(105,20), AutoSize=true });
            mainPanel = new Panel(){ Location=new Point(200,0), Size=new Size(720,600), BackColor=Color.Black };
            var pG = new GraphicsPage(); pageMulti = new MultiplayerPage(); var pM = new ModPage(); var pC = new ChatPage();
            mainPanel.Controls.AddRange(new Control[]{ pG, pageMulti, pM, pC });
            var b1 = new Button(){ Text="🎮  GRAPHICS", Location=new Point(15,110), Size=new Size(170,45), BackColor=Color.FromArgb(25,25,25), ForeColor=Color.White, Font=new Font("Arial",11,FontStyle.Bold), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft };
            var b2 = new Button(){ Text="🌐  MULTIPLAYER", Location=new Point(15,165), Size=new Size(170,45), BackColor=Color.FromArgb(25,25,25), ForeColor=Color.White, Font=new Font("Arial",11,FontStyle.Bold), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft };
            var b3 = new Button(){ Text="🔧  MOD", Location=new Point(15,220), Size=new Size(170,45), BackColor=Color.FromArgb(25,25,25), ForeColor=Color.White, Font=new Font("Arial",11,FontStyle.Bold), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft };
            var b4 = new Button(){ Text="💬  CHAT", Location=new Point(15,275), Size=new Size(170,45), BackColor=Color.FromArgb(25,25,25), ForeColor=Color.White, Font=new Font("Arial",11,FontStyle.Bold), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft };
            b1.Click += (s,e) => Show(pG); b2.Click += (s,e) => Show(pageMulti); b3.Click += (s,e) => Show(pM); b4.Click += (s,e) => Show(pC);
            sidebar.Controls.AddRange(new Control[]{ b1,b2,b3,b4 });
            var play = new Button(){ Text="▶  PLAY", Size=new Size(180,55), Location=new Point(720,520), BackColor=Color.FromArgb(109,255,0), ForeColor=Color.Black, Font=new Font("Arial",16,FontStyle.Bold), FlatStyle=FlatStyle.Flat };
            play.Click += (s,e) => {
                if(string.IsNullOrWhiteSpace(pageMulti.nickBox.Text)){ MessageBox.Show("Isi nickname dulu bos!"); return; }
                try { Process.Start("gta_sa.exe", "-c " + pageMulti.ipBox.Text); } catch { MessageBox.Show("GTA SA gak ketemu! Taro StreetNet.exe di folder GTA SA."); }
            };
            this.Controls.Add(sidebar); this.Controls.Add(mainPanel); this.Controls.Add(play);
            Show(pageMulti);
        }
        void Show(Panel p){ foreach(Control c in mainPanel.Controls) c.Visible=false; p.Visible=true; p.BringToFront(); }
        [STAThread] static void Main(){ Application.EnableVisualStyles(); Application.Run(new MainForm()); }
    }
}
