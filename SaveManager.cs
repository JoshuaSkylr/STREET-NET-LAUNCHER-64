using System.IO;
namespace StreetNet {
    public static class SaveManager {
        static string file = "streetnet_save.txt";
        public static void Save(string nick, string ip) {
            try { File.WriteAllLines(file, new string[]{ nick, ip }); } catch {}
        }
        public static string[] Load() {
            try {
                if(File.Exists(file)) return File.ReadAllLines(file);
            } catch {}
            return new string[]{ "", "play.stateside.id:7777" };
        }
    }
}
