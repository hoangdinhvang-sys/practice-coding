using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Player
    {
        public delegate void AchievementUnlockHandler(int points);
        public event AchievementUnlockHandler? OnAchievementUnlock;

        public async Task AddPoints(int points)
        {
            Console.WriteLine($"Your point is: {points}");
            if(points > 100)
            {
                OnAchievementUnlock?.Invoke(points);
            }
        }
    }
}
