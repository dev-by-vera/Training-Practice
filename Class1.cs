//Таблица типов данных и их хранение в памяти (C#)
// задание 1
//Значимые(Value types):byte, sbyte, short, ushort, int, uint, long, ulong,float, double, decimal,bool, char,struct (все хранят само значение, в стеке)
//Ссылочные (Reference types): string,  object,int[], string[],class (все хранят ссылку, в куче)

//задание 2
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
//задание 3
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
//задание 4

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

//задание 5
int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };

int max = numbers[0];
int sum = 0;
int count = 0;

foreach (int number in numbers)
{
    if (number > max)
    {
        max = number;
    }

    if (number % 2 == 0)
    {
        sum += number;
    }

    if (number > 10 && number < 25)
    {
        count++;
    }
}

Console.WriteLine("Максимальное число: " + max);
Console.WriteLine("Сумма чётных чисел: " + sum);
Console.WriteLine("Количество чисел: " + count);


//задание 6
int balance = 1000;

while (true)
{
    Console.WriteLine("1 - Показать баланс");
    Console.WriteLine("2 - Пополнить счёт");
    Console.WriteLine("3 - Снять наличные");
    Console.WriteLine("4 - Выход");
    Console.Write("Выберите действие: ");

    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Console.WriteLine("Ваш баланс: " + balance);
            break;

        case 2:
            Console.Write("Введите сумму пополнения: ");
            int deposit = Convert.ToInt32(Console.ReadLine());

            if (deposit > 0)
            {
                balance += deposit;
                Console.WriteLine("Счёт пополнен");
            }
            else
            {
                Console.WriteLine("Некорректная сумма");
            }
            break;

        case 3:
            Console.Write("Введите сумму снятия: ");
            int withdraw = Convert.ToInt32(Console.ReadLine());

            if (withdraw > 0 && withdraw <= balance)
            {
                balance -= withdraw;
                Console.WriteLine("Деньги сняты");
            }
            else
            {
                Console.WriteLine("Недостаточно средств или некорректная сумма");
            }
            break;

        case 4:
            Console.WriteLine("Выход из программы");
            return;

        default:
            Console.WriteLine("Неверный выбор");
            break;
    }

    Console.WriteLine();
}