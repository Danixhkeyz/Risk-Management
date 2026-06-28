using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.DTOs;
using RiskManagement.Models;
using RiskManagement.Service;

namespace RiskManagement.Controllers
{
    [Route("api/risk/{riskId:guid}/mitigation-action")]
    [ApiController]
    public class MitigationActionController : ControllerBase
    {
        private readonly IMitigationAction mitigationAction;

        public MitigationActionController(IMitigationAction mitigationAction)
        {
            this.mitigationAction = mitigationAction;
        }

        [HttpGet]
        public async Task<IActionResult> GetMitigationActions(Guid riskId)
        {
            var mitigationDomainModels = await mitigationAction.GetMitigationActionsAsync(riskId);

            if(mitigationDomainModels == null || !mitigationDomainModels.Any())
            {
                return NotFound();
            }

            var mitigationDtos = mitigationDomainModels.Select(m => new MitigationActionDto()
            {
                Id = m.Id,
                RiskId = m.RiskId,
                RiskLevel = m.RiskLevel,
                RiskStatus = m.RiskStatus,
                ActionStep = m.ActionStep,
                Status = m.Status,
                DueDate = m.DueDate
            }).ToList();
            
            return Ok(mitigationDtos);
        }


        [HttpGet("{mitigationId:guid}")]
        public async Task<IActionResult> GetMitigationAction(Guid riskId, Guid mitigationId)
        {
            var mitigationDomainModel = await mitigationAction.GetMitigationActionByIdAsync(riskId, mitigationId);

            if(mitigationDomainModel == null)
            {
                return NotFound();
            }

            var mitigationDto = new MitigationActionDto()
            {
                Id = mitigationDomainModel.Id,
                RiskId = mitigationDomainModel.RiskId,
                RiskLevel = mitigationDomainModel.RiskLevel,
                RiskStatus = mitigationDomainModel.RiskStatus,
                ActionStep = mitigationDomainModel.ActionStep,
                Status = mitigationDomainModel.Status,
                DueDate = mitigationDomainModel.DueDate
            };
            
            return Ok(mitigationDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMitigationAction(Guid riskId, [FromBody] CreateMitigationActionDto createMitigation)
        {
            var mitigationRequest = new MitigationAction()
            {
                RiskLevel = createMitigation.RiskLevel,
                RiskStatus = createMitigation.RiskStatus,
            };

            var mitigationDomainModel = await mitigationAction.CreateMitigationActionAsync(riskId, mitigationRequest);

            if(mitigationDomainModel == null)
            {
                return NotFound();
            }

            var mitigationDto = new MitigationActionDto()
            {
                Id = mitigationDomainModel.Id,
                RiskId = mitigationDomainModel.RiskId,
                RiskLevel = mitigationDomainModel.RiskLevel,
                RiskStatus = mitigationDomainModel.RiskStatus,
            };
            
            return Ok(mitigationDto);
        }
        
    }
}
