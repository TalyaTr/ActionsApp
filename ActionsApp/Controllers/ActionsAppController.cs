using Microsoft.AspNetCore.Mvc;
using BL;
using BL.Shared;
using static BL.Shared.Enums;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;


namespace ActionsApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActionsAppController : ControllerBase
    {
        private readonly ILogger<ActionsAppController> _logger;
        private readonly ActionsDBContext _actionsDBContext;

        public ActionsAppController(ILogger<ActionsAppController> logger, ActionsDBContext actionsDBContext)
        {
            _logger = logger;
            _actionsDBContext = actionsDBContext;   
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
                var result = action.Execute(request.FirstField, request.SecondField);

                if (result == null)
                {
                    return NotFound("Result is null.");
                }
                else
                {
                    int actionType = (int)Enum.Parse(typeof(ActionType), request.ActionType);
                    var log = new ActionLog
                    {
                        ActionType = actionType,
                        Result = result.ToString(),
                        CreatedAt = DateTime.Now
                    };

                    _actionsDBContext.ActionLogs.Add(log);
                    await _actionsDBContext.SaveChangesAsync();

                    var lastActions = await _actionsDBContext.ActionLogs
                        .Where(x => x.ActionType == actionType)
                        .OrderByDescending(x => x.CreatedAt)
                        .Take(3)
                        .ToListAsync();

                    var now = DateTime.Now;
                    var firstDayOfLastMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-1);

                    var count = await _actionsDBContext.ActionLogs
                        .Where(x => x.ActionType == actionType && x.CreatedAt >= firstDayOfLastMonth)
                        .CountAsync();

                    var response = new ActionResponseDto
                    {
                        Result = result.ToString(),
                        LastActions = lastActions,
                        CountMonthActions = count
                    };

                    return Ok(response);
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

        public class ActionResponseDto
        {
            public string Result { get; set; }
            public List<ActionLog> LastActions { get; set; }
            public int CountMonthActions { get; set; }
        }
    }
}
