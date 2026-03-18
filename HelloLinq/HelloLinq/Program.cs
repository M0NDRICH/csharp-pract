
using System.Text.Json;
using System.Text.Json.Serialization;

#region -- Sample --

var even = true;
var result = GenerateNumbers(10);
if (even)
{
    result = result.Where(n => n % 2 == 0);
}

result = result.Select(n =>  n * 3);

//foreach (var result2 in result)
//{
//    Println(result2);
//}
result = result.OrderByDescending(n => n);
//Println(result.Count());

static IEnumerable<int> GenerateNumbers(int maxValue)
{
    for(var i = 0; i <= maxValue; i++)
    {
        yield return i;
    } 
}
#endregion
#region -- Print Methods --
static void Print<T>(T o)
{
    Console.Write(o);
}

static void Println<T>(T o)
{
    Console.WriteLine(o);
}

static void PrintEach<T>(IEnumerable<T> list, string targetName)
{
    foreach(dynamic? value in list)
    {
        if (value?.GetType() == typeof(CarData))
        {
            var prop = typeof(CarData).GetProperty(targetName);
            Console.WriteLine(prop?.GetValue(value) + " From custom Printeach");
        }
    }
}

static IEnumerable<T> Filter<T>(IEnumerable<T> list, Func<T, bool> f)
{
    foreach (var item in list)
    {
        if (f(item))
        {
            yield return item;
        }
    }
}
#endregion


var fileContent = await File.ReadAllTextAsync("Data.json");
var cars = JsonSerializer.Deserialize<IEnumerable<CarData>>(fileContent);

// Print all cars with at least 4 doors
IEnumerable<CarData>? carsWithAtLeastFourDoors = cars?.Where(car => car.NumberOfDoors >= 4);

var carsresult = Filter(cars!, (n) => n.NumberOfDoors >= 4);

//foreach(var car in carsWithAtLeastFourDoors!)
//{
//    Println($"The car {car.Model} has {car.NumberOfDoors} doors");
//    //string msg = string.Format("hahah {0}, {1}", "boang", 25);
//    //Print(msg);
//}

// Print all Mazda cars with at least 4 doors
//var mazdasWithAtLeastFourdoors = cars?.Where(c => c.Make == "Mazda").Where(c => c.NumberOfDoors >= 4);

//foreach (var car in mazdasWithAtLeastFourdoors!)
//{
//    Println($"The Mazda car {car.Model} has {car.NumberOfDoors} doors");
//}

// Print Make + Model for all Makes that start with "M"
//cars?.Where(car => car.Make!.StartsWith("M"))
//    .Select(car => $"{car.Make} {car.Model}")
//    .ToList()
//    .ForEach(car => Console.WriteLine(car));

//PrintEach(carsresult, "Model");

// Display a list of the 10 most powerful cars (in terms of hp)
cars.OrderByDescending(car => car.HP)
    .Take(10)
    .Select(car => $"{car.Make} {car.Model}")
    .ToList()
    .ForEach(car => Println(car));
class CarData 
{
    [JsonPropertyName("id")]
    public int ID { get; set; }

    [JsonPropertyName("Car_make")]
    public string? Make { get; set; }

    [JsonPropertyName("Car_models")]
    public string? Model { get; set; }

    [JsonPropertyName("Car_year")]
    public int Year { get; set; }

    [JsonPropertyName("number_of_doors")]
    public int NumberOfDoors { get; set; }

    [JsonPropertyName("hp")]
    public int HP { get; set; }
}
