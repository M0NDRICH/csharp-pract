// See https://aka.ms/new-console-template for more information

using EventAndDelegate;
using System.Runtime.CompilerServices;

class Program 
{
    static  async Task Main(string[] args)
    {
        Player player = new Player();
        ExampleClass ex = new ExampleClass();

        Alarm alarm = new Alarm();
        //alarm.AlarmTriggered += PlaySound;
        //alarm.AlarmTriggered += SendNotification;
        //await PlaySound();
        //alarm.ActionTriggered = SendNotification;
        //alarm.ActionTriggered = PlayAnotherSound;
        //alarm.TriggerAlarm();
        //alarm.TriggerAction();

        //var lines = File.ReadAllLines("TextFile1.txt");
        //foreach(var line in lines)
        //{
        //    Console.WriteLine(line);
        //}

        //File.ReadAllLinesAsync("TextFile1.txt")
        //    .ContinueWith(t =>
        //    {
        //        // Task will be completed
        //        foreach(var line in t.Result)
        //        {
        //            Console.WriteLine(line);
        //        }
        //    });

        async Task ReadFile()
        {
            var lines = await File.ReadAllLinesAsync("TextFile1.txt");
            foreach(var line in lines)
            {
                Console.WriteLine(line);
            }
        }

        await ReadFile();

        //Print("I'm here now");
        var networkResult = await GetDataFromNetworkAsync();
        var result = await getDataFromNetworkViaLambda();
        Print("Result from the Getdata lambda: " + result);
    }

    static async Task<int> GetDataFromNetworkAsync()
    {
        // Simulate a network call
        await Task.Delay(150);
        var result = 42;

        return result;
    }

    static Func<Task<int>> getDataFromNetworkViaLambda = async () =>
    {
        // Simulate a network call
        await Task.Delay(150);
        var result = 42;

        return result;
    };

    public static async Task PlaySound()
    {
        await Task.Delay(5000);
        Console.WriteLine("Playing alarm sound!");
    }
    public static void SendNotification()
    {
        Console.WriteLine("Sending notification to user!");
    }
    public static void PlayAnotherSound()
    {
        Console.WriteLine("Playing another alarm sound!");
    }

    static void Print<T>(T o)
    {
        Console.WriteLine(o);
    }
}
