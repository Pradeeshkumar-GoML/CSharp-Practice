using System;
using System.Collections.Generic;

class Program
{
    static List<Book> books = new List<Book>();

    static void Main(string[] args)
    {
        int choice;

        do
        {
            Console.WriteLine("\nLIBRARY MANAGEMENT SYSTEM");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. View Books");
            Console.WriteLine("3. Search Book");
            Console.WriteLine("4. Issue Book");
            Console.WriteLine("5. Return Book");
            Console.WriteLine("6. Exit");

            Console.Write("Enter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddBook();
                    break;

                case 2:
                    ViewBooks();
                    break;

                case 3:
                    SearchBook();
                    break;

                case 4:
                    IssueBook();
                    break;

                case 5:
                    ReturnBook();
                    break;

                case 6:
                    Console.WriteLine("Thank You!");
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }

        } while (choice != 6);
    }

    static void AddBook()
    {
        Console.Write("Enter Book ID: ");
        int bookId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Book Title: ");
        string title = Console.ReadLine();

        Console.Write("Enter Author Name: ");
        string author = Console.ReadLine();

        Book book = new Book(bookId, title, author);
        books.Add(book);

        Console.WriteLine("Book Added Successfully!");
    }

    static void ViewBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("No Books Available.");
            return;
        }

        Console.WriteLine("\nBook List");

        foreach (Book book in books)
        {
            Console.WriteLine(
                $"ID: {book.BookId} | " +
                $"Title: {book.Title} | " +
                $"Author: {book.Author} | " +
                $"Status: {(book.IsIssued ? "Issued" : "Available")}"
            );
        }
    }

    static void SearchBook()
    {
        Console.Write("Enter Book Title: ");
        string title = Console.ReadLine();

        bool found = false;

        foreach (Book book in books)
        {
            if (book.Title.ToLower() == title.ToLower())
            {
                Console.WriteLine("Book Found");
                Console.WriteLine($"ID: {book.BookId}");
                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Author: {book.Author}");
                Console.WriteLine($"Status: {(book.IsIssued ? "Issued" : "Available")}");

                found = true;
                break;
            }
        }

        if (!found)
        {
            Console.WriteLine("Book Not Found");
        }
    }

    static void IssueBook()
    {
        Console.Write("Enter Book ID to Issue: ");
        int id = Convert.ToInt32(Console.ReadLine());

        bool found = false;

        foreach (Book book in books)
        {
            if (book.BookId == id)
            {
                found = true;

                if (!book.IsIssued)
                {
                    book.IsIssued = true;
                    Console.WriteLine("Book Issued Successfully.");
                }
                else
                {
                    Console.WriteLine("Book Already Issued.");
                }

                break;
            }
        }

        if (!found)
        {
            Console.WriteLine("Book Not Found.");
        }
    }

    static void ReturnBook()
    {
        Console.Write("Enter Book ID to Return: ");
        int id = Convert.ToInt32(Console.ReadLine());

        bool found = false;

        foreach (Book book in books)
        {
            if (book.BookId == id)
            {
                found = true;

                if (book.IsIssued)
                {
                    book.IsIssued = false;
                    Console.WriteLine("Book Returned Successfully.");
                }
                else
                {
                    Console.WriteLine("Book is Already Available.");
                }

                break;
            }
        }

        if (!found)
        {
            Console.WriteLine("Book Not Found.");
        }
    }
}
