using Coure.Models;

namespace Coure.Services.ILogic
{
    public interface IScoreService
    {
        ScoreResponse CalculateScore(int[] numbers);
    }
}
