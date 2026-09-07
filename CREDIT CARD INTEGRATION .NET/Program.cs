using System;
using System.IO;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        string filePath = "sample.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Error: File '{filePath}' not found.");
            return;
        }

        try
        {
            // 1. Read the raw text from the file
            string xmlContent = File.ReadAllText(filePath);

            // 2. Parse the string into an XDocument
            XDocument xmlDoc = XDocument.Parse(xmlContent);

            Console.WriteLine("--- Successfully Loaded XML ---\n");

            // 3. Query and process the XML elements using LINQ
            var books = xmlDoc.Descendants("Book");

            foreach (var book in books)
            {
                string id = book.Attribute("id")?.Value ?? "N/A";
                string title = book.Element("Title")?.Value ?? "Unknown";
                string author = book.Element("Author")?.Value ?? "Unknown";
                string price = book.Element("Price")?.Value ?? "0.00";

                Console.WriteLine($"Book ID: {id}");
                Console.WriteLine($"  Title:  {title}");
                Console.WriteLine($"  Author: {author}");
                Console.WriteLine($"  Price:  ${price}\n");
            }
        }
        catch (System.Xml.XmlException ex)
        {
            Console.WriteLine($"XML Parsing Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
        }
    }
}