using Microsoft.AspNetCore.Mvc;
using SubscriberApi.Web.Components.Services;
using SubscriberApi.Web.Components.DTOs;

namespace SubscriberApi.Web.Components.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SubscriberController : ControllerBase
    {
        private readonly ISubscriberService _subscriberService;

        public SubscriberController(ISubscriberService subscriberService)
        {
            _subscriberService = subscriberService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<ResponseSubscriberDTO>> GetAll()
        {
            var subscribers = _subscriberService.GetAll();

            return Ok(subscribers);
        }

        [HttpGet("{id}")]
        public ActionResult<ResponseSubscriberDTO> GetById(Guid id)
        {
            var subscriber = _subscriberService.GetById(id);

            return Ok(subscriber);
        }

        [HttpPost]
        public ActionResult<ResponseSubscriberDTO> Create([FromBody] CreateSubscriberDTO dto)
        {
            var created = _subscriberService.Create(dto);

            return CreatedAtAction(nameof(GetById), new { id  = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] UpdateSubscriberDTO dto)
        {
            _subscriberService.Update(id, dto);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            _subscriberService.Delete(id);

            return NoContent();
        }
    }
}
