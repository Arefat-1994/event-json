using System.Text.Json;
using System.Text.Json.Serialization;

public class Person
{
    // Use properties instead of fields
    public string Name { get; set; }
    public int Age { get; set; }

    // System.Text.Json requires a parameterless constructor for deserialization 
    // OR a constructor with parameters that match property names (case-insensitive)
    [JsonConstructor]
    public Person(string name, int age)
    {
        this.Name = name;
        this.Age = age;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var people = new List<Person>
        {
            new Person("Arefat", 40),
            new Person("Abdulmenan", 95)
        };

        // Added WriteIndented for readability during debugging
        var options = new JsonSerializerOptions { WriteIndented = true };

        string serialPeople = JsonSerializer.Serialize(people, options);
        File.WriteAllText("people.json", serialPeople);

        string readPeople = File.ReadAllText("people.json");
        var deserialPeople = JsonSerializer.Deserialize<List<Person>>(readPeople);

        if (deserialPeople != null)
        {
            foreach (var p in deserialPeople)
            {
                Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
            }
        }
    }
}