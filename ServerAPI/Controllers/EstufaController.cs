using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServerAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EstufaController : ControllerBase
    {
       
        private readonly ILogger<EstufaController> _logger;
        private readonly Services.CoAPService coAPService;
        public EstufaController(ILogger<EstufaController> logger, Services.CoAPService coAPService)
        {
            _logger = logger;
            this.coAPService = coAPService;
        }

 
        [HttpGet("Sensores/All")]
        public IActionResult SensorAll()
        {
            
            var data = coAPService.GetSensorData();
            if (data.Item2)
            {
                return Ok(data.Item1);
            }
            else
            {
                return StatusCode(500, "Error to get data from CoAP server");
            }
        }
        [HttpGet("Atuadores/All")]
        public IActionResult AtuadorAll()
        {

            var data = coAPService.GetAtuadorData();

            if (data.Item2)
            {
                return Ok(data.Item1);
            }
            else
            {
                return StatusCode(500, "Error to get data from CoAP server");
            }
        }
        [HttpGet("Alertas/All")]
        public IActionResult AlertasAll()
        {

            var data = coAPService.GetAlertaData();

            if (data.Item2)
            {
                return Ok(data.Item1);
            }
            else
            {
                return StatusCode(500, "Error to get data from CoAP server");
            }
        }


    }
}
