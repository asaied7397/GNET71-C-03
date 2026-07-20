using System.Text;

namespace Assignment02;

class Program
{
    static void Main(string[] args)
    {
        #region Question01
        // int pages = 464;
        // bool isAvailable = true;
        // if (pages > 300 && isAvailable)
        // {
        //     Console.WriteLine("You can borrow the book.");
        // }
        // else
        // {
        //     Console.WriteLine("You cannot borrow the book.");
        // }
        #endregion

        #region Question02
        // string title = "Refactoring";
        // switch (title)
        // {
        //     case "Refactoring":
        //         Console.WriteLine("Great Choice");
        //         break;
        //     case "Clean Code":
        //         Console.WriteLine("Great Choice");
        //         break;
        //     case "Nice Pick":
        //         Console.WriteLine("Great Choice");
        //         break;
        //     default:
        //         Console.WriteLine("Never heard of it");
        //         break;
        // }
        #endregion

        #region Question03
        // int pages = 464;
        // StringBuilder sizeLabel = new StringBuilder();
        // sizeLabel.Append(pages > 300 ? "Long Book" : "Short Book");
        // Console.WriteLine(sizeLabel.ToString());
        #endregion

        #region Question04
        // string[] books = { "Refactoring", "Clean Code", "The Programmatic Programmer" };
        // for (int i = 0; i < books.Length; i++)
        // {
        //     Console.WriteLine($"Book Title: {books[i]}, and Number: {i + 1}");
        // }

        #endregion

        #region Question05
        // string[] books = { "Refactoring", "Clean Code", "The Programmatic Programmer" };
        // int index = 0;
        // while (index < 3)
        // {
        //     Console.WriteLine($"Book Title: {books[index]}");
        //     index++;
        // }
        #endregion

        #region Question06
        // int index = 0;
        // do
        // {
        //     Console.WriteLine($"Checking Book ....");
        //     index++;
        // } while (index < 3);
        #endregion

        #region Question07
        // string[] books = { "Refactoring", "Clean Code", "The Programmatic Programmer" };
        // foreach (string book in books)
        // {
        //     Console.WriteLine($"Book Title: {book}");
        // }
        #endregion

        #region Question08
        // string[] books = { "Clean Code", "Refactoring", "The Programmatic Programmer" };
        // for (int i = 0; i < books.Length; i++)
        // {
        //     if (books[i] == "Refactoring")
        //     {
        //         Console.WriteLine($"Found the book: {books[i]}");
        //         break;
        //     }
        //     Console.WriteLine($"Title: {books[i]}");
        // }
        #endregion

        #region Question09
        // string[] books = { "Clean Code", "Refactoring", "The Programmatic Programmer" };
        // for (int i = 0; i < books.Length; i++)
        // {
        //     if (books[i] == "Refactoring")
        //     {
        //         continue;
        //     }
        //     Console.WriteLine($"Title: {books[i]}");
        // }
        #endregion

        #region Question10
        // string[] books = { "Clean Code", "Refactoring", "The Programmatic Programmer" };
        // void PrintFirstBook(string[] bookList)
        // {
        //     if (books.Length == 0) return;
        //     Console.WriteLine($"First Book: {bookList[0]}");
        // }
        // PrintFirstBook(books);
        #endregion
    }
}
