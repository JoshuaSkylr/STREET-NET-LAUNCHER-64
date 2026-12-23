using System.Drawing;
using System.Windows.Forms;
namespace StreetNet {
    public class MultiplayerPage : Panel {
        public TextBox nickBox, ipBox, passBox;
        public MultiplayerPage() {
            this.Size = new Size(720, 600); this.BackColor = Color.Black;
            this.Controls.Add(new Label(){ Text="MULTIPLAYER", Font=new Font("Arial Black",18), ForeColor=Color.White, Location=new Point(30,30), AutoSize=true });
            // Server List
            var s1 = new Button(){ Text="★ STATE SIDE ROLEPLAY [OFFICIAL]", Location=new Point(30,110), Size=new Size(660,42), BackColor=Color.FromArgb(197,0,232), ForeColor=Color.White, Font=new Font("Arial",10,FontStyle.Bold), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft };
            var s2 = new Button(){ Text="🏁 SHUTO EXPRESSWAY - DRIFT", Location=new Point(30,165), Size=new Size(660,42), BackColor=Color.FromArgb(30,30,30), ForeColor=Color.White, Font=new Font("Arial",10,FontStyle.Bold), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft };
            var s3 = new Button(){ Text="🚀 WANGAN - DRAG 1000M", Location=new Point(30,220), Size=new Size(660,42), BackColor=Color.FromArgb(30,30,30), ForeColor=Color.White, Font=new Font("Arial",10,FontStyle.Bold), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft };
            s1.Click += (a,b) => ipBox.Text = "play.stateside.id:7777";
            s2.Click += (a,b) => ipBox.Text = "shuto.streetnet.id:7777";
            s3.Click += (a,b) => ipBox.Text = "wangan.streetnet.id:7777";
            this.Controls.AddRange(new Control[]{ s1, s2, s3 });
            this.Controls.Add(new Label(){ Text="CUSTOM SERVER - BEBAS", ForeColor=Color.FromArgb(109,255,0), Location=new Point(30,285), AutoSize=true, Font=new Font("Arial",9,FontStyle.Bold) });
            ipBox = new TextBox(){ Text="play.stateside.id:7777", Location=new Point(30,310), Size=new Size(660,32), BackColor=Color.FromArgb(25,25,25), ForeColor=Color.White, Font=new Font("Arial",11) };
            this.Controls.Add(ipBox);
            this.Controls.Add(new Label(){ Text="NICKNAME", ForeColor=Color.White, Location=new Point(30,355), AutoSize=true, Font=new Font("Arial",10,FontStyle.Bold) });
            nickBox = new TextBox(){ PlaceholderText="Contoh: Arjuna_SN", Location=new Point(30,380), Size=new Size(330,32), BackColor=Color.FromArgb(25,25,25), ForeColor=Color.White, Font=new Font("Arial",11) };
            this.Controls.Add(nickBox);
            this.Controls.Add(new Label(){ Text="PASSWORD", ForeColor=Color.White, Location=new Point(380,355), AutoSize=true, Font=new Font("Arial",10,FontStyle.Bold) });
            passBox = new TextBox(){ PlaceholderText="Kalo ada password", UseSystemPasswordChar=true, Location=new Point(380,380), Size=new Size(310,32), BackColor=Color.FromArgb(25,25,25), ForeColor=Color.White, Font=new Font("Arial",11) };
            this.Controls.Add(passBox);
            var login = new Button(){ Text="LOGIN", Location=new Point(30,425), Size=new Size(660,38), BackColor=Color.FromArgb(197,0,232), ForeColor=Color.White, Font=new Font("Arial",11,FontStyle.Bold), FlatStyle=FlatStyle.Flat };
            login.Click += (a,b) => MessageBox.Show("Login OK: " + nickBox.Text + " -> " + ipBox.Text, "Street Net");
            this.Controls.Add(login);
        }
    }
}
