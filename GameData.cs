public class GameData : Character//герой и данные для сохранения
{
    public int Level { get; set; } = 0;
    public int Gold { get; set; } = 50;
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
