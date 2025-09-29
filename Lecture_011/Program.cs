// Indexing concept in C# built-in types 

/*
int[] myNumbers = {1,2,3,4,5};
string myName = "Mustafa";
int id = 100;


System.Console.WriteLine(myNumbers[3]);
System.Console.WriteLine(myName[3]);
System.Console.WriteLine(id[9]);
*/

// Indexer for defined types [one-dimensional]

/*
using Lecture_011;

IP ip = new ("127.0.0.1");

System.Console.WriteLine(ip.Address);
System.Console.WriteLine(ip[0]);

ip[1] = 10;
System.Console.WriteLine(ip.Address);

ip[2] = 40;
System.Console.WriteLine(ip.Address);
*/

// Indexer for defined types [multi-dimensional]

/*
using Lecture_011;

Sudoku sudoku = new(new int[,] 
{
    {1,2,3,4,5,6,7,8,9},
    {1,2,3,4,5,6,7,8,9},
    {1,2,3,4,5,6,7,8,9},
    {1,2,3,4,5,6,7,8,9},
    {1,2,3,4,5,6,7,8,9},
    {1,2,3,4,5,6,7,8,9},
    {1,2,3,4,5,6,7,8,9},
    {1,2,3,4,5,6,7,8,9},
    {1,2,3,4,5,6,7,8,9}
});

sudoku[0,7] = 5;
System.Console.WriteLine(sudoku[0,7]);
*/

// Library system indexers

/*
using Lecture_011;

var books = new Book [4]
{
    new Book 
    {
        BookTitle = "48 Power Laws",
        BookAuthor = "Robert Green",
        BookCategory = "Psychology",
        BookReleaseYear = 2010
    },
    new Book 
    {
        BookTitle = "33 Strategy of wars",
        BookAuthor = "Robert Green",
        BookCategory = "Psychology",
        BookReleaseYear = 2012
    },
    new Book 
    {
        BookTitle = "Ego is the enemy",
        BookAuthor = "Ryan Holiday",
        BookCategory = "Psychology",
        BookReleaseYear = 2016
    },
    new Book 
    {
        BookTitle = "The mastery",
        BookAuthor = "Robert Green",
        BookCategory = "Psychology",
        BookReleaseYear = 2015
    }
};

var Library = new Library(books);

System.Console.WriteLine(Library["Ego is the enemy"].BookAuthor);
*/

