using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhatsappSendMessages.Authentication;
using WhatsappSendMessages.Entities.Response;
using WhatsappSendMessages.Services.FlowResponses;

namespace WhatsappSendMessages.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = ApiKeyAuthenticationDefaults.AuthenticationScheme)]
    public class FlowResponsesController(IFlowResponseQueryService queryService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> List([FromQuery] FlowResponseFilter filter, CancellationToken cancellationToken)
        {
            var data = await queryService.ListAsync(filter, cancellationToken);
            return Ok(new Response<PagedResponse<FlowResponseDto>> { Success = true, Data = data });
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> Get(long id, CancellationToken cancellationToken)
        {
            var data = await queryService.GetAsync(id, cancellationToken);
            if (data is null)
                return NotFound(new Response<string> { Success = false, Message = "Respuesta de Flow no encontrada" });

            return Ok(new Response<FlowResponseDto> { Success = true, Data = data });
        }
    }
}
