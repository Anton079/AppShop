using AppShop.Data;
using AppShop.Products.Models;
using AppShop.Users.Models;

using var db = new AppDbContext();

db.Database.EnsureCreated();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== APP SHOP ===");
    Console.WriteLine("1. Adauga user");
    Console.WriteLine("2. Afiseaza useri");
    Console.WriteLine("3. Adauga produs");
    Console.WriteLine("4. Afiseaza produse");
    Console.WriteLine("5. Sterge user");
    Console.WriteLine("6. Sterge produs");
    Console.WriteLine("0. Iesire");
    Console.Write("Alege optiunea: ");

    var optiune = Console.ReadLine();

    if (optiune == "1")
    {
        Console.Write("Nume: ");
        var name = Console.ReadLine();

        Console.Write("Email: ");
        var email = Console.ReadLine();

        var user = new User
        {
            Name = name ?? "",
            Email = email ?? ""
        };

        db.Users.Add(user);
        db.SaveChanges();

        Console.WriteLine("User adaugat cu succes.");
    }
    else if (optiune == "2")
    {
        var users = db.Users.ToList();

        Console.WriteLine("Lista useri:");

        foreach (var user in users)
        {
            Console.WriteLine($"{user.Id}. {user.Name} - {user.Email}");
        }
    }
    else if (optiune == "3")
    {
        Console.Write("Tip produs: ");
        var type = Console.ReadLine();

        Console.Write("Pret: ");
        var priceText = Console.ReadLine();

        int price = int.Parse(priceText ?? "0");

        var product = new Product
        {
            Type = type ?? "",
            Price = price
        };

        db.Products.Add(product);
        db.SaveChanges();

        Console.WriteLine("Produs adaugat cu succes.");
    }
    else if (optiune == "4")
    {
        var products = db.Products.ToList();

        Console.WriteLine("Lista produse:");

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Id}. {product.Type} - {product.Price} lei");
        }
    }
    else if (optiune == "5")
    {
        Console.Write("Id user de sters: ");
        var idText = Console.ReadLine();

        int id = int.Parse(idText ?? "0");

        var user = db.Users.Find(id);

        if (user == null)
        {
            Console.WriteLine("Userul nu exista.");
        }
        else
        {
            db.Users.Remove(user);
            db.SaveChanges();

            Console.WriteLine("User sters cu succes.");
        }
    }
    else if (optiune == "6")
    {
        Console.Write("Id produs de sters: ");
        var idText = Console.ReadLine();

        int id = int.Parse(idText ?? "0");

        var product = db.Products.Find(id);

        if (product == null)
        {
            Console.WriteLine("Produsul nu exista.");
        }
        else
        {
            db.Products.Remove(product);
            db.SaveChanges();

            Console.WriteLine("Produs sters cu succes.");
        }
    }
    else if (optiune == "0")
    {
        Console.WriteLine("Aplicatia s-a inchis.");
        break;
    }
    else
    {
        Console.WriteLine("Optiune invalida.");
    }
}