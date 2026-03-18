

using System.Diagnostics;
var watch = Stopwatch.StartNew();
CountToNearlyInfinity(); // <<<< Method to benchmark
watch.Stop();
Console.WriteLine(watch.Elapsed);

MeasureTime(() => CountToNearlyInfinity());

Action<string> print = n => Console.WriteLine(n);
print($"The result is {MeasureTimeFunc(() => CalculateSomeResult())}");


static void MeasureTime(Action a)
{
    var watch = Stopwatch.StartNew();
    a?.Invoke();
    watch.Stop();
    Console.WriteLine(watch.Elapsed);
}

static int MeasureTimeFunc(Func<int> a)
{
    var watch = Stopwatch.StartNew();
    var result = a();
    watch.Stop();
    Console.WriteLine(watch.Elapsed);
    return result;
}
static void CountToNearlyInfinity()
{
    for (var i = 0; i < 1000000000; i++) ;
}

static int CalculateSomeResult()
{
    // Simulate some interesting calculation
    for (var i = 0; i < 100000000; i++) ;

    //Return the result
    return 42;
}

#region -- Closure's Example --
//Closures

Func<int, int> calculator = CreateCalculator();
Console.WriteLine(calculator(2));
int CalculateSomething(int n)
{
    var factor = 2;
    return factor * CalculateSomething(n - 1);
}

// This is an example of Factory Pattern
Func<int, int> CreateCalculator()
{
    var factor = 42;
    return n => n * factor; //returns a delegate
}

BestFriends CreateCalculatorInternal()
{
    return new BestFriends { factor = 42 };
}

class BestFriends
{
    public int factor;
    public int Calculator(int n) => n * factor;
}

#endregion