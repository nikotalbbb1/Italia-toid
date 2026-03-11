using Italia_toid;

internal class MainPage
{
    public static void Main(string[] args)
    {
        bool tööta = true;
        while (tööta)
        {
            Console.WriteLine("==================");
            Console.WriteLine("1. Lae Andmed Failis");
            Console.WriteLine("2. Italia Restoran");
            Console.WriteLine("3. Lisa uus toit");
            Console.WriteLine("4. Salvesta");
            Console.WriteLine("0. Program lõpp");
            Console.WriteLine("=================");
            string valik = Console.ReadLine();

            switch (valik)
            {
               case "1":
                    Italia_funktsioonid.LaeAndmedFailis();
                    break;
                case "2":
                    Italia_funktsioonid.ItaliRestoran();
                    break;
                case "3":
                    Italia_funktsioonid.LisaUusToit();
                    break;
                case "4":
                    Italia_funktsioonid.SalvestaAndmedFaili();
                    break;
                case "5":
                    Italia_funktsioonid.KustutaToit();
                    break;
                case "0":
                    tööta = false;
                    Console.WriteLine("Nägemist!");
                    break;
                default:
                    Console.WriteLine("Vale valik! Proovi uuesti.");
                    break;
            }

            if (tööta)
            {
                Console.WriteLine("\nVajuta ENTER et menüüsse tagasi minna...");
                Console.ReadLine();
            }
        }
        
    }
}
