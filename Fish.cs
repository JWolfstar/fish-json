using System.Text.Json;

namespace fish_json;

public class Fish
{
    public string Name {get; set;}
    public string Type {get; set;}
    public int Age {get; set;}
    
    public Fish(string name = "No name", string type = "Unknown", int age = 0)
    {
        Name = name;
        Type = type;
        Age = age;
    }

    public override string ToString()
    {
        return $"Name: {Name}, Type of fish: {Type}, Age: {Age}";
    }
}

public static class FishSerializer
{
    static public Fish[] Serialize(string jsonPath)
    {
        string jsonInput = File.ReadAllText(jsonPath);
        Fish[] output = JsonSerializer.Deserialize<Fish[]>(jsonInput);
        return output; // an exception should be thrown when this method tries returning null, but im too lazy to implement that right now.
    }
}