using Microsoft.AspNetCore.Mvc;
using BL;
using BL.Shared;
using static BL.Shared.Enums;
using System.Reflection;
using System.ComponentModel.DataAnnotations;


namespace ActionsApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActionsAppController : ControllerBase
    {
        private readonly ILogger<ActionsAppController> _logger;
       
        public ActionsAppController(ILogger<ActionsAppController> logger)
        {
            _logger = logger;
        }
        [HttpPost("calculate")]
        public async Task<IActionResult> Calculate([FromBody] ActionsRequest request)
        {
           
            try
            {
                var error = ActionValidator.Validate(request);
                if (error != null)
                    return BadRequest(new { error });

                var action = await ActionFactoryService.GetAction(request.ActionType);
                var responce = action.Execute(request.FirstField, request.SecondField);
                if (responce == null)
                {
                    return NotFound("Result is null.");
                }
                else
                {
                    return Ok(new { result = responce });
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while calculating.");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("actions")]
        public async Task<IActionResult> GetActions()
        {
            var list = Enum.GetValues(typeof(ActionType))
          .Cast<ActionType>()
          .Select(x => new {
              value = x.ToString(),
              text = x.GetType()
                      .GetMember(x.ToString())
                      .First()
                      .GetCustomAttribute<DisplayAttribute>()?.Name ?? x.ToString()
          });

            return Ok(list);
        }
    }
}
