public class Monster : Character//родительный класс монстров
{
    public int Damage { get; set; }
    public int GoldReward { get; set; }
    public Monster(string name, int health, int damage, int herolevel, int baseGold = 15)
    {
        Name = name;
        Health = health;
        Damage = damage;
        GoldReward = baseGold;
        ScaleStatsByLevel(herolevel);
        MaxHealth = Health;
    }
    private void ScaleStatsByLevel(int heroLevel)
    {
        Health += (int)(Health * 0.2 * heroLevel);
        Damage += (int)(Damage * 0.15 * heroLevel);
        GoldReward += (int)(GoldReward * 0.25 * heroLevel);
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
public class RedDragon : Monster
{
    private int _turnCounter = 0;
    public RedDragon(int heroLevel)
        : base("Древний Красный Дракон", health: 100, damage: 16, heroLevel, baseGold: 250) { }
    public override void Attack(GameData target)
    {
        _turnCounter++;
        if (_turnCounter % 3 == 0)
        {
            int fireDamage = Damage * 2;
            target.TakeDamage(fireDamage);
            Console.WriteLine($"{Name} испепеляет вас ОГНЕННЫМ ДЫХАНИЕМ! на {fireDamage} урона! (Ваше HP: {target.Health}/{target.MaxHealth})");
        }
        else
        {
            var (totalDamage, isCrit) = RollDamage(critChance: 20, multiplier: 1.5);
            target.TakeDamage(totalDamage);
            Console.WriteLine(isCrit
                ? $"{Name} сокрушает вас мощным ударом хвоста на {totalDamage} урона! (Ваше HP: {target.Health}/{target.MaxHealth})"
                : $"{Name} полосует вас когтями на {totalDamage} урона! (Ваше HP: {target.Health}/{target.MaxHealth})");
        }
        if ( _turnCounter % 2 == 0)
        {
            int healAmount = 10;
            Heal(healAmount);
            Console.WriteLine($"{Name} быстро регенерирует, он восстановил {healAmount} HP! (HP Древнего Красного Дракона: {Health} / {MaxHealth} )");
        }
    }
}