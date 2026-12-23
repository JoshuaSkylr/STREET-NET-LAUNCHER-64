using System.Drawing;
using System.Windows.Forms;
namespace StreetNet {
    public class GraphicsPage : Panel {
        public GraphicsPage() {
            this.Size = new Size(720, 600); this.BackColor = Color.Black;
            this.Controls.Add(new Label(){ Text="GRAPHICS", Font=new Font("Arial Black",18), ForeColor=Color.White, Location=new Point(30,30), AutoSize=true });
            this.Controls.Add(new CheckBox(){ Text="  HD Texture Pack", Checked=true, ForeColor=Color.White, Location=new Point(30,120), AutoSize=true, Font=new Font("Arial",11) });
            this.Controls.Add(new CheckBox(){ Text="  Shadows - Bayangan", Checked=true, ForeColor=Color.White, Location=new Point(30,160), AutoSize=true, Font=new Font("Arial",11) });
            this.Controls.Add(new CheckBox(){ Text="  Anti-Aliasing - Biar Gak Patah", ForeColor=Color.White, Location=new Point(30,200), AutoSize=true, Font=new Font("Arial",11) });
            this.Controls.Add(new CheckBox(){ Text="  FPS Unlock - 60 FPS", Checked=true, ForeColor=Color.White, Location=new Point(30,240), AutoSize=true, Font=new Font("Arial",11) });
            this.Controls.Add(new CheckBox(){ Text="  Neon / Efek Malam Tokyo", Checked=true, ForeColor=Color.White, Location=new Point(30,280), AutoSize=true, Font=new Font("Arial",11) });
            this.Controls.Add(new Label(){ Text="Resolusi: 1920x1080 (Auto)", ForeColor=Color.Gray, Location=new Point(30,330), AutoSize=true });
        }
    }
}
