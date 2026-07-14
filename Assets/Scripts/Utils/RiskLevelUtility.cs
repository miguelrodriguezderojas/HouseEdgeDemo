using UnityEngine;

public static class RiskLevelUtility
{
    public static string GetRiskLevelText(int riskLevel)
    {
        string riskText = "Balanced";

        switch (riskLevel)
        {
            case -3:
                riskText = "Very Safe";
                break;
            case -2:
                riskText = "Safe";
                break;
            case -1:
                riskText = "Cautious";
                break;
            case 1:
                riskText = "Adventurous";
                break;
            case 2:
                riskText = "Aggressive";
                break;
            case 3:
                riskText = "Very Aggressive";
                break;
        }

        return riskText;
    }
}
