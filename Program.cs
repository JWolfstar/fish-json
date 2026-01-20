namespace fish_json;

class Program
{
    static void Main(string[] args)
    {
        Fish[] fishArray = FishSerializer.Serialize("fish.json");

        foreach (Fish fish in fishArray)
        {
            Console.WriteLine(fish.ToString());
        }
    }
}
