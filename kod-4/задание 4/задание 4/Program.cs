int ff = 0;

Character[] m1 =
{
    new Warrior{Name = "воин очкошник", Health = 50},
    new Mage{Name = "гарипотер без палочки", Health = 50},
    new Archer{Name = "косоглазый лучник",Health = 50},
};
Character Boss = new Character();
Boss.Name = "колобок";
Boss.Health = 100;

while(Boss.Health > 0)
{
    foreach (Character c in m1)
    {
        Boss.Health -= c.Attack();
        if(Boss.Health <= 0) { Boss.Health = 0; }
        Console.WriteLine($"атакавал: {c.Name}\nу боса осталось {Boss.Health} здоровья\n");
        if (Boss.Health <= 0) { break; }
    }
    ff++;
}
if (Boss.Health <= 0)
{
    Console.WriteLine($"потребовалось {ff} раундов");
}

class Character
{
    public string Name {  get; set; }
    public int Health {  get; set; }
    public virtual int Attack()
    {
        return 10;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"{Name} здоровье: {Health}");
    }
}
class Warrior : Character
{
    public override int Attack()
    {
        return 15;
    }
}
class Mage : Character
{
    public override int Attack()
    {
        return 20;
    }
}
class Archer : Character
{
    public override int Attack()
    {
        return 12;
    }
}