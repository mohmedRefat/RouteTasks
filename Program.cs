using System;


//* Q1
class Book
{
    public string Title;
    public int Pages;
}

class Program
{
    static void Main()
    {
        object book = new Book
        {
            Title = "Test",
            Pages = 33
        };
        //* q1      Print Object name
        Console.WriteLine(book);



        //* q2     
        Console.WriteLine(book.ToString());
        Console.WriteLine(book.Equals(book));
        Console.WriteLine(book.GetHashCode());
        Console.WriteLine(book.GetType());



        //* q3

        //* COmpile error cuz u put string in int variable
        // int pages = "464";

        int pages = int.Parse("464");





    }




}