using HexagonalSample.Application.Cqrs.Commands.AppUsers;
using HexagonalSample.Application.Cqrs.Queries.AppUsers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppUserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AppUserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAppUserQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _mediator.Send(new GetAppUserByIdQuery(id));

            if (result == null)
                return NotFound("Kullanıcı bulunamadı.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAppUserCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id = result.EntityId }, result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateAppUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new RemoveAppUserCommand(id);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
