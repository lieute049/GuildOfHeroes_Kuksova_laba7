Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("Александр", 150);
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

board.AddQuest(new Quest(101, "Вернуть поплавок", 100, 30));
board.TryAssign(101, "Сергей");
board.TryComplete(101);

board.AddQuest(new Quest(102, "Проверить нижнюю площадку", 100, 10));
board.AddQuest(new Quest(103, "Снять мерки для насоса больницы", 100, 20));
board.AddQuest(new Quest(104, "Обследовать ответвление", 100, 15));

Console.WriteLine($"Сергей на №102: {board.TryAssign(102, "Сергей")}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Отмена №102: {board.TryCancel(102)}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Завершение №103: {board.TryComplete(103)}");
Console.WriteLine($"Ярослав на №104: {board.TryAssign(104, "Ярослав")}");
Console.WriteLine($"Удалить Сергея: {board.TryRemoveMember("Сергей")}");

Console.WriteLine();
List<Quest> quests = board.GetQuests();
foreach (Quest quest in quests) {
    Console.WriteLine(quest.GetInfo());
}

Console.WriteLine();
Console.WriteLine($"Открыто: {board.CountByStatus(QuestStatus.Open)}, " +
                  $"назначено: {board.CountByStatus(QuestStatus.Assigned)}, " +
                  $"выполнено: {board.CountByStatus(QuestStatus.Completed)}, " +
                  $"отменено: {board.CountByStatus(QuestStatus.Cancelled)}");

Quest? yaroslavQuest = board.FindActiveQuest("Ярослав");
if (yaroslavQuest != null) {
    Console.WriteLine($"Ярослав сейчас: №{yaroslavQuest.Id} «{yaroslavQuest.Title}»");
}

Quest? sergeyQuest = board.FindActiveQuest("Сергей");
if (sergeyQuest == null) {
    Console.WriteLine("Сергей сейчас: свободен");
}

Console.WriteLine();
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
Console.WriteLine("Операция продажи");

Product cheburek = products[0]; 
Console.WriteLine($"До продажи: {cheburek.Quantity}");

Sale mySale = new Sale(1);
Console.WriteLine($"Начало продажи: {mySale.TryStart(cheburek)}");
Console.WriteLine($"Повторное начало: {mySale.TryStart(cheburek)}"); 

Console.WriteLine($"Завершение продажи: {mySale.TryFinish()}");
Console.WriteLine($"После продажи: {cheburek.Quantity}"); 

Console.WriteLine($"Повторное завершение: {mySale.TryFinish()}");
Console.WriteLine($"После повтора: {cheburek.Quantity}"); 
Console.WriteLine();
Console.WriteLine("Продажа товара");

Product apple = new Product("Яблоко", 5);
Console.WriteLine($"До продажи: {apple.Quantity}");

Sale sale1 = new Sale(1);
Sale sale2 = new Sale(2);

Console.WriteLine($"Начало продажи 1: {sale1.TryStart(apple)}");
Console.WriteLine($"Начало продажи 2: {sale2.TryStart(apple)}");

Console.WriteLine($"Отмена продажи 1: {sale1.TryCancel()}");
Console.WriteLine($"Начало продажи 2 после отмены: {sale2.TryStart(apple)}");

Console.WriteLine($"Завершение продажи 2: {sale2.TryFinish()}");
Console.WriteLine($"После продажи: {apple.Quantity}");

Console.WriteLine($"Повторное завершение: {sale2.TryFinish()}");
Console.WriteLine($"После повтора: {apple.Quantity}");