using System;

namespace RiskManagement.DTOs;

public class CreateMitigationActionDto
{
    public Guid Id { get; set; }
    public Guid RiskId { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public string RiskStatus { get; set; } = string.Empty;
    public string ActionStep { get; set; } = string.Empty;
}
