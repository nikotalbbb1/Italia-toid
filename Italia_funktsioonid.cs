using System;
using System.Collections.Generic;
using System.Text;

namespace Italia_toid
{
    public class Italia_funktsioonid
    {
        static string menuuPath = Path.Combine(Environment.CurrentDirectory, "Menu.txt");
        static List<Menu> menulist = new List<Menu>();
        
        
        public static void LaeAndmedFailis()
        {
            if (File.Exists(menuuPath))
            {
                string[] osad = File.ReadAllLines(menuuPath);
                foreach (string line in osad)
                {
                    string[] parts = line.Split(';');
                    if (parts.Length == 3)
                    {
                        string nimetus = parts[0];
                        List<string> koostisosad = new List<string>(parts[1].Split(','));
                        double hind = double.Parse(parts[2]);
                        Menu menuItem = new Menu(nimetus, koostisosad, hind);
                        menulist.Add(menuItem);
                    }
                }
            }
            Console.WriteLine($"Andmed on edukalt laaditud. Kokku on {menulist.Count} tk");
        }
    }
}
