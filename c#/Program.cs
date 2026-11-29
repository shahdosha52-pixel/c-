
// 1
int pages = 464;
if (pages > 300)
    Console.WriteLine("Long Book");
else
    Console.WriteLine("Short Book");

// 2
bool isAvailable = true;
if (pages > 300 && isAvailable)
    Console.WriteLine("You can borrow this book");

// 3
string title = "Refactoring";
switch (title)
{
    case "Clean Code":
        Console.WriteLine("Great choice!");
        break;
    case "Refactoring":
        Console.WriteLine("Nice pick!");
        break;
    default:
        Console.WriteLine("Never heard of it");
        break;
}

// 4
string sizeLabel = pages > 300 ? "Long Book" : "Short Book";
Console.WriteLine(sizeLabel);

// 5
string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
for (int i = 0; i < books.Length; i++)
{
    Console.WriteLine((i + 1) + ". " + books[i]);
}

// 6
int index = 0;
while (index < books.Length)
{
    Console.WriteLine(books[index]);
    index++;
}

// 7
int count = 0;
do
{
    Console.WriteLine("Checking book...");
    count++;
} while (count < 3);

// 8
foreach (string book in books)
{
    Console.WriteLine(book);
}

// 9
foreach (string book in books)
{
    if (book == "Refactoring")
        break;

    Console.WriteLine(book);
}

// 10
foreach (string book in books)
{
    if (book == "The Pragmatic Programmer")
        continue;

    Console.WriteLine(book);
}

// 11
PrintFirstBook();

void PrintFirstBook()
{
    if (books.Length == 0)
        return;

    Console.WriteLine(books[0]);
}