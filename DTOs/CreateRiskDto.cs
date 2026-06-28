using System;

namespace RiskManagement;

public class CreateRiskDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? MitigationPlan { get; set; }
}
