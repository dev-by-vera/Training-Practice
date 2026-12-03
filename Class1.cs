//Таблица типов данных и их хранение в памяти (C#)
//Значимые(Value types):byte, sbyte, short, ushort, int, uint, long, ulong,float, double, decimal,bool, char,struct (все хранят само значение, в стеке)
//Ссылочные (Reference types): string,  object,int[], string[],class (все хранят ссылку, в куче)

//задание 1
int[] temps = { -5, 0, 12, 26, 18, -1, 31 };
foreach (int temp in temps)
{
    Console.WriteLine(temp);
    if (temp<0)
        Console.WriteLine("Холодно, наденьте пуховик");
    else if (temp>=0 && temp <= 15) 
        Console.WriteLine("Прохладно, нужна куртка");
    else if (temp>=16 && temp <= 25)
        Console.WriteLine("Тепло, хватит кофты");
    else
        Console.WriteLine("Жарко, берите футболку");
}
//задание 2
for (int i = 1; i <= 30; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
        Console.WriteLine("FizzBuzz");
    else if (i % 5 == 0)
        Console.WriteLine("Buzz");
    else if (i % 3 == 0)
        Console.WriteLine("Fizz");
    else
        Console.WriteLine(i);
}
//задание 3

string secret = "csharp123";
string password;
int attempts = 0;
do
{
    Console.WriteLine("Введите пароль:");
    password = Console.ReadLine();

    attempts++;

    if (password == secret)
    {
        Console.WriteLine("Доступ разрешён");
        break;
    }

    if (attempts == 3)
    {
        Console.WriteLine("Аккаунт заблокирован");
    }
}
while (attempts < 3);

//задание 4
int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };
int maxnumbers = numbers[0];
foreach (int maxnumber in numbers)
    if (numbers> maxnumbers)
    {
        max = number;
    }
Console.WriteLine(maxnumbers);