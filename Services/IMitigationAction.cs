using System;
using RiskManagement.DTOs;
using RiskManagement.Models;

namespace RiskManagement.Service;

public interface IMitigationAction
{
    Task<List<MitigationAction>> GetMitigationActionsAsync(Guid riskId);
    Task<MitigationAction?> GetMitigationActionByIdAsync(Guid riskId, Guid mitigationId);
    Task<MitigationAction?> CreateMitigationActionAsync(Guid riskId, MitigationAction mitigationActionDto);
}
