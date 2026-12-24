//LINQ (Language Integrated Query)
// NOTE: IEnumerable<T> is an interface that allows you to do 
//       sequential iteraton over a collection of a specific type T
using System.Linq; 
using System.Xml.Linq; 


class Program
{
    
    public static void Main(string[] args)
    {
        
        // creating/specifying the data source:
        int[] scores = [97, 92, 81, 60];
        
        // defining the query expression 
        IEnumerable<int> scoreQuery =
            from score in scores
            where score > 80
            select score; 
        
        
        // executing the query:
        foreach (var i in scoreQuery)
        {
            Console.Write(i + " "); 
        }
        // output: 97 92 81 



        int[] numbers = [0, 1, 2, 3, 4, 5, 6];

        var numQuery = 
            from num in numbers 
            where (num % 2) == 0
            select num;

        foreach (int num in numQuery)
        {
            Console.WriteLine(num + " "); 
        }
        
        
        // types:
        
        // creating a data source from an XML document.
        // import this --> using System.Xml.Linq; 
        XElement db = XElement.Load("data/sample-5mb.xml");
        
        // querying for data in that XML element object. 
        // IQueryable personQuery =
        //     from pers in db
        //     where pers.city == "Springfield"
        //     select pers; 
        
        
        
        // the other way to do LINQ:
        int[] numbersArray = { 10, 15, 20, 25, 30 };
        
        // filter the even numbers using LINQ: 
        var evenNumbers = numbersArray.Where(n => n % 2 == 0); 
        
        // enumerate and displaying the results:
        Console.WriteLine(string.Join(" ", evenNumbers)); 
        
        // Where() selects elements for which n % 2 == 0 returns true. 
        //string.Join() enumerates the filtered sequence and combines the mactching elements into a string. 
        
        
        
        // GROUPING, SORTING, AND TRANFORMING DATA:

        string[] words =
        {
            "pear", "kiwi", "fig", "apple", "plum", "grape"
        };
        
        // grouping words by their length, sort groups and format results: 
        var summary = words
            .GroupBy(word => word.Length)
            .OrderBy(group => group.Key)
            .Select(group => $"{group.Key} letters: " +
                             string.Join(", ", group)); 
        
        // GroupBy() groups words using their length as the key
        // OrderBy() sorts the groups by their keys in ascending order. 
        // Select() transforms each group into a formatted string
        // words within each group retain their original source order in LINQ to objects. 
  
        // enumerate and display the results:
        foreach (string line in summary)
        {
            Console.WriteLine(line); 
        }


    }
}