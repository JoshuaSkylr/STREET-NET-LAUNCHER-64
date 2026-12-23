using System.Drawing;
using System.Windows.Forms;
namespace StreetNet {
    public class ChatPage : Panel {
        public ChatPage() {
            this.Size = new Size(720, 600); this.BackColor = Color.Black;
            this.Controls.Add(new Label(){ Text="CHAT - STREET NET", Font=new Font("Arial Black",18), ForeColor=Color.White, Location=new Point(30,30), AutoSize=true });
            this.Controls.Add(new Label(){ Text="💬 [SN] Arjuna: gas balap jam 8 malem?", ForeColor=Color.White, Location=new Point(30,120), AutoSize=true, Font=new Font("Arial",11) });
            this.Controls.Add(new Label(){ Text="💬 [SN] Ketua: yang mau join Shuto, siapin mobil!", ForeColor=Color.FromArgb(109,255,0), Location=new Point(30,150), AutoSize=true, Font=new Font("Arial",11) });
            this.Controls.Add(new Label(){ Text="💬 [SN] Member: gua udah siap R34 nih", ForeColor=Color.White, Location=new Point(30,180), AutoSize=true, Font=new Font("Arial",11) });
            var box = new TextBox(){ PlaceholderText="Ketik pesan...", Location=new Point(30,430), Size=new Size(560,32), BackColor=Color.FromArgb(25,25,25), ForeColor=Color.White };
            var kirim = new Button(){ Text="KIRIM", Location=new Point(600,430), Size=new Size(90,32), BackColor=Color.FromArgb(197,0,232), ForeColor=Color.White, FlatStyle=FlatStyle.Flat };
            this.Controls.Add(box); this.Controls.Add(kirim);
        }
    }
}
