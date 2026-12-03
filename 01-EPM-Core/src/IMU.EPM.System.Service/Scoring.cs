using System;

namespace IMU.EPM.System.Service
{
  public static class Scoring
  {
    public static decimal CalculateScore(decimal score, decimal kpaWeighting, decimal kpiWeighting)
    {
      decimal weightedScore = score * (kpiWeighting / 100) * (kpaWeighting /100);
      return decimal.Round(weightedScore,2, MidpointRounding.AwayFromZero);
    }
        
  }
}
