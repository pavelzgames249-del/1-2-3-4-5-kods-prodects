IOrderItem[] order =
{
    new Drink { Name = "Кофе", Volume = 200 },
    new Drink { Name = "Чай", Volume = 300 },
    new Food { Name = "Сэндвич", Weight = 250 }
};

decimal total = 0;

foreach (IOrderItem item in order)
{
    item.PrintInfo();
    total += item.GetPrice();
}

Console.WriteLine($"Итого: {total:F2}");


abstract class MenuItem
{
    public string Name;
    public abstract decimal GetPrice();
}
interface IOrderItem
{
    public decimal GetPrice();
    public void PrintInfo();
}
class Drink : MenuItem, IOrderItem
{
    public decimal Volume { get; set; }
    public override decimal GetPrice()
    {
        return Volume * 0.05m;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Блюдо: {Name}, Цена: {GetPrice():F2}");
    }
}
class Food : MenuItem, IOrderItem
{
    public decimal Weight { get; set; }
    public override decimal GetPrice()
    {
        return Weight * 0.02m;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Блюдо: {Name}, Цена: {GetPrice():F2}");
    }
}