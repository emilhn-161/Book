<<<<<<< HEAD
﻿#region 2
//Console.Write("Введите число: "); 
//int n = int.Parse(Console.ReadLine()); 
//if (n % 2 == 0) 
//{
//    Console.WriteLine("Четное число"); 
//}
//else;
#endregion


#region 4 

//int i = 1;
//int sum = 0;

//while (i <= 10)
//{
//   sum+= i;
//    i++;
//}
//Console.WriteLine("sum" + sum );

#endregion

#region 5

//int[] numbers = { 5, 8, 3, 12, 6 };
//int largets = numbers[0];
//for (int i = 1; i < numbers.Length; i++) 
//if (numbers[i] > largets)

//{
//    largets = numbers[i];
//}
//Console.WriteLine("largets number = " + largets);


#endregion

#region 6

//Console.WriteLine("sozu yazin");
//string world = Console.ReadLine().ToLower();
//int vowelCount = 0;
//foreach(char c in world)    
//    if("aeiou".Contains(c))
//    {  vowelCount++; }
//Console.WriteLine("kolicestvo qlasnix:" + vowelCount);

#endregion 

#region 7

//Console.WriteLine("sozu yazin");
//string text = Console.ReadLine();
//string reserved = "";
//for (int i = text.Length - 1; i >= 0; i--)
//{
//    reserved += text[i];
//}
//Console.WriteLine("ters soz;" +  reserved);

#endregion

#region 8

//Console.WriteLine("reqemi yazin");
//int number = int.Parse(Console.ReadLine());
//for (int i = 1; i <= 10; i++)
//{
//    int result = number * i;

//    Console.WriteLine($"{number} x {i}={result}");
}
#endregion

#region 9

List<string> names = new List<string> { "Alice", "Bob", "Charlie", "David", "Emma" };

Console.Write("Введите имя для поиска: ");
string inputName = Console.ReadLine();


if (names.Contains(inputName)) 
{
    Console.WriteLine("Имя найдено!");
}
else
{
    Console.WriteLine("Имя не найдено!");
}

#endregion
=======
﻿using System;
using System.Collections.Generic;
using System.Linq;


namespace ConsoleApp3
{
    class Program
    {
        static void Main(string[] args)
        {

            var osho = new Author("Osho");
            var tolstoy = new Author("Lev Tolstoy");
            var ronda = new Author("Ronda Bern");
            var fyodor = new Author("Fyodor Dostoyevski");



            var philosophy = new Genre("Fəlsəfə");
            var classic = new Genre("Klassik");
            var personal = new Genre("Motivasiya");



            var books = new List<Book>
{
new Book("Svaboda", osho, philosophy, 12, 15),
new Book("Voyna i Mir", tolstoy, classic, 18, 20),
new Book("Put Jizni", tolstoy, classic, 14, 10),
new Book("The Secret", ronda, personal, 10, 25),
new Book("Prestuplenie i Nakazanie", fyodor, classic, 16, 12)
};


            foreach (var b in books)
                b.Author.Books.Add(b);



            var customers = new List<Customer>
{
new Customer("Emil Najafov"),
new Customer("Ali Mammadov")
};


            Console.WriteLine("\n--- BÜTÜN KİTABLAR ---");
            foreach (var b in books) Console.WriteLine(b);



            Console.WriteLine("\n--- KITAB REDAKTƏ (The Secret) ---");
            var editBook = books.First(b => b.Title == "The Secret");
            editBook.Price = 12;
            editBook.Stock = 30;
            Console.WriteLine(editBook);


            Console.WriteLine("\n--- KITAB SIL (Put Jizni) ---");
            var deleteBook = books.First(b => b.Title == "Put Jizni");
            books.Remove(deleteBook);
            foreach (var b in books) Console.WriteLine(b);


            Console.WriteLine("\n--- Yeni Sifariş ---");
            var order1 = new Order(customers[0], books[0], 2);
            Console.WriteLine(order1);



            Console.WriteLine("\n--- Tolstoy'un Kitabları ---");
            foreach (var b in tolstoy.Books) Console.WriteLine(b);



            Console.WriteLine("\n--- Klassik Janrı Kitabları ---");
            foreach (var b in books.Where(x => x.Genre == classic)) Console.WriteLine(b);



        }
    }
}
>>>>>>> f8cc21f (done)
