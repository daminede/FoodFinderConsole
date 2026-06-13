using FoodFinderConsole;

var manager = new FavoriteManager();
bool running = true;

Console.WriteLine("=== FoodFinder Console ===");

while (running)
{
    Console.WriteLine("\n1. Adauga restaurant");
    Console.WriteLine("2. Sterge restaurant");
    Console.WriteLine("3. Afiseaza toate");
    Console.WriteLine("4. Cauta dupa nume");
    Console.WriteLine("0. Iesire");
    Console.Write("\nOptiunea ta: ");

    var option = Console.ReadLine();

    switch (option)
    {
        case "1":
            Console.Write("Nume: ");
            var name = Console.ReadLine();
            Console.Write("Bucatarie: ");
            var cuisine = Console.ReadLine();
            Console.Write("Adresa: ");
            var address = Console.ReadLine();
            Console.Write("Rating (1-5): ");
            double.TryParse(Console.ReadLine(), out double rating);
            try
            {
                manager.Add(name, cuisine, address, rating);
                Console.WriteLine("Restaurant adaugat!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Eroare: {ex.Message}");
            }
            break;

        case "2":
            Console.Write("ID restaurant de sters: ");
            int.TryParse(Console.ReadLine(), out int id);
            bool deleted = manager.Delete(id);
            Console.WriteLine(deleted ? "Sters!" : "ID negasit.");
            break;

        case "3":
            var all = manager.GetAll();
            if (!all.Any())
                Console.WriteLine("Lista este goala.");
            else
                all.ForEach(r => Console.WriteLine(r));
            break;

        case "4":
            Console.Write("Cuvant cheie: ");
            var keyword = Console.ReadLine();
            var results = manager.Search(keyword);
            if (!results.Any())
                Console.WriteLine("Niciun rezultat.");
            else
                results.ForEach(r => Console.WriteLine(r));
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("Optiune invalida.");
            break;
    }
}