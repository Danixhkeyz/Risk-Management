using System;

namespace RiskManagement.DTOs;

public class AnalyzeRiskDto
{
    public int TeamSize { get; set; }
    public int TeamExperience { get; set; }
    public string RequirementStability { get; set; } = string.Empty;
    public int Duration {get; set;}
    public string Complexity {get; set;} = string.Empty;
    public int Likelihood { get; set; }
    public int Impact { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
}
