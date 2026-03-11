using System.IO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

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
                        double hind = double.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture);
                        Menu menuItem = new Menu(nimetus, koostisosad, hind);
                        menulist.Add(menuItem);
                    }
                }
                Console.WriteLine($"Andmed on edukalt laaditud. Kokku on {menulist.Count} tk");
            }
            else
            {
                Console.WriteLine("Andmefailli ei leitud");
            }


        }
        public static void ItaliRestoran()
        {
            Console.Clear();
            Console.WriteLine("Tere tulemast restorani");
            Console.WriteLine("========================");
            Console.WriteLine("Menü:");
            Console.WriteLine("========================");
            if (menulist.Count == 0)
            {
                Console.WriteLine("Menu pn tühi. Palun laadige andmed failist. (Valik 1)");
            }
            else
            {
                foreach (Menu item in menulist)
                {
                    Console.WriteLine("====================================================");
                    Console.WriteLine($"Nimetus {item.Nimetus}");
                    Console.WriteLine($"Koostisosad: {string.Join(",", item.Koostisosad)}");
                    Console.WriteLine($"Hind: {item.Hind}");
                    Console.WriteLine("====================================================");
                }
            }
        }

        public static void LisaUusToit()
        {
            Console.WriteLine("Sisesta uue toidu info....");
            Console.WriteLine("Nimetus");
            string nimetus = Console.ReadLine();
            Console.WriteLine("Koostisosad:");
            List<string> koostisosad = new List<string>();
            while (true)
            {
                Console.WriteLine("Aine (või vajuta Enter, et lõpetada):");
                string aine = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(aine))
                {
                    break;
                }
                koostisosad.Add(aine);
            }
            Console.WriteLine("Sisesta hind (nt 12.99):");
            double hind = double.Parse(Console.ReadLine().Replace(',', '.'));
            menulist.Add(new Menu(nimetus, koostisosad, hind));
            Console.WriteLine($"Uus toit {nimetus} on  menüüsse lisatud");
        }

        public static void SalvestaAndmedFaili()
        {
            Console.WriteLine("Salvestatakse andmeid faili...");
            try
            {
                List<string> failiread = new List<string>();
                foreach (Menu item in menulist)
                {
                    failiread.Add(item.VormindaFailiJaoksrea()); 
                }
                File.WriteAllLines(menuuPath, failiread);
                Console.WriteLine("Andmed on edukalt salvestatud faili");
            }
            catch (Exception e)
            {

                Console.WriteLine($"Andmete salvestamisel tekkis viga: {e.Message}");
            }
        }

        public static void KustutaToit()
        {
            Console.WriteLine("Sisesta kustutava toidu nimetus");
            string nimetus = Console.ReadLine();
            Menu itemRemove = menulist.Find(item => item.Nimetus.Equals(nimetus, StringComparison.OrdinalIgnoreCase));
            if (itemRemove != null)
            {
                menulist.Remove(itemRemove);
                Console.WriteLine($"Toit {nimetus} on  menüüst kustutatud");
            }
            else
            {
                Console.WriteLine($"Toitu nimega {nimetus} ei leitud menüüst");
            }
        }
        public static void  OtsiInfoToidust()
        {
            Console.WriteLine("Sisesta otsitava toidu nimetus");
            string nimetus = Console.ReadLine();
            Menu itemToInfo = menulist.Find(item => item.Nimetus.Equals(nimetus, StringComparison.OrdinalIgnoreCase));
            if (itemToInfo != null)
            {
                Console.WriteLine($"Toit {nimetus} koostab {ItaliRestoran}");
            }
        }

    }
}
