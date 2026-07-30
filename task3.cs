//* To Enable the use of StringBuilder class

using System.Text;


//* Assigment 4



class Task3
{
    static void Main(string[] args)
    {

        //* Ql 

        string title = "clean code";
        string titleUper = title.ToUpper();
        //* Not change cuz string is immutable
        Console.WriteLine(title);
        Console.WriteLine(titleUper);

        Console.WriteLine("*******************************q2************************************");

        //* Q2

        string title1 = "Clean Code";
        string title2 = "Clean Code";
        //* True cuz they are pointing to the same object in memory
        Console.WriteLine(object.ReferenceEquals(title1, title2));

        Console.WriteLine("*******************************q3************************************");
        StringBuilder text = new StringBuilder("");
        text.Append("Book list");
        text.Append(" - Updated");
        Console.WriteLine(text.ToString());



        Console.WriteLine("*******************************q4************************************");

        text.Replace("Book List", "Library");
        Console.WriteLine(text.ToString());

        Console.WriteLine("*******************************q5************************************");

        //* Q5 String Concatenation
        int pages = 464;

        string result = "Book: " + title + ", Pages: " + pages;

        Console.WriteLine(result);


        Console.WriteLine("*******************************q6************************************");
        //* Q6 String Interpolation
        string result2 = $"Book: {title}, Pages: {pages}";
        Console.WriteLine(result2);


        Console.WriteLine("*******************************q7************************************");
        //* Q7 String Formatting
        string result3 = string.Format("Book: {0}, Pages: {1}", title, pages);
        Console.WriteLine(result3);



    }
}