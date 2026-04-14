using Lab4HttpClient.Services;
using Lab4HttpClient.Models;

var api = new ShopApiService();

bool run = true;

while (run)
{
    Console.WriteLine("\n====== UTM SHOP CLIENT ======");
    Console.WriteLine("1. Lista categorii");
    Console.WriteLine("2. Detalii categorie");
    Console.WriteLine("3. Creeaza categorie");
    Console.WriteLine("4. Sterge categorie");
    Console.WriteLine("5. Modifica categorie");
    Console.WriteLine("6. Creeaza produs");
    Console.WriteLine("7. Produse categorie");
    Console.WriteLine("0. Exit");
    Console.Write("Alege: ");

    string? cmd = Console.ReadLine();

    switch (cmd)
    {
        case "1":
            var cats = await api.GetCategories();

            if (cats != null)
                foreach (var c in cats)
                    Console.WriteLine($"{c.Id} | {c.Name} | Produse: {c.ItemsCount}");
            break;

        case "2":
            Console.Write("ID categorie: ");
            long id2 = long.Parse(Console.ReadLine()!);

            var cat = await api.GetCategory(id2);

            if (cat != null)
                foreach (var c in cat)
                    Console.WriteLine($"{c.Id} | {c.Name} | Produse: {c.ItemsCount}");
            break;

        case "3":
            Console.Write("Titlu nou categorie: ");
            string title = Console.ReadLine()!;

            await api.CreateCategory(title);
            Console.WriteLine("Categorie creata.");
            break;

        case "4":
            Console.Write("ID categorie: ");
            long id4 = long.Parse(Console.ReadLine()!);

            await api.DeleteCategory(id4);
            Console.WriteLine("Categorie stearsa.");
            break;

        case "5":
            Console.Write("ID categorie: ");
            long id5 = long.Parse(Console.ReadLine()!);

            Console.Write("Titlu nou: ");
            string newTitle = Console.ReadLine()!;

            await api.UpdateCategory(id5, newTitle);
            Console.WriteLine("Categorie modificata.");
            break;

        case "6":
            Console.Write("ID categorie: ");
            long cid = long.Parse(Console.ReadLine()!);

            Console.Write("Titlu produs: ");
            string pTitle = Console.ReadLine()!;

            Console.Write("Pret: ");
            decimal price = decimal.Parse(Console.ReadLine()!);

            await api.CreateProduct(cid, pTitle, price);
            Console.WriteLine("Produs creat.");
            break;

        case "7":
            Console.Write("ID categorie: ");
            long id7 = long.Parse(Console.ReadLine()!);

            var products = await api.GetProducts(id7);

            if (products != null)
                foreach (var p in products)
                    Console.WriteLine($"{p.Id} | {p.Title} | {p.Price} MDL");
            break;

        case "0":
            run = false;
            break;
    }
}