//task1
// string a = Console.ReadLine();
// System.Console.WriteLine($"{a} {a}");

//task2
// string name = Console.ReadLine();
// string surname = Console.ReadLine();
// System.Console.WriteLine($"Student: {name} {surname}");

//task3
// string game = Console.ReadLine();
// string genre = Console.ReadLine();
// System.Console.WriteLine($"Я рекомендую вам играть в {game}. Это игра в жанре {genre}.");

//task4
// string name = Console.ReadLine();
// System.Console.WriteLine("*********");
// System.Console.WriteLine($" * {name} *");
// System.Console.WriteLine("*********");

//task5
// int a = int.Parse(Console.ReadLine());
// System.Console.WriteLine($"Back: {a-1}, Next: {a+1}");

//task6
// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine($"V etom gode vam ispolnyaetsya {2026-a}!");

//task7
// int pizza = int.Parse(Console.ReadLine());
// int people = Convert.ToInt16(Console.ReadLine());
// System.Console.WriteLine($"Vsem dostanetsa po {pizza / people} kuska pizza.");

//task8
// int a = int.Parse(Console.ReadLine());
// System.Console.WriteLine($"v {a} chasakh vsego: {a * 60} minut, {a * 60 * 60} second.");

//task9
// double price = double.Parse(Console.ReadLine());
// int count = int.Parse(Console.ReadLine());
// System.Console.WriteLine($"Itogo k oplate: {price * count}.");

//task10
int a = int.Parse(Console.ReadLine());
int b = int.Parse(Console.ReadLine());

int temp = a;
a = b;
b = temp;
System.Console.WriteLine($"Aknun a = {a} va b = {b}");