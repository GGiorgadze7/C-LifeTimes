using C__LifeTimes.Interfaces;
using C__LifeTimes.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace C__LifeTimes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        private readonly ISingletonService _singleton;
        private readonly IScopedService _scoped;
        private readonly ITransientService _transient;
        private readonly DemoService _demoService;

        public DemoController(ISingletonService singleton,
                              IScopedService scoped,
                              ITransientService transient,
                              DemoService demoService)
        {
            _singleton = singleton;
            _scoped = scoped;
            _transient = transient;
            _demoService = demoService;
        }


        [HttpGet]
        public IActionResult Get()
        {
            var result = new
            {
                Controller = new
                {
                    Singleton = _singleton.GetId(),
                    Scoped = _scoped.GetId(),
                    Transient = _transient.GetId()
                },
                DemoService = _demoService.GetIds()
            };

            return Ok(result);
        }

    }
}
