namespace Coure.Models
{
    public class ScoreRequest
    {
        public int[] Numbers { get; set; } = Array.Empty<int>();
    }

    public class ScoreResponse
    {
        public int[] Input { get; set; } = Array.Empty<int>();
        public int TotalScore { get; set; }
        //public ScoreBreakdown Breakdown { get; set; } = new();
    }

    //public class ScoreBreakdown
    //{
    //    public int EvenCount { get; set; }
    //    public int OddCount { get; set; }
    //    public int EightCount { get; set; }
    //    public int PointsFromEvens { get; set; }
    //    public int PointsFromOdds { get; set; }
    //    public int PointsFromEights { get; set; }
    //}
}
