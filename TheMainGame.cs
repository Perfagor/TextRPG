using System.Diagnostics;//для таймера
using System.Text.Encodings.Web;//для раскодровки кирилицы
using System.Text.Json;//файлы json
Console.OutputEncoding = System.Text.Encoding.UTF8;//вывод файлов компилирует кирилицу
Console.InputEncoding = System.Text.Encoding.UTF8;//ввод данных компилирует кирилицу
string dataPath = "data.json";
var jsonData = new JsonSerializerOptions
{
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};
GameData? currentData = LoadGame(dataPath, jsonData);
if (currentData == null) return;
Console.WriteLine($"\nИгра успешно запущена! Герой: {currentData.Name}, Уровень: {currentData.Level}, HP: {currentData.Health})");
RunMainMenu(currentData, dataPath, jsonData);

static GameData? LoadGame(string path, JsonSerializerOptions options)//method LoadGame
{
    try
    {
        Console.WriteLine($"Пробуем загрузить файл сохранения");
        if (File.Exists(path))
        {
            string loadedJson = File.ReadAllText(path);
            var data = JsonSerializer.Deserialize<GameData>(loadedJson) ?? new GameData();
            if (string.IsNullOrWhiteSpace(data.Name))
            {
                Console.WriteLine("Похоже произошла ошибка при попытке загрузить файл сохранения");
                string? answer = null;
                while (answer is not ("да" or "нет"))
                {
                    Console.WriteLine($"Пожалуйста, подтвердите, что вы хотите перезаписать файл сохранения (напишите да или нет)");
                    answer = Console.ReadLine()?.Trim().ToLower();
                }
                if (answer is "да")
                {
                    Console.WriteLine($"Отлично тогда перейдём к созданию нового файла сохранения");
                    return CreateNewGame(path, options);
                }
                Console.WriteLine("Хорошо попробуйте сделать резервную копию файлов, а потом создать новый файл сохранения для проверки целостности копии");
                return null;
            }
            return data;
        }
        return CreateNewGame(path, options);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка при работе с сохранением: {ex.Message}");
        return null;
    }
}
static GameData CreateNewGame(string path, JsonSerializerOptions options)//mehtod CreateNewGame
{
    var newData = new GameData();
    Console.WriteLine("Создан файл по умолчанию");
    while (newData.Name is null)
    {
        Console.WriteLine("Попробуйте написать имя для вашего персонажа");
        string? inputName = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(inputName))
        {
            string? acceptingName = null;
            while (acceptingName is not ("да" or "нет"))
            {
                Console.WriteLine($"Пожалуйста, подтвердите, что имя вашего персонажа: {inputName} (напишите да или нет)");
                acceptingName = Console.ReadLine()?.Trim().ToLower();
            }

            if (acceptingName is "да")
            {
                Console.WriteLine($"Отлично, имя вашего персонажа записано как {inputName}");
                newData.Name = inputName.Trim();
            }
            else
            {
                Console.WriteLine("Хорошо, начнём с начала");
            }
        }
    }
    SaveGame(newData, path, options);
    Console.WriteLine($"Герой {newData.Name}, твоя задача достичь 5 уровня и победить злого Хранителя Подземелья.");
    Console.WriteLine("Побеждай врагов и с этим повышай свой уровень. Удачи!");
    return newData;
}
static void SaveGame(GameData data, string path, JsonSerializerOptions options)//method SaveGame
{
    try
    {
        string jsonText = JsonSerializer.Serialize(data, options);
        File.WriteAllText(path, jsonText);
        Console.WriteLine("Прогресс успешно сохранён!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Не удалось сохранить игру: {ex.Message}");
    }
}
static void DeleteSave(string path)//method DeleteSave
{
    try
    {
        if (File.Exists(path))
        {
            File.Delete(path);
            Console.WriteLine("Файл сохранения успешно удалён.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Не удалось удалить сохранение: {ex.Message}");
    }
}
static void RunMainMenu(GameData data, string path, JsonSerializerOptions options)//method RunMainMenu
{
    while (data.Health > 0)
    {
        Console.WriteLine($"\n=== [ {data.Name} | Ур. {data.Level} | HP: {data.Health} ] ===");
        Console.WriteLine("1. Отправиться в подземелье");
        Console.WriteLine("2. Открыть инвентарь");
        Console.WriteLine("3. Посетить лавку торговца и кузнеца");
        Console.WriteLine("4. Сохранить и выйти");
        Console.Write("Выберите действие: ");

        string whatToDoChoice = Console.ReadLine()?.Trim() ?? "";

        switch (whatToDoChoice)
        {
            case "1":
                ExploreDungeon(data, path);
                break;
            case "2":
                OpenInventory(data, path);
                break;
            case "3":
                VisitShop(data);
                break;
            case "4":
                SaveGame(data, path, options);
                Console.WriteLine("Выходим...");
                return;
            default:
                Console.WriteLine("!Неизвестная команда! Введите 1, 2, 3, или 4.");
                break;
        }
    }
    Console.WriteLine("☠️ Ваш герой пал в бою! Игра окончена.");
    ExitGame();
}
static void OpenInventory(GameData data, string path)//method OpenInventory
{
    Console.WriteLine("\n=== ВАШ РЮКЗАК ===");

    if (data.Inventory.Count == 0)
    {
        Console.WriteLine("\n(Пусто — побеждайте монстров в подземелье, чтобы добыть трофеи!)");
        return;
    }
    var groupedItems = data.Inventory
        .GroupBy(item => item)
        .Select(group => $"{group.Key} ({group.Count()} шт.)");
    foreach (var itemText in groupedItems)
    {
        Console.WriteLine($"   - {itemText}");
    }
    bool hasDragonHeart = data.Inventory.Contains("Сердце Красного Дракона");
    Console.WriteLine("\nДействия в рюкзаке:");
    Console.WriteLine("1 — Выпить Зелье здоровья");
    if (hasDragonHeart)
    {
        Console.WriteLine("2 — Использовать Сердце Красного Дракона");
    }
    Console.Write("Выберите действие (или Enter для возврата в меню): ");
    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            data.UseHealthPotion();
            break;
        case "2" when hasDragonHeart:
            Console.WriteLine("\nВы хотите поглотить или уничтожить Сердце Красного Дракона?");
            Console.WriteLine("1.Поглотить");
            Console.WriteLine("2.Уничтожить");
            string choice = Console.ReadLine()?.Trim() ?? "";
            switch (choice)
            {
                case "1":
                    data.Inventory.Remove("Сердце Красного Дракона");
                    Console.WriteLine($"\n{data.Name} достаёт сердце из рюкзака, и поглощает его");
                    DramaticPrint("В сердце просыпается огонь", 2000);
                    DramaticPrint("Вы чувствуюте безграничную силу!", 2000);
                    DramaticPrint("В глазах начинает бушевать ярость!", 2000);
                    DramaticPrint("Кожа покрывается чешуёй, броня ломается, всё становится таким маленьким", 2000);
                    DramaticPrint("Похоже новым Хранителем Подземелья стали вы", 3000);
                    DramaticPrint("\n=== Концовка(1 из 2) 'ЗАПРЕТНЫЙ ПЛОД' ===", 2000);
                    DeleteSave(path);
                    ExitGame();
                    break;
                case "2":
                    data.Inventory.Remove("Сердце Красного Дракона");
                    Console.WriteLine($"\n{data.Name} кидает сердце на землю и протыкает его своим клинком");
                    DramaticPrint("Пред героем встаёт Король", 3000);
                    TypewriterPrint("'Поздравляю тебя герой!' - проговорил он.", 35, 2000);
                    TypewriterPrint("Ты выполнил своё предназначение, а потому...", 35, 2000);
                    TypewriterPrint("Можешь выбрать любую награду, что пожелаешь...", 35, 2000);
                    string reward = Console.ReadLine()?.Trim() ?? "";
                    if (string.IsNullOrWhiteSpace(reward)) reward = "вечную славу и полцарства";
                    TypewriterPrint($"Хорошо, я дарую тебе {reward}", 35, 2000);
                    DramaticPrint("\n=== Концовка(2 из 2) 'СПАСИТЕЛЬ КОРОЛЕВСТВА' ===", 2000);
                    DeleteSave(path);
                    ExitGame();
                    break;
                default:
                    Console.WriteLine("Вы передумали и убрали сердце обратно в рюкзак.");
                    break;
            }
            break;
    }
}
static void VisitShop(GameData data)//method VisitShop
{
    while (true)
    { 
        int upgradeCost = 40 + (data.Level * 10);
        Console.WriteLine($"\n=== ЛАВКА ТОРГОВЦА И КУЗНЕЦА (Ваше золото: {data.Gold} ) ===");
        Console.WriteLine($"1. Купить Зелье здоровья — 25 золота");
        Console.WriteLine($"2. Заточить меч (+4 к базовому урону, сейчас: {data.BaseDamage}) — {upgradeCost} золота");
        Console.WriteLine($"3. Вернуться в главное меню");
        Console.Write("Выберите товар: ");
        string choice = Console.ReadLine()?.Trim() ?? "";
        switch (choice)
        {
            case "1" when data.Gold >= 25:
                data.Gold -= 25;
                data.Inventory.Add("Зелье здоровья");
                Console.WriteLine("Вы купили «Зелье здоровья»!");
                break;

            case "2" when data.Gold >= upgradeCost:
                data.Gold -= upgradeCost;
                data.BaseDamage += 4;
                Console.WriteLine($"Кузнец заточил ваш клинок! Базовый урон вырос до {data.BaseDamage}.");
                break;
            case "1":
            case "2":
                Console.WriteLine("Недостаточно золота");
                break;
            case "3":
                return;
            default:
                Console.WriteLine("Произошла ошибка попробуйте выбрать что-то из предложенных действий");
                break;
        }
    }
}
static void ExploreDungeon(GameData data, string dataPath)//method ExploreDungeon
{
    Console.WriteLine("\nВы осторожно спускаетесь в тёмное подземелье...");
    if (data.Level >= 5 && !data.Inventory.Contains("Сердце Красного Дракона"))
    {
        DramaticPrint("Земля под ногами начинает мелко дрожать...", 1500);
        DramaticPrint("Из глубины пещеры доносится оглушительный рёв и повеяло жаром...", 2000);
        TypewriterPrint("'Кто осмелился потревожить мой сон, смертный?'", 45, 1200);
        StartBattle(data, dataPath, isBossFight: true);
        return;
    }
    int eventRoll = Random.Shared.Next(100);
    switch (eventRoll)
    {
        case < 60://0-59
            StartBattle(data, dataPath);
            break;
        case < 75://60-74
            int foundGold = 25 + (data.Level * 10);
            data.Gold += foundGold;
            Console.WriteLine($"Вы наткнулись на сундук! Внутри оказалось {foundGold} золота (Всего: {data.Gold}).");
            break;
        case < 90://75-89
            int healAmount = 35;
            int oldHp = data.Health;
            data.Heal(healAmount);
            Console.WriteLine($"Вы нашли светящийся алтарь! Он восстановил вам {data.Health - oldHp} HP (Текущее HP: {data.Health}/{data.MaxHealth}).");
            break;
        default://90-100
            int trapDamage = 12 + (data.Level * 3);
            data.TakeDamage(trapDamage);
            Console.WriteLine($"Вы упали в яму с кольями! Они нанесли {trapDamage} урона (Текущее HP: {data.Health}/{data.MaxHealth}).");
            if (data.Health <= 0)
            {
                Console.WriteLine("☠️ Ваш герой умер от ловушки...");
                DeleteSave(dataPath);
                ExitGame();
            }
            break;
    }
}
static void StartBattle(GameData data, string dataPath, bool isBossFight = false)//method ExploreDungeon
{
    Monster enemy = isBossFight ? new RedDragon(data.Level) : SpawnRandomMonster(data.Level);
    Console.WriteLine($"На вас напал {enemy.Name}! HP:{enemy.Health} Базовый урон: {enemy.Damage}");
    while (data.Health > 0 && enemy.Health > 0)
    {
        int potionsCount = data.Inventory.Count(item => item == "Зелье здоровья");
        Console.WriteLine($"[ {data.Name}: {data.Health}/{data.MaxHealth} HP | Зелий {potionsCount} шт. {enemy.Name}: {enemy.Health}/{enemy.MaxHealth} HP ]");
        Console.Write("1 - Атаковать | 2 - Попытаться сбежать | 3 - Выпить зелье здоровья: ");
        string actionInFight = Console.ReadLine()?.Trim() ?? "1";
        if (actionInFight == "2")
        {
            if (isBossFight)
            {
                Console.WriteLine("Выход завален камнями! От финального босса нельзя сбежать!");
                continue;
            }
            if (TryEscape(escapeChance: 50))
            {
                return;
            }
        }
        else if (actionInFight == "3")
        {
            if (potionsCount == 0 || data.Health >= data.MaxHealth)
            {
                data.UseHealthPotion();
                continue;
            }
            data.UseHealthPotion();
        }
        else
        {
            data.Attack(enemy);
        }
        if (enemy.Health > 0)
        {
            enemy.Attack(data);
        }
    }
    if (data.Health > 0)
    {
        if (!isBossFight)
        {
            data.Level++;
            data.MaxHealth += 15;
            data.Gold += enemy.GoldReward;
            data.Inventory.Add("Зелье здоровья");
            Console.WriteLine($"ПОБЕДА! {enemy.Name} повержен!");
            Console.WriteLine($"Вы достигли {data.Level} уровня и нашли в трофеях «Зелье здоровья»!");
        }
        else
        {
            Console.WriteLine($"Поздравляем {data.Name}! Вы смогли пройти игру и заполучить источник всемогущей силы - сердце дракона! Оно добавлено в ваш инвентарь");
            data.Inventory.Add("Сердце Красного Дракона");
        }
    }
    else
    {
        DeleteSave(dataPath);
    }
}
static bool TryEscape(int escapeChance)//method TryEscape
{
    Console.WriteLine("Вы пытаетесь вырваться и сбежать из подземелья...");

    if (Random.Shared.Next(100) < escapeChance)
    {
        Console.WriteLine("Побег удался! Вы успешно оторвались от погони.");
        return true;
    }
    Console.WriteLine("Враг преградил путь! Сбежать не удалось.");
    return false;
}
static Monster SpawnRandomMonster(int heroLevel)//method SpawnRandomMonster
{
    int maxMonsterType = heroLevel < 2 ? 3 : 5;
    int roll = Random.Shared.Next(maxMonsterType);
    return roll switch
    {
        0 => new Goblin(heroLevel),
        1 => new SaberSkeleton(heroLevel),
        2 => new Vampire(heroLevel),
        3 => new MaceSkeleton(heroLevel),
        _ => new OldVampire(heroLevel)
    };
}
static void DramaticPrint(string text, int delayMs = 1500)//method DramaticPrint
{
    Console.WriteLine(text);
    Thread.Sleep(delayMs);
}
static void TypewriterPrint(string text, int charDelayMs = 35, int endPauseMs = 1000)//method TypewriterPrint
{
    foreach (char c in text)
    {
        Console.Write(c);
        Thread.Sleep(charDelayMs);
    }
    Console.WriteLine();
    Thread.Sleep(endPauseMs);
}
static void ExitGame(string message = "\nНажмите любую клавишу, чтобы выйти из игры...")//method ExitGame
{
    Console.WriteLine(message);
    Console.ReadKey(true);
    Environment.Exit(0);
}