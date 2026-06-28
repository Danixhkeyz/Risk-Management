using System;
using Microsoft.EntityFrameworkCore;
using RiskManagement.Data;
using RiskManagement.Models;

namespace RiskManagement.Service;

public class RiskService : IRiskServices
{
    private readonly NewRiskDbContext dbContext;

    public RiskService(NewRiskDbContext dbContext)
    {
        this.dbContext = dbContext;
    }


    public async Task<List<Risk>> GetRisksAsync()
    {
       return await dbContext.Risks.ToListAsync();
    }

    public async Task<Risk?> GetRisksByIdAsync(Guid Id)
    {
        var risk = await dbContext.Risks.FirstOrDefaultAsync(x => x.Id == Id);

        if(risk == null)
        {
            return null;
        }

        return risk;
    }

    public async Task<Risk?> CreateRiskAsync(Risk risk)
    {
        await dbContext.Risks.AddAsync(risk);
        await dbContext.SaveChangesAsync();
        return risk;
    }

    public async Task<Risk?> AnalyzeRiskAsync(Guid id, Risk risk)
    {
        /* Find the request */
        var request = await dbContext.Risks.FirstOrDefaultAsync(item => item.Id == id);

        /* Check if the risk is in the database */
        if(request == null)
        {
            return null;
        }

        /* Input into the Risk model */
        if(risk.Likelihood == 0 || risk.Impact == 0 || risk.TeamSize == 0 || risk.TeamExperience == 0)
        {
            return null;
        }

        var duration = risk.Duration;
        var complexity = risk.Complexity;
        var likelihood = risk.Likelihood;
        var impact = risk.Impact;
        var teamsize = risk.TeamSize;
        var teamExperience = risk.TeamExperience;
        var requirementStability = risk.RequirementStability;

        
        var requiredTeamSize = RequiredTeamSize(duration, complexity);
      
      //Integrating Risk Socre Calculation
        var risklevel = RiskScoreCalculation(likelihood, impact);

        //Analysing the risk
        var identifyRisk = RiskAnalysis(teamExperience, requirementStability, requiredTeamSize, teamsize);
        
        /* Map into Risk model to the database */
        request.TeamSize = teamsize;
        request.TeamExperience = teamExperience;
        request.RequirementStability = requirementStability;
        request.Duration = duration;
        request.Complexity = complexity;
        request.Likelihood = likelihood;
        request.Impact = impact;
        request.Severity = risklevel.Score;
        request.RiskLevel = string.IsNullOrWhiteSpace(request.RiskLevel) ? risklevel.Level : request.RiskLevel;
        request.Status = identifyRisk;
        request.UpdatedAt = DateTime.UtcNow.ToString("dd/MMMM/yyyy");

        await dbContext.SaveChangesAsync();

       return request;

    }

    private (int Score, string Level) RiskScoreCalculation(int likelihood, int impact)
    {
        int risk_score = likelihood * impact;
        
        if (risk_score <= 5)
        {
          return (risk_score, "LOW");
        }
        else if(risk_score <= 15)
        {
           return (risk_score, "MEDIUM");
        }
        else
        {
           return (risk_score, "HIGH");
        }
    }

    private string RiskAnalysis(int team_experence, string requirement_stability, int required_team_size, int team_size)
    {
        //Identify Risk
        if(team_experence < 3)
        {
            return "Skill Risk";
        }
        else if (requirement_stability == "unstable")
        {
            return "Requirement Risk";
        }
        else if (team_size < required_team_size)
        {
            return "Resource Risk";
        }
        else
        {
            return "General Risk";
        }
    }

    private int RequiredTeamSize(int duration, string complexity)
    {
        int base_size = complexity?.ToUpper() switch
        {
            "low" => 2,
            "medium" => 4,
            "high" => 6,
            _ => 3
        };

        if(duration < 3)
        {
            base_size += 2;
        }
        else if(duration > 12){
            base_size -= 1;
        }

        return Math.Max(base_size, 1);
    }

}
