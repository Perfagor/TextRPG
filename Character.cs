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