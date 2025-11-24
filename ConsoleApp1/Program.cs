namespace nevek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> list = new List<string>();
            list.Add("Nagy Máté" );
            list.Add("Kovács Anna");
            list.Add("Szabó Bence123");
            list.Add("Tóth Éva!");
            list.Add("Kiss@dóra");
            list.Add("VargaZoltán");
            list.Add("molnár lilla");



            while (true) {
                Console.Clear();
                Console.WriteLine("0-Kilépés");
                Console.WriteLine("1-összes név listázása");
                Console.WriteLine("2-Csak nagybetűt tartalmazó nevek listázása");
                Console.WriteLine("3-Nagybetűvel kezdődő nevek listásása");
                Console.WriteLine("4-Rövid nevek listázása");
                Console.WriteLine("5-Nagybetűvel kezdődő nevek, többi kicsi, nincs szám és speciális jel");
                string valasztas = Console.ReadLine();
                switch (valasztas)
                {
                    case "0": return; // Kilépés

                    case "1": Console.WriteLine("Összes név listázása"); break;

                    case "2": Console.WriteLine("Csak nagybetűt tartalmazó nevek listázása"); break;

                    case "3": Console.WriteLine("Nagybetűvel kezdődő nevek listásása"); break;

                    case "4": Console.WriteLine("Rövid nevek listázása"); break;

                    case "5": Console.WriteLine("Nagybetűvel kezdődő nevek, többi kicsi, nincs szám és speciális jel"); break;
                       
                    default:
                        Console.WriteLine("Nincs ilyen opció!");
                }
                Console.ReadKey();
            }
    }
    }
}
