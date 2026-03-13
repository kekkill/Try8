using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using Api.Application.Interfaces;
using Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/processes")]
    [Authorize]
    public class ProcessesController : ControllerBase
    {
        private readonly IProcessService _processService;

        public ProcessesController(IProcessService processService)
        {
            _processService = processService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProcessResponse>>> GetMyProcesses()
        {
            int userId = GetUserId();
            List<ProcessResponse> processes = await _processService.GetMyProcesses(userId);
            return Ok(processes);
        }

        [HttpPost]
        public async Task<ActionResult<ProcessResponse>> Create(CreateProcessRequest request)
        {
            int userId = GetUserId();
            ProcessResponse created = await _processService.Create(userId, request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProcessResponse>> GetById(int id)
        {
            int userId = GetUserId();
            ProcessResponse process = await _processService.GetById(userId, id);
            return Ok(process);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, UpdateProcessRequest request)
        {
            int userId = GetUserId();
            await _processService.Update(userId, id, request);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            int userId = GetUserId();
            await _processService.Delete(userId, id);
            return NoContent();
        }

        private int GetUserId()
        {
            string? sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrWhiteSpace(sub))
            {
                throw new UnauthorizedAccessException();
            }

            int userId;
            bool parsed = int.TryParse(sub, out userId);

            if (!parsed)
            {
                throw new UnauthorizedAccessException();
            }

            return userId;
        }
    }
}