using Project;

Category root = new Category("Обувь");

Category menShoes = new Category("Мужская обувь");

Category menSneakers = new Category("Кроссовки");
menSneakers.Products.Add(new Product("Nike Air Max", 12000));
menSneakers.Products.Add(new Product("Adidas Ultraboost", 15000));
menSneakers.Products.Add(new Product("Puma Suede", 8000));

Category menClassic = new Category("Классическая обувь");
menClassic.Products.Add(new Product("Туфли", 9000));
menClassic.Products.Add(new Product("Лоферы замшевые", 8000));

menShoes.SubCategories.Add(menSneakers);
menShoes.SubCategories.Add(menClassic);

Category womenShoes = new Category("Женская обувь");

Category womenBoots = new Category("Сапоги и ботинки");
womenBoots.Products.Add(new Product("Ботинки Dr. Martens", 14000));
womenBoots.Products.Add(new Product("Сапоги зимние", 11000));

Category womenHeels = new Category("Туфли на каблуке");
womenHeels.Products.Add(new Product("Лодочки черные", 16000));

womenShoes.SubCategories.Add(womenBoots);
womenShoes.SubCategories.Add(womenHeels);

Category kidsShoes = new Category("Детская обувь");

Category kidsSneakers = new Category("Кроссовки детские");
kidsSneakers.Products.Add(new Product("Кроссовки Skechers Kids", 4500));
kidsSneakers.Products.Add(new Product("Кроссовки Nike Baby", 5000));

Category kidsSandals = new Category("Сандалии");
kidsSandals.Products.Add(new Product("Сандалии оротопедические", 3000));

kidsShoes.SubCategories.Add(kidsSneakers);
kidsShoes.SubCategories.Add(kidsSandals);

Category care = new Category("Уход за обувью");
care.Products.Add(new Product("Крем для обуви", 500));
care.Products.Add(new Product("Пропитка спрей", 700));
care.Products.Add(new Product("Щетка для чистки", 300));

root.SubCategories.Add(menShoes);
root.SubCategories.Add(womenShoes);
root.SubCategories.Add(kidsShoes);
root.SubCategories.Add(care);

CatalogService service = new CatalogService();

bool isRunning = true;
while (isRunning)
{
    Console.WriteLine("\n=== КАТАЛОГ ОБУВНОГО МАГАЗИНА ===");
    Console.WriteLine("1. Показать дерево категорий");
    Console.WriteLine("2. Поиск обуви по названию");
    Console.WriteLine("3. Фильтр по цене");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine("\n--- Дерево категорий ---");
            service.PrintCategory(root, 0);
            break;
        
        case "2":
            Console.Write("Введите название: ");
            string search = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(search))
            {
                Console.WriteLine("Ошибка: пустой запрос.");
                break;
            }

            var found = service.SearchProducts(root, search);
            PrintProducts(found, "Результаты поиска");
            break;

        case "3":
            Console.Write("Мин. Цена: ");
            if(!decimal.TryParse(Console.ReadLine(), out decimal min))
            {
                Console.WriteLine("Ошибка: введите число!");
                break;
            }

            Console.Write("Макс. Цена: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal max))
            {
                Console.WriteLine("Ошибка: введите число!");
                break;
            }

            if (min > max)
            {
                Console.WriteLine("Ошибка: минимальная цена не может быть больше максимальной");
                break;
            }

            var filtered = service.FilterByPrice(root, min, max);
            PrintProducts(filtered, "Отфильтрованная обувь");
            Console.WriteLine($"Общая стоимость: {service.CalculateTotalPrice(filtered)} руб.");
            break;

        case "0":
            isRunning = false;
            break;
        default:
            Console.WriteLine("Неверный пункт меню");
            break;
    }
}

static void PrintProducts(List<Product> products, string title)
{
    Console.WriteLine($"\n--- {title} ---");
    if (products.Count == 0)
    {
        Console.WriteLine("Ничего не найдено");
        return;
    }

    foreach (var product in products)
    {
        Console.WriteLine($"{product.Name} - {product.Price} руб.");
    }
}