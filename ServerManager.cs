using System.IO;
using System.Collections.Generic;
namespace StreetNet {
    public static class ServerManager {
        static string file = "servers.txt";
        public static List<string> Load() {
            var list = new List<string>{
                "play.stateside.id:7777",
                "shuto.streetnet.id:7777",
                "wangan.streetnet.id:7777"
            };
            try {
                if(File.Exists(file)) list.AddRange(File.ReadAllLines(file));
            } catch {}
            return list;
        }
        public static void AddServer(string ip) {
            try { File.AppendAllText(file, ip + "\n"); } catch {}
        }
    }
}
