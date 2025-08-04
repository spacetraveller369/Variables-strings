using System;


// 1. Среднее арифметическое трёх чисел

/*
 class Program
 {
    static void Main()
    {
        double a = 4.5, b = 7.2, c = 10.3;
        double avg = (a + b + c) / 3;
        Console.WriteLine($"Среднее арифметическое: {avg}");
    }
}; 

// 2. Количество цифр в числе

int number = 123456;
int count = number.ToString().Length;
Console.WriteLine($"Количество цифр: {count}");

// 3. Горизонтальная линия из звёздочек

int L = 10;
Console.WriteLine(new string('*', L));

int hour = DateTime.Now.Hour;
if (hour >= 18)
    Console.WriteLine("Добрый вечер!");
else
    Console.WriteLine("Добрый день!");

// 4. Приветствие в зависимости от времени

int hour = DateTime.Now.Hour;
if (hour >= 18)
    Console.WriteLine("Добрый вечер!");
else
    Console.WriteLine("Добрый день!");

// 5. Случайный пароль длиной от M до N

Random rnd = new Random();
int M = 6, N = 10;
int length = rnd.Next(M, N + 1);
string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
string password = new string(Enumerable.Repeat(chars, length)
    .Select(s => s[rnd.Next(s.Length)]).ToArray());
Console.WriteLine($"Пароль: {password}");

// 6. Факториалы чисел от 0 до 25

for (int i = 0; i <= 25; i++)
{
    Console.WriteLine($"{i}! = {Factorial(i)}");
}

static long Factorial(int n)
{
    long result = 1;
    for (int i = 1; i <= n; i++)
        result *= i;
    return result;
}


// 7. Простые числа от 3 до 1 000 000

for (int i = 3; i <= 1000000; i++)
{
    if (IsPrime(i)) Console.WriteLine(i);
}

static bool IsPrime(int n)
{
    if (n < 2) return false;
    for (int i = 2; i * i <= n; i++)
        if (n % i == 0) return false;
    return true;
}


// 8. Таблица Пифагора 10×10

for (int i = 1; i <= 10; i++)
{
    for (int j = 1; j <= 10; j++)
    {
        Console.Write($"{i * j,4}");
    }
    Console.WriteLine();
}

// 9. Счастливые трамвайные билеты


for (int i = 0; i <= 999999; i++)
{
    string s = i.ToString("D6");
    int sum1 = s.Take(3).Sum(ch => ch - '0');
    int sum2 = s.Skip(3).Take(3).Sum(ch => ch - '0');
    if (sum1 == sum2)
        Console.WriteLine(s);
}

// 10. Игровой автомат 

Random rnd = new Random();
int money = 5000;

while (money > 0)
{
    Console.WriteLine($"Ваш баланс: {money} грн. Нажмите любую клавишу для игры...");
    Console.ReadKey();

    money -= 10;
    int a = rnd.Next(0, 8);
    int b = rnd.Next(0, 8);
    int c = rnd.Next(0, 8);

    Console.WriteLine($"\nВыпало: {a} {b} {c}");

    if (a == b && b == c)
    {
        money += 50;
        Console.WriteLine("Вы выиграли 50 грн!");
    }
    if (money <= 0) Console.WriteLine("Вы проиграли!");
}

// 1. Ввести строку и символ, показать индексы и количество совпадений

Console.Write("Введите строку: ");
string text = Console.ReadLine();

Console.Write("Введите символ: ");
char ch = Console.ReadKey().KeyChar;
Console.WriteLine();

int count = 0;
for (int i = 0; i < text.Length; i++)
{
    if (text[i] == ch)
    {
        Console.WriteLine($"Совпадение на индексе {i}");
        count++;
    }
}
Console.WriteLine($"Всего совпадений: {count}");

// 2. Количество слов во введённом предложении

Console.Write("Введите предложение: ");
string sentence = Console.ReadLine();

int words = sentence.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
Console.WriteLine($"Количество слов: {words}");

// 3. Определить, является ли строка палиндромом

Console.Write("Введите строку: ");
string input = Console.ReadLine().ToLower().Replace(" ", "");

string reversed = new string(input.Reverse().ToArray());

if (input == reversed)
    Console.WriteLine("Строка является палиндромом.");
else
    Console.WriteLine("Строка не является палиндромом.");


