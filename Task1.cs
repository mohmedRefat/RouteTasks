// using System;


// //* Q1
// class Book
// {
//     public string Title;
//     public int Pages;
// }

// class Program
// {

//     //* Adding comments
//     static void Main()
//     {
//         object book = new Book
//         {
//             Title = "Test",
//             Pages = 33
//         };
//         //* q1      Print Object name
//         Console.WriteLine(book);



//         //* q2     
//         Console.WriteLine(book.ToString());
//         Console.WriteLine(book.Equals(book));
//         Console.WriteLine(book.GetHashCode());
//         Console.WriteLine(book.GetType());



//         //* q3

//         //* COmpile error cuz u put string in int variable
//         // int pages = "464";

//         int pages = int.Parse("464");

//         //* Q4

//         try
//         {
//             int first = 10;
//             int second = 0;
//             int result = first / second;
//         }
//         catch
//         {
//             Console.WriteLine("Cannot divide by zero");
//         }
//         finally
//         {
//             Console.WriteLine("Done");
//         }


//         //*q5  implicit casting from int to double
//         int pagesQuestion5 = 300;

//         double pages_double = pagesQuestion5;

//         Console.WriteLine(pages_double);

//         //* q6 explicit casting from double to int
//         double price = 49.99;

//         int newPrice = (int)price;

//         //*remove decimal part from double and turned into int

//         Console.WriteLine(newPrice);


//         //* q7 using covert
//         string pagesText = "464";

//         int pagesQuestion7 = Convert.ToInt32(pagesText);

//         Console.WriteLine(pagesQuestion7);
//         //* q8 using parse

//         string yearText = "2023";

//         int year = int.Parse(yearText);

//         Console.WriteLine(year);

//         string badText = "abc";


//         //* try parse to avoid error if the string is not a valid num u can turned into 
//         if (int.TryParse(badText, out int number))
//         {
//             Console.WriteLine(number);
//         }
//         else
//         {
//             Console.WriteLine("Invalid number");
//         }

//         //* q9
//         int pagesQuestion9 = 464;

//         string text = pagesQuestion9.ToString();

//         Console.WriteLine(text);

//         Console.WriteLine(text.GetType());



//     }







// }