Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);

Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
Console.WriteLine();

QuestBoard board = new QuestBoard(guild);

Quest floatQuest = new Quest(101, "Вернуть поплавок", 100, 30);
Console.WriteLine($"Поручение добавлено: {board.AddQuest(floatQuest)}");
Console.WriteLine($">>> №{floatQuest.Id}: {floatQuest.Title} <<<");

Console.WriteLine($"Назначение Сергея: {board.TryAssign(101, " сЕрГеЙ ")}");
Hero? assigned = floatQuest.AssignedHero;
if (assigned != null) {
    Console.WriteLine($"Исполнитель: {assigned.Name}");
}
Console.WriteLine($"Опыт после назначения: {sergey.Experience}");

Console.WriteLine($"Завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после завершения: {sergey.Experience}");
Console.WriteLine($"Повторное завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после повтора: {sergey.Experience}");

Console.WriteLine();
Console.WriteLine(floatQuest.GetInfo());
Console.WriteLine(sergey.GetInfo());


Console.WriteLine();
Console.WriteLine("класс Product");
List<Product> products = new List<Product>();
products.Add(new Product("Чебурек", 100));
products.Add(new Product("Пирожок", 50));
products.Add(new Product("Булочка", 30));
Console.WriteLine($"Всего товаров: {products.Count}");
Console.WriteLine($"Первый: {products[0].Name}");
Console.WriteLine($"Последний: {products[products.Count - 1].Name}");
foreach (Product p in products) {
    Console.WriteLine($"{p.Name}: {p.Quantity}");
}
Product p4 = new Product("Ватрушка", 20);
products.Add(p4);
Console.WriteLine($"После добавления: {products.Count}");
int countBig = 0;
foreach (Product p in products) {
    if (p.Quantity >= 50) countBig++;
}
Console.WriteLine($"Товаров с количеством >= 50: {countBig}");
products[0].Restock(10);
Console.WriteLine($"После Restock(10) через список: {products[0].Quantity}");

Console.WriteLine();
Console.WriteLine(">>> Операция продажи (Sale) <<<");

Product cheburek = products[0]; 
Console.WriteLine($"До продажи: {cheburek.Quantity}");

Sale mySale = new Sale(1);
Console.WriteLine($"Начало продажи: {mySale.TryStart(cheburek)}");
Console.WriteLine($"Повторное начало: {mySale.TryStart(cheburek)}"); 

Console.WriteLine($"Завершение продажи: {mySale.TryFinish()}");
Console.WriteLine($"После продажи: {cheburek.Quantity}"); 

Console.WriteLine($"Повторное завершение: {mySale.TryFinish()}");
Console.WriteLine($"После повтора: {cheburek.Quantity}"); 