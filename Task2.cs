// //*Assignment 3

// class Task2
// {
// //* q10 Method to print the first book in the array
//   public static void PrintFirstBook(string[] books)
//     {
//         if (books.Length > 0)
//         {
//             Console.WriteLine($"The first book is: {books[0]}");
//         }
//         else
//         {
//             return;
//         }
//     }

//     static void Main()
//     {
//         //* Q1

//         int pages = 464;
//         bool isAvailable = true;

//         if (pages > 300 && isAvailable)
//         {
//             Console.WriteLine("U can borrow this book");
//         }
//         else
//         {
//             Console.WriteLine("U cannot borrow this book");
//         }

//         Console.WriteLine("*******************************************************************");

//         //* q2

//         string title = "Refactoring";

//         switch (title)
//         {
//             case "Refactoring":
//                 Console.WriteLine("Nice Pick!");
//                 break;
//             case "Clean Code":
//                 Console.WriteLine("Great Choice!");
//                 break;
//             default:
//                 Console.WriteLine("never Heard of it");
//                 break;
//         }
//         Console.WriteLine("*******************************************************************");


//         //* Q3 

//         int pagesQuestion3 = 464;

//         string sizeLabel = (pagesQuestion3 > 300) ? "Long Book" : "Short Book";

//         Console.WriteLine("*******************************************************************");



//         //* Q4

//         string[] books ={
//                         "Clean Code",
//                    "The Pragmatic Programmer",
//                      "Refactoring"
//                      };
//         for (int i = 0; i < books.Length; i++)
//         {
//             Console.WriteLine($"{i + 1}. {books[i]}");
//         }

//         Console.WriteLine("*******************************************************************");


//         //* Q5

//         int j = 0;

//         while (j < books.Length)
//         {
//             Console.WriteLine(books[j]);
//             j++;
//         }

//         Console.WriteLine("*******************************************************************");

//         //*q6

//         Console.WriteLine("Enter the number of books to detrimine of books is Long or Short");
//         int count = 0;
//         while (count < 3)
//         {
//             Console.WriteLine("Enter the number of pages in the book:");
//             int pagesInBook = int.Parse(Console.ReadLine() ?? "0");
//             Console.WriteLine("Checking the book size...");

//             string pageLabel = (pagesInBook > 300) ? "Long Book" : "Short Book";
//             Console.WriteLine($"The book is a {pageLabel}");
//             count++;


//         }

//         Console.WriteLine("*******************************************************************");

//         //* Q7

//         foreach (string book in books)
//         {
//             Console.WriteLine(book);
//         }

//         Console.WriteLine("*******************************************************************");



//         //* Q8
//         foreach (string book in books)
//         {
//             if (book == "Refactoring")
//             {
//                 break;
//             }

//             Console.WriteLine(book);

//         }
//         //* q9
//         Console.WriteLine("*******************************************************************");

//         foreach (string book in books)
//         {
//             if (book == "The Pragmatic Programmer")
//             {
//                 continue;
//             }
//             Console.WriteLine(book);
//         }


//         Console.WriteLine("*******************************************************************");

//         //* Q10
    

//     PrintFirstBook(books);



// }





// }