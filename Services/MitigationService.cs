using System;
using Microsoft.EntityFrameworkCore;
using RiskManagement.Data;
using RiskManagement.DTOs;
using RiskManagement.Models;
using RiskManagement.Service;

namespace RiskManagement.Services;

public class MitigationService : IMitigationAction
{
    private readonly NewRiskDbContext dbContext;

    public MitigationService(NewRiskDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<MitigationAction?> CreateMitigationActionAsync(Guid riskId, MitigationAction mitigationAction)
    {
        var risk = dbContext.Risks.FirstOrDefault(r => r.Id == riskId);
        
        if(risk == null)
        {
            return null;
        }

        var actionStep = string.IsNullOrWhiteSpace(mitigationAction.ActionStep)
            ? MitigationStrategy(mitigationAction.RiskStatus, mitigationAction.RiskLevel)
            : mitigationAction.ActionStep.Trim();

        
        risk.MitigationPlan = actionStep;
        risk.UpdatedAt = DateTime.UtcNow.ToString("dd MMMM yyyy");
        mitigationAction.RiskId = riskId;
        mitigationAction.ActionStep = actionStep;
        mitigationAction.Status = "Mitigated";
        mitigationAction.DueDate = DateTime.UtcNow.AddDays(7).ToString("dd MMMM yyyy");

        dbContext.Risks.Update(risk);
        await dbContext.MitigationActions.AddAsync(mitigationAction);
        await dbContext.SaveChangesAsync();
        return mitigationAction;
    }

    public async Task<MitigationAction?> GetMitigationActionByIdAsync(Guid riskId, Guid mitigationId)
    {
        var risk = dbContext.Risks.FirstOrDefault(r => r.Id == riskId);

        if(risk == null)
        {
            return null;
        }

        var mitigationAction = dbContext.MitigationActions.FirstOrDefault(m => m.Id == mitigationId);

        if(mitigationAction == null)
        {
            return null;
        }

        return mitigationAction;
    }

    public async Task<List<MitigationAction>> GetMitigationActionsAsync(Guid riskId)
    {
        var risk = dbContext.Risks.FirstOrDefault(r => r.Id == riskId);

        if(risk == null)
        {
            return new List<MitigationAction>();
        }

        return await dbContext.MitigationActions.ToListAsync();
    }

    private string MitigationStrategy(string identified_risk, string risk_level)
    {
        if(identified_risk == "Skill Risk" && risk_level == "HIGH")
        {
            return "Provide training and assign a senior developer";
        }
        else if(identified_risk == "Requirement Risk")
        {
            return "Adopt Agile methodology and hold frequent stakeholder meetings";
        }
        else if(identified_risk == "General Risk")
        {
            return "Perform code reviews and automated testing";
        }
        else if(identified_risk == "Resource Risk")
        {
            return "Increase team size or redistribute workload";
        }
        else
        {
            return "Monitor risk";
        }
    }
}
