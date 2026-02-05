using Practical_Lesson__13.Models;
using Practical_Lesson__13.SerializationHelper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

internal class Program
{
    static void Main()
    {
        var fruits = new List<Fruit>
        {
            new Fruit("Apple", "Red"),
            new Fruit("Banana", "Yellow"),
            new Citrus("Lemon", "Yellow", 0.053),
            new Citrus("Orange", "Orange", 0.052),
            new Fruit("Kiwi", "Green")
        };

        // 1) Друкємо жовті фрукти на консоль
        Console.WriteLine("=== Yellow fruits ===");
        foreach (var f in fruits.Where(x => string.Equals(x.Color, "yellow", StringComparison.OrdinalIgnoreCase)))
            f.Print();

        // 2) Сортування за назвою та збереження у файл 
        string sortedFile = "sorted_fruits.txt";
        try
        {
            var sorted = fruits.OrderBy<Fruit, string>(f => f.Name, StringComparer.OrdinalIgnoreCase).ToList();

            using var writer = new StreamWriter(sortedFile);
            foreach (var f in sorted)
                f.Print(writer);

            Console.WriteLine($"\nSorted list saved to: {sortedFile}");
            // Повний шлях до збереженого файлу
            Console.WriteLine($"Sorted file full path: {Path.GetFullPath(sortedFile)}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"[FILE ERROR] No access: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"[FILE ERROR] IO problem: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Unexpected: {ex.Message}");
        }

        // 3) Обробка JSON: серіалізація та десеріалізація
        string jsonPath = "fruits.json";
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            options.Converters.Add(new FruitJsonConverter());

            string json = JsonSerializer.Serialize(fruits, options);
            File.WriteAllText(jsonPath, json);

            var restored = JsonSerializer.Deserialize<List<Fruit>>(json, options) ?? new List<Fruit>();
            Console.WriteLine($"\nJSON restored count = {restored.Count}");
            Console.WriteLine("JSON restored types: " + string.Join(", ", restored.Select(x => x.GetType().Name)));

            Console.WriteLine($"JSON saved to: {jsonPath}");
            // Повний шлях до JSON файлу
            Console.WriteLine($"JSON full path: {Path.GetFullPath(jsonPath)}");
            // Також шлях до поточної робочої директорії
            Console.WriteLine($"Current working directory: {Directory.GetCurrentDirectory()}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"[JSON ERROR] {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] {ex.Message}");
        }
    }
}
