namespace Nesneler1;

class Number
{
    private int _number = 3; // field | alan

    // ctor: yapıcı metot, nesne oluşturulduğunda çalışır.
    public Number()
    {
        Console.WriteLine("number sınıfından bir örnek (instance) türetildi");
        Console.WriteLine($"number: {_number:N0}");
    }

    public Number(int singleNumber, string description, int count = -1)
    {
        SingleNumber = singleNumber;
        Description = description;
        Count = count;

    }

    public int SingleNumber // full property
    {
        get
        {
            return _number;
        }
        set
        {
            if (value < 0)
            {
                _number = 0;
            }
            else
            {
                _number = value;
            }
        }
    }

    private string description = string.Empty;

    public string Description
    {
        get { return description; }
        set { description = value; }
    }

    public int Count { get; set; } // auto property

    // özel bir kontrol gerekmiyorsa bu kısa biçimi kullanabiliriz:
    // number.Count = 5;   // set
    // Console.WriteLine(number.Count);   // get
}
