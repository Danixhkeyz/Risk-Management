using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiskManagement.Data;
using RiskManagement.DTOs;
using RiskManagement.Models;
using RiskManagement.Service;

namespace RiskManagement.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RiskController : ControllerBase
    {
        private readonly IRiskServices riskServices;
        private readonly NewRiskDbContext dbContext;

        public RiskController(IRiskServices riskServices, NewRiskDbContext dbContext)
        {
            this.riskServices = riskServices;
            this.dbContext = dbContext;
        }

        [Authorize(Roles = "Developer")]
        [HttpGet]
        public async Task<IActionResult> GetAllRisk()
        {
            var riskDomainModel = await riskServices.GetRisksAsync();

            var riskDtos = riskDomainModel.Select(MapRisk);

            return Ok(riskDtos);
        }

        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetRiskById(Guid Id)
        {
            var risk = await riskServices.GetRisksByIdAsync(Id);

            if(risk is null)
            {
                return NotFound();
            }

            var riskDto = MapRisk(risk);

            return Ok(riskDto);
        }

        /* Create Risk */
        [HttpPost]
        public async Task<IActionResult> CreateRisk([FromBody] CreateRiskDto createRisk)
        {
            if(createRisk is null)
            {
                return BadRequest(); /* Check if create risk is empty */
            }

            var sent_request = new Risk()
            {
                Title = createRisk.Title,
                Description = createRisk.Description,
                Category = createRisk.Category,
                CreatedAt = DateTime.UtcNow.ToString("dd/MMMM/yyyy"),
                UpdatedAt = DateTime.UtcNow.ToString("dd/MMMM/yyyy")
            };

            var createRiskDomainModel = await riskServices.CreateRiskAsync(sent_request);

            if(createRiskDomainModel == null)
            {
                return BadRequest();
            }

            var createRiskDto = MapRisk(createRiskDomainModel);

            return CreatedAtAction(nameof(GetRiskById), new {id = createRiskDto.Id}, createRiskDto);

        }

        /* Analyze Risk */
        [HttpPut("{riskId:guid}/analyze")]
        public async Task<IActionResult> AnalyzeRisk(Guid riskId, [FromBody] AnalyzeRiskDto analyzeRisk)
        {
            if (analyzeRisk.Likelihood < 1 || analyzeRisk.Impact < 1)
            {
                return BadRequest("Likelihood and impact must be greater than 0.");
            }

            var sent_request = new Risk
            {
                Duration = analyzeRisk.Duration,
                Complexity = analyzeRisk.Complexity,
                Likelihood = analyzeRisk.Likelihood,
                Impact = analyzeRisk.Impact,
                TeamSize = analyzeRisk.TeamSize,
                TeamExperience = analyzeRisk.TeamExperience,
                RequirementStability = analyzeRisk.RequirementStability
            };

            var analyzeRiskDomainModel = await riskServices.AnalyzeRiskAsync(riskId, sent_request);

            if(analyzeRiskDomainModel is null)
            {
                return NotFound();
            }

            var analyzeRiskDto = MapRisk(analyzeRiskDomainModel);

            return Ok(analyzeRiskDto);
        }

        private static RiskDto MapRisk(Risk risk)
        {
            return new RiskDto()
            {
                Id = risk.Id,
                Title = risk.Title,
                Description = risk.Description,
                Category = risk.Category,
                TeamSize = risk.TeamSize,
                TeamExperience = risk.TeamExperience,
                RequirementStability = risk.RequirementStability,
                Duration = risk.Duration,
                Complexity = risk.Complexity,
                Likelihood = risk.Likelihood,
                Impact = risk.Impact,
                Severity = risk.Severity,
                Status = risk.Status,
                RiskLevel = risk.RiskLevel,
                MitigationPlan = risk.MitigationPlan,
                CreatedAt = risk.CreatedAt,
                UpdatedAt = risk.UpdatedAt,
                Users = risk.Users,
                MitigationActions = risk.MitigationActions
            };
        }

    }

}

