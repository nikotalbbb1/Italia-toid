using System;
using System.Collections.Generic;
using System.Text;

namespace Italia_toid
{
    public class Menu
    {
        public string Nimetus { get; set; }
        
        public List<string> Koostisosad { get; set; }
        
        public double Hind { get; set; }

        //Konstruktor, et luua menu objekt
        public Menu(string nimetus, List<string> koostisosad, double hind)
        {
            Nimetus = nimetus;
            Koostisosad = koostisosad;
            Hind = hind;
        }

        //meetod mis teeb objektist tekstirea
        //Tulemus: "Nimetus;Koostisosad1, Koostisosad2,....;Hind
        public string VormindaFailiJaoksrea()
        {
            string ained = string.Join(",", Koostisosad);
            return $"{Nimetus}, {Koostisosad}, {Hind}";
        }
    }
}
