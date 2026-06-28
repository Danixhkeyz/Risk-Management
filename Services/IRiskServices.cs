using System;
using RiskManagement.Models;

namespace RiskManagement.Service;

public interface IRiskServices
{
    Task<List<Risk>> GetRisksAsync();
    Task<Risk?> GetRisksByIdAsync(Guid Id);
    Task<Risk?> CreateRiskAsync(Risk risk);
    Task<Risk?> AnalyzeRiskAsync(Guid id, Risk risk);
}
