using System;

public class Deposit
{
    public virtual int Id { get; set; }
    public virtual string Owner { get; set; }
    private decimal _sum;
    public virtual decimal Sum
    {
        get { return _sum; }
        set
        {
            if (value < 10000 || value > 200000) throw new Exception();
            _sum = value;
        }
    }
    private int _months;
    public virtual int Months
    {
        get { return _months; }
        set
        {
            if (value < 3 || value > 36) throw new Exception();
            _months = value;
        }
    }
    public virtual double Percent
    {
        get
        {
            if (Months <= 6) return 5;
            if (Months <= 12) return 7;
            if (Months <= 24) return 8;
            return 10;
        }
    }
    public virtual DateTime StartDate { get; set; }
    public Deposit(int id, string owner, decimal sum, int months)
    {
        Id = id;
        Owner = owner;
        Sum = sum;
        Months = months;
        StartDate = DateTime.Now;
    }
    public virtual void Info()
    {
        Console.WriteLine("Депозит №" + Id);
        Console.WriteLine("Владелец: " + Owner);
        Console.WriteLine("Сумма: " + Sum);
        Console.WriteLine("Срок: " + Months);
        Console.WriteLine("Процент: " + Percent);
        Console.WriteLine("Дата: " + StartDate);
    }
    public virtual decimal CloseDeposit()
    {
        int m = (int)((DateTime.Now - StartDate).Days / 30);
        if (m < 0) m = 0;
        if (m > Months) m = Months;
        decimal profit = Sum * (decimal)(Percent / 100) * m / 12;
        return Sum + profit;
    }
}

public class Credit : Deposit
{
    public Credit(int id, string owner, decimal sum, int months) : base(id, owner, sum, months) { }
    public override double Percent
    {
        get
        {
            if (Months <= 6) return 12;
            if (Months <= 12) return 15;
            return 18;
        }
    }
    public override void Info()
    {
        Console.WriteLine("Кредит №" + Id);
        Console.WriteLine("Заемщик: " + Owner);
        Console.WriteLine("Сумма: " + Sum);
        Console.WriteLine("Срок: " + Months);
        Console.WriteLine("Процент: " + Percent);
    }
    public override decimal CloseDeposit()
    {
        int m = (int)((DateTime.Now - StartDate).Days / 30);
        if (m < 0) m = 0;
        decimal debt = Sum + Sum * (decimal)(Percent / 100) * m / 12;
        return debt;
    }
}

public class Money
{
    private int grn;
    private int kop;
    public int Grn
    {
        get { return grn; }
        set { grn = value; }
    }
    public int Kop
    {
        get { return kop; }
        set
        {
            kop = value;
            while (kop >= 100)
            {
                kop -= 100;
                grn++;
            }
        }
    }
    public Money(int g, int k)
    {
        Grn = g;
        Kop = k;
    }
    public void Print()
    {
        Console.WriteLine(Grn + " грн " + Kop + " коп");
    }
    public void Reduce(int p)
    {
        int t = Grn * 100 + Kop;
        t -= t * p / 100;
        Grn = t / 100;
        Kop = t % 100;
    }
}

public class Good
{
    public string Name { get; set; }
    public int Count { get; set; }
    public Money Price { get; set; }
    public Good(string n, int c, Money price)
    {
        Name = n;
        Count = c;
        Price = price;
    }
}

public class Airplane
{
    public string Name { get; set; }
    public int Seats { get; set; }
    public int Cargo { get; set; }
    public int Range { get; set; }
    public int FuelUse { get; set; }
    public Airplane(string n, int s, int c, int r, int f)
    {
        Name = n;
        Seats = s;
        Cargo = c;
        Range = r;
        FuelUse = f;
    }
}

public class Company
{
    public Airplane[] Planes;
    public Company(Airplane[] p)
    {
        Planes = p;
    }
    public int TotalSeats()
    {
        int s = 0;
        for (int i = 0; i < Planes.Length; i++) s += Planes[i].Seats;
        return s;
    }
    public int TotalCargo()
    {
        int c = 0;
        for (int i = 0; i < Planes.Length; i++) c += Planes[i].Cargo;
        return c;
    }
    public void SortByRange()
    {
        for (int i = 0; i < Planes.Length; i++)
            for (int j = i + 1; j < Planes.Length; j++)
                if (Planes[i].Range > Planes[j].Range)
                {
                    Airplane t = Planes[i];
                    Planes[i] = Planes[j];
                    Planes[j] = t;
                }
    }
    public Airplane FindFuel(int min, int max)
    {
        for (int i = 0; i < Planes.Length; i++)
            if (Planes[i].FuelUse >= min && Planes[i].FuelUse <= max)
                return Planes[i];
        return null;
    }
}

public class Course
{
    public string Name { get; set; }
    public string Desc { get; set; }
    public Course(string n, string d)
    {
        Name = n;
        Desc = d;
    }
    public virtual int Price { get { return 0; } }
}

public class PaidCourse : Course
{
    private int price;
    public override int Price { get { return price; } }
    public PaidCourse(string n, string d, int p) : base(n, d)
    {
        price = p;
    }
}

public class FreeCourse : Course
{
    public FreeCourse(string n, string d) : base(n, d) { }
}

public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    private Course[] courses = new Course[100];
    private int count = 0;

    public User(string n, string e)
    {
        Name = n;
        Email = e;
    }

    public void AddCourse(Course c)
    {
        courses[count++] = c;
    }

    public void RemoveCourse(Course c)
    {
        for (int i = 0; i < count; i++)
            if (courses[i] == c)
            {
                for (int j = i; j < count - 1; j++)
                    courses[j] = courses[j + 1];
                count--;
                break;
            }
    }

    public int GetTotalAmount()
    {
        int sum = 0;
        for (int i = 0; i < count; i++)
            sum += courses[i].Price;
        return sum;
    }
}

public class Product
{
    public string Name { get; set; }
    public int Price { get; set; }
    public int Weight { get; set; }
    public Product(string n, int p, int w)
    {
        Name = n;
        Price = p;
        Weight = w;
    }
}

public class Buy : Product
{
    public int Count { get; set; }
    public int TotalPrice { get; set; }
    public int TotalWeight { get; set; }
    public Buy(string n, int p, int w, int c) : base(n, p, w)
    {
        Count = c;
        TotalPrice = p * c;
        TotalWeight = w * c;
    }
}

public class Check : Buy
{
    public Check(string n, int p, int w, int c) : base(n, p, w, c) { }
    public void Print()
    {
        Console.WriteLine(Name + " цена " + Price + " вес " + Weight);
        Console.WriteLine("К-во " + Count + " итого " + TotalPrice + " вес " + TotalWeight);
    }
}
