using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventAndDelegate
{
    internal class Player
    {
        public int Points { get; set; }

        public event Action? AchievementUnlock;

        public async Task addPoints(int points)
        {
            Points += points;

            if (Points >= 100)
            {
                Console.WriteLine("Congrats of getting 100points!");
            }

            await Task.Delay(1000);


        }
    }
}
