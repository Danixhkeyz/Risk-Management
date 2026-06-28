using System;

namespace RiskManagement.Models;

public class Risk
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int TeamSize { get; set; }
    public int TeamExperience { get; set; }
    public string RequirementStability { get; set; } = string.Empty;
    public int Duration {get; set;}
    public string Complexity {get; set;} = string.Empty;
    public int Likelihood { get; set; }
    public int Impact { get; set; }
    public int Severity { get; set; }
    public string Status { get; set; } = "Pending";
    public string RiskLevel {get; set;} = string.Empty;
    public string? MitigationPlan { get; set; }
    public Guid? UserId { get; set; }
    public User? Users { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
    public string UpdatedAt { get; set; } = string.Empty;
    public MitigationAction? MitigationActions { get; set; }
}
