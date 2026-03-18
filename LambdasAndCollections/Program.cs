// See https://aka.ms/new-console-template for more information

#region -- Sample Class --
record Hero(string FirstName,string LastName, string HeroName, bool CanFly)
{
    public void print()
    {
        Console.WriteLine($"FirstName: {FirstName}, LastName: {LastName}");
    }
}
#endregion

class Program
{
    static void Main(string[] args)
    {
        var heroes = new List<Hero>()
        {
            new("Wade", "Wilson", "Deadpool", false),
            new Hero(string.Empty, string.Empty, "Homelander", true),
            new ("Bruce", "Wayne", "Batman", false),
            new Hero(string.Empty, string.Empty, "Stormfront", true)
        };

        var result = Filter(heroes, h => h.CanFly);
        var result2 = Filter(heroes, h => string.IsNullOrEmpty(h.LastName));
        var heroesWhoCanFly = string.Join(", ", result);
        Console.WriteLine(heroesWhoCanFly);

        Filter(new[] { "Homelander", "The Deep", "Stormfront" }, hn => hn.StartsWith("H"));
        Filter(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, n => n % 2 == 0);
        //List<Hero> FilterheroesWhoCanFly(List<Hero> heroes)
        //{
        //    var resultList = new List<Hero>();

        //    foreach (var hero in heroes)
        //    {
        //        if (hero.CanFly)
        //        {
        //            resultList.Add(hero);
        //        }
        //    }
        //    return resultList;
        //}

        //Linq: Where
        IEnumerable<T> Filter<T>(IEnumerable<T> items, Func<T, bool> f)
        {
            foreach (var item in items)
            {
                if (f(item))
                {
                    yield return item;
                }
            }

        }
    }
        //delegate bool Filter<T>(T h);
}
