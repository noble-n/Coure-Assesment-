using Coure.Models;
using Coure.Services.ILogic;

namespace Coure.Services.Logic
{
    public class ScoreService : IScoreService
    {
        private const int PointsPerEven = 1;
        private const int PointsPerOdd = 3;
        private const int PointsPerEight = 5;

        public ScoreResponse CalculateScore(int[] numbers)
        {
            int evenCount = 0;
            int oddCount = 0;
            int eightCount = 0;

            foreach (var number in numbers)
            {
                if (number == 8)
                {
                    eightCount++;  
                }

                if (number % 2 == 0)
                {
                    evenCount++; 
                }
                else
                {
                    oddCount++;
                }
            }

            int pointsFromEvens = evenCount * PointsPerEven;
            int pointsFromOdds = oddCount * PointsPerOdd;
            int pointsFromEights = eightCount * PointsPerEight;

            return new ScoreResponse
            {
                Input = numbers,
                TotalScore = pointsFromEvens + pointsFromOdds + pointsFromEights,
               
            };
        }
    }
}
