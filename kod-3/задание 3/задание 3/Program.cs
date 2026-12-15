Product banan = new Product(100, 10, "Банан");
banan.PrintInfo();
banan.Price = -50;
banan.Sell(3);
if (!banan.Sell(20))
{
    Console.WriteLine("Недостаточно товара");
}
banan.PrintInfo();

//banan.Stock = 100; не скомпилируеться потому что я ему не дал разрешение меняться set он доступен только к просмотру



class Product
{
    private decimal _price;
    private int _stock;
    public string Name {  get; private set; }
    public Product(decimal price, int stock, string name)
    {
        _stock = stock;
        Price = price;
        Name = name;
    }
    public decimal Price
    {
        get { return _price; }
        set
        {
            if (value <= 0) { Console.WriteLine("ди нафиг"); }
            else { _price = value; }
        }
    }
    public int Stock
    {
        get { return _stock; }
    }
    public bool Sell(int count)
    {
        if (count > 0 && _stock >= count)
        { 
            _stock -= count;
            return true;
        }
        else { return false; }
    }
    public void PrintInfo()
    {
        Console.WriteLine($"название: {Name}\nцена: {_price}\nостаток: {_stock}\n");
    }
}
