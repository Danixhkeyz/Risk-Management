using System;

namespace RiskManagement.Models;

public class MitigationAction
{
    public Guid Id { get; set; }
    public Guid RiskId { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public string RiskStatus { get; set; } = string.Empty;
    public string ActionStep { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string DueDate { get; set; } = string.Empty;
}