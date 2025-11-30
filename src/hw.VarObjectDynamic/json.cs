using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Text.Json;

#nullable enable

public class PublishingHouse
{
    [JsonPropertyName("Id")]
    public int Id { get; set; }

    [JsonPropertyName("Name")]
    public string? Name { get; set; }

    [JsonPropertyName("Adress")]
    public string? Address { get; set; }

    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, Address: {Address}";
    }
}

public class Book
{
    [JsonPropertyName("PublishingHouseId")]
    public int PublishingHouseId { get; set; }

    [JsonPropertyName("Title")]
    public string? Title { get; set; }

    [JsonPropertyName("PublishingHouse")]
    public PublishingHouse? PublishingHouse { get; set; }

    public override string ToString()
    {
        return $"Title: {Title}, PublishingHouseId: {PublishingHouseId}";
    }
}


class Program
{
    static void Main()
    {
        // JSON вміст
        string json = @"[
  {
    ""PublishingHouseId"": 2,
    ""Title"": ""Підручник. Алгебра 8"",
    ""PublishingHouse"": {
      ""Id"": 2,
      ""Name"": ""ГІМНАЗІЯ"",
      ""Adress"": ""Адреса 2""
    }
  },
  {
    ""PublishingHouseId"": 1,
    ""Title"": ""Щоденник нейрохірурга"",
    ""PublishingHouse"": {
      ""Id"": 1,
      ""Name"": ""Видавництво старого лева"",
      ""Adress"": ""Адреса 1""
    }
  },
  {
    ""PublishingHouseId"": 2,
    ""Title"": ""Посібник. Алгебра 9"",
    ""PublishingHouse"": {
      ""Id"": 2,
      ""Name"": ""ГІМНАЗІЯ"",
      ""Adress"": ""Адреса 2""
    }
  }
]";


        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        List<Book>? books = JsonSerializer.Deserialize<List<Book>>(json, options);

        if (books == null)
        {
            Console.WriteLine("Помилка при десеріалізації JSON!");
            return;
        }

        Console.WriteLine(" Десеріалізовані дані\n");
        
        foreach (var book in books)
        {
            Console.WriteLine($"📚 Книга: {book.Title}");
            Console.WriteLine($"   Видавництво ID: {book.PublishingHouseId}");
            
            if (book.PublishingHouse != null)
            {
                Console.WriteLine($"   Деталі видавництва:");
                Console.WriteLine($"     - ID: {book.PublishingHouse.Id}");
                Console.WriteLine($"     - Назва: {book.PublishingHouse.Name}");
                Console.WriteLine($"     - Адреса: {book.PublishingHouse.Address}");
            }
            
            Console.WriteLine();
        }
    }
}