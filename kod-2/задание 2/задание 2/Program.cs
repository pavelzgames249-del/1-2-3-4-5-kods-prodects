Employee m1 = new Employee("Алежа", 10000);
m1.PrintInfo();
Manager m2 = new Manager("Кирил", 10000);
m2.PrintInfo();
Developer m3 = new Developer("Настя", 10000);
m3.PrintInfo();



class Employee
{
    public string Name {  get; set; }
    public decimal BaseSalary {  get; set; }
    public Employee(string name, decimal baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }
    public virtual decimal Getsalary()
    {
        return BaseSalary;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"{Name} зарплата: {Getsalary()}");
    }
}
class Manager : Employee
{
    public Manager(string name, decimal BaseSalary) : base(name, BaseSalary)
    {
    }
    public override decimal Getsalary()
    {
        return BaseSalary * 1.5m;
    }
}
class Developer : Employee
{
    public Developer(string name, decimal BaseSalary) : base(name, BaseSalary)
    {
    }
    public override decimal Getsalary()
    {
        return BaseSalary * 1.2m;
    }
}