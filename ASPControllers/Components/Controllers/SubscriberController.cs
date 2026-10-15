using ASPControllers.Components.DTOs;
using ASPControllers.Components.Servises;
using Microsoft.AspNetCore.Mvc;

namespace ASPControllers.Components.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SubscriberController : ControllerBase
    {
        private readonly ISubscriberService _subscriberService;
        private readonly ILogger<SubscriberController> _logger;

        public SubscriberController(ISubscriberService subscriberService, ILogger<SubscriberController> logger)
        {
            _subscriberService = subscriberService;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<IEnumerable<ResponseSubscriberDTO>> GetAll()
        {
            _logger.LogInformation("GET /Subscriber");

            var subscribers = _subscriberService.GetAll();

            return Ok(subscribers);
        }

        [HttpGet("{id}")]
        public ActionResult<ResponseSubscriberDTO> GetById(Guid id)
        {
            _logger.LogInformation("GET /Subscriber/{SubscriberId}", id);

            var subscriber = _subscriberService.GetById(id);

            return Ok(subscriber);
        }

        [HttpPost]
        public ActionResult<ResponseSubscriberDTO> Create([FromBody] CreateSubscriberDTO dto)
        {
            _logger.LogInformation("POST /Subscriber");

            var created = _subscriberService.Create(dto);

            return CreatedAtAction(nameof(GetById), new { id  = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] UpdateSubscriberDTO dto)
        {
            _logger.LogInformation("PUT /Subscriber/{SubscriberId}", id);
            _subscriberService.Update(id, dto);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            _logger.LogInformation("DELETE /Subscriber/{SubscriberId}", id);
            _subscriberService.Delete(id);

            return NoContent();
        }
    }
}
