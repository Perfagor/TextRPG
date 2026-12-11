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
Console.WriteLine($"Игра успешно запущена! Герой: {currentData.Name}, Уровень: {currentData.Level}, HP: {currentData.Health})");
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
                Console.WriteLine("Хорошо попробуйте сделать резервную копию фалйов, а потом создать новый файл сохранения для проверки целостности копии");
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
static void RunMainMenu(GameData data, string path, JsonSerializerOptions options)//method RunMainMenu
{
    while (data.Health > 0)
    {
        Console.WriteLine($"\n=== [ {data.Name} | Ур. {data.Level} | HP: {data.Health} ] ===");
        Console.WriteLine("1. Отправиться в подземелье");
        Console.WriteLine("2. Открыть инвентарь");
        Console.WriteLine("3. Сохранить и выйти");
        Console.Write("Выберите действие: ");

        string whatToDoChoice = Console.ReadLine()?.Trim() ?? "";

        switch (whatToDoChoice)
        {
            case "1":
                ExploreDungeon(data, path);
                break;

            case "2":
                OpenInventory(data);
                break;

            case "3":
                SaveGame(data, path, options);
                Console.WriteLine("Выходим...");
                return;

            default:
                Console.WriteLine("!Неизвестная команда! Введите 1, 2 или 3.");
                break;
        }
    }
    Console.WriteLine("\n☠️ Ваш герой пал в бою! Игра окончена.");
}
static void OpenInventory(GameData data)
{
    Console.WriteLine("=== ВАШ РЮКЗАК ===");

    if (data.Inventory.Count == 0)
    {
        Console.WriteLine("   (Пусто — побеждайте монстров в подземелье, чтобы добыть трофеи!)");
        return;
    }
    var groupedItems = data.Inventory
        .GroupBy(item => item)
        .Select(group => $"{group.Key} ({group.Count()} шт.)");
    foreach (var itemText in groupedItems)
    {
        Console.WriteLine($"   - {itemText}");
    }
    Console.Write("\nНажмите «1», чтобы выпить Зелье здоровья, или Enter для возврата в меню: ");
    if (Console.ReadLine()?.Trim() == "1")
    {
        data.UseHealthPotion();
    }
}
static void ExploreDungeon(GameData data, string dataPath)//method ExploreDungeon
{
    Console.WriteLine("Вы спускаетесь в тёмное подземелье");
    Monster enemy = SpawnRandomMonster(data.Level);
    Console.WriteLine($"На вас напал {enemy.Name}! HP:{enemy.Health} Базовый урон: {enemy.Damage}");
    while (data.Health > 0 && enemy.Health > 0)
    {
        int potionsCount = data.Inventory.Count(item => item == "Зелье здоровья");
        Console.WriteLine($"[ {data.Name}: {data.Health}/{data.MaxHealth} HP | Зелий {potionsCount} шт. {enemy.Name}: {enemy.Health}/{enemy.MaxHealth} HP ]");
        Console.Write("1 - Атаковать | 2 - Попытаться сбежать | 3 - Выпить зелье здоровья: ");
        string actionInFight = Console.ReadLine()?.Trim() ?? "1";
        if (actionInFight == "2")
        {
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
        data.Level++;
        data.MaxHealth += 15;
        data.Inventory.Add("Зелье здоровья");
        Console.WriteLine($"ПОБЕДА! {enemy.Name} повержен!");
        Console.WriteLine($"Вы достигли {data.Level} уровня и нашли в трофеях «Зелье здоровья»!");
    }
    else
    {
        if (File.Exists(dataPath)) { File.Delete(dataPath); }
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
public class Character//основные данные которые берутся при создании нового персонажа/монстра
{
    public string? Name { get; set; } = null;
    public int Health { get; set; } = 100;
    public int MaxHealth { get; set; } = 100;
    public virtual void TakeDamage(int amount)
    {
        Health -= amount;
        if (Health < 0) Health = 0;
    }
    public virtual void Heal(int amount)
    {
        Health = Math.Min(MaxHealth, Health + amount);
    }
}
public class GameData : Character//герой и данные для сохранения
{
    public int Level { get; set; } = 0;
    public int BaseDamage { get; set; } = 15;
    public int CritChance { get; set; } = 25;
    public List<string> Inventory { get; set; } = [];
    public void Attack(Monster target)
    {
        int currentDamage = BaseDamage + (Level * 3);
        bool isCrit = Random.Shared.Next(100) < CritChance;
        int finalDamage = isCrit ? currentDamage * 2 : currentDamage;
        target.TakeDamage(finalDamage);
        Console.WriteLine(isCrit
            ? $"КРИТИЧЕСКИЙ УДАР! {Name} наносит {target.Name} {finalDamage} урона! HP врага: {target.Health}/{target.MaxHealth}"
            : $"{Name} бьёт {target.Name} на {finalDamage} урона. HP врага: {target.Health} / {target.MaxHealth}");
    }
    public void UseHealthPotion()//method UseHealthPotion
    {
        if (!Inventory.Contains("Зелье здоровья"))
        {
            Console.WriteLine("У вас в рюкзаке нет зелий здоровья!");
            return;
        }

        if (Health >= MaxHealth)
        {
            Console.WriteLine($"Ваше здоровье уже на максимуме ({Health} / {MaxHealth} HP). Зелье не потрачено.");
            return;
        }
        Inventory.Remove("Зелье здоровья");
        int oldHealth = Health;
        Heal(40);
        int healed = Health - oldHealth;

        Console.WriteLine($"Вы выпили «Зелье здоровья» и восстановили {healed} HP! (Текущее HP: {Health} / {MaxHealth} )");
    }
}
public class Monster : Character//родительный класс монстров
{
    public int Damage { get; set; }
    public Monster(string name, int health, int damage, int herolevel)
    {
        Name = name;
        Health = health;
        Damage = damage;
        ScaleStatsByLevel(herolevel);
        MaxHealth = Health;
    }
    private void ScaleStatsByLevel(int heroLevel)
    {
        Health += (int)(Health * 0.2 * heroLevel);
        Damage += (int)(Damage * 0.15 * heroLevel);
    }
    protected (int finalDamage, bool isCrit) RollDamage(int critChance, double multiplier = 2.0)
    {
        bool isCrit = Random.Shared.Next(100) < critChance;
        int finalDamage = isCrit ? (int)(Damage * multiplier) : Damage;
        return (finalDamage, isCrit);
    }
    public virtual void Attack(GameData target)
    {
        target.TakeDamage(Damage);
        if (target.Health < 0) target.Health = 0;
        Console.WriteLine($"{Name} атакует и наносит {Damage} урона! (Текущее HP: {target.Health} / {target.MaxHealth} )");
    }
}
public class Goblin : Monster
{
    public Goblin(int herolevel) : base("Гоблин", 20, 6, herolevel) { }
    public override void Attack(GameData target)
    {
        var (critDamage, isCritAttack) = RollDamage(critChance: 25, multiplier: 2.0);
        target.TakeDamage(critDamage);
        Console.WriteLine(isCritAttack ? $"{Name} наносит критический удар кинжалом! на {critDamage} (Текущее HP: {target.Health} / {target.MaxHealth} )"
            : $"{Name} наносит удар кинжалом на {critDamage} (Текущее HP: {target.Health} / {target.MaxHealth} )");
    }
}
public class Skeleton : Monster //родительский класс скелетов
{
    public Skeleton(string name, int baseHealth, int baseDamage, int herolevel)
        : base(name, baseHealth, baseDamage, herolevel) { }
}
public class MaceSkeleton : Skeleton
{
    public MaceSkeleton(int heroLevel)
        : base("Скелет с булавой", 30, 9, heroLevel) { }
    public override void Attack(GameData target)
    {
        target.TakeDamage(Damage);
        Console.WriteLine($"{Name} бьёт булавой на {Damage} урона! (Текущее HP: {target.Health} / {target.MaxHealth})");
    }
}
public class SaberSkeleton : Skeleton
{
    public SaberSkeleton(int heroLevel)
        : base("Скелет с саблей", baseHealth: 24, baseDamage: 8, heroLevel) { }
    public override void Attack(GameData target)
    {
        var (totalDamage, isCritAttack) = RollDamage(critChance: 30, multiplier: 1.5);
        target.TakeDamage(totalDamage);
        Console.WriteLine(isCritAttack
            ? $"{Name} проводит стремительный выпад саблей и критует на {totalDamage} урона! (Текущее HP: {target.Health} / {target.MaxHealth} )"
            : $"{Name} полосует ржавой саблей на {totalDamage} урона! (Текущее HP: {target.Health} / {target.MaxHealth} )");
    }
}
public class VampireRace : Monster //родительный класс вампиров
{
    public VampireRace(string name, int baseHealth, int baseDamage, int herolevel)
        : base(name, baseHealth, baseDamage, herolevel) { }
    public void SelfHeal(int healAmount)
    {
        Heal(healAmount);
        Console.WriteLine($"{Name} восстанавливает {healAmount} HP! (HP вампира: {Health} / {MaxHealth} )");
    }
}
public class Vampire : VampireRace
{
    public Vampire(int heroLevel)
        : base("Вампир", baseHealth: 30, baseDamage: 5, heroLevel) { }
    public override void Attack(GameData target)
    {
        var (totalDamage, isCritAttack) = RollDamage(critChance: 50, multiplier: 1.2);
        target.TakeDamage(totalDamage);
        Console.WriteLine(isCritAttack
            ? $"{Name} проводит стремительный выпад и кусает вас на {totalDamage} урона! (Текущее HP: {target.Health} / {target.MaxHealth} )"
            : $"{Name} изящно обходит вас и ранит когтями на {totalDamage} урона! (Текущее HP:  {target.Health} / {target.MaxHealth} )");
        SelfHeal(5);
    }
}
public class OldVampire : VampireRace
{
    public OldVampire(int heroLevel)
        : base("Древний Вампир", baseHealth: 45, baseDamage: 10, heroLevel) { }
    public override void Attack(GameData target)
    {
        var (totalDamage, isCritAttack) = RollDamage(critChance: 50, multiplier: 1.2);
        target.TakeDamage(totalDamage);
        Console.WriteLine(isCritAttack
            ? $"{Name} проводит стремительный выпад и кусает вас на {totalDamage} урона! (Текущее HP:  {target.Health} / {target.MaxHealth} )"
            : $"{Name} изящно обходит вас и ранит когтями на {totalDamage} урона! (Текущее HP:  {target.Health} / {target.MaxHealth} )");
        SelfHeal(15);
    }
}