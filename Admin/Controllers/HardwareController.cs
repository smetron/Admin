using Hardware.Info;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Admin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HardwareController : ControllerBase
    {
        private readonly HardwareInfo _hardwareInfo;
        public HardwareController()
        {
            _hardwareInfo = new HardwareInfo();
        }

        // GET: api/<HardwareController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<string>>> Get()
        {
            try
            {
                _hardwareInfo.RefreshOperatingSystem();
                _hardwareInfo.RefreshMemoryStatus();
                //_hardwareInfo.RefreshCPUList();
                //_hardwareInfo.RefreshDriveList();

                var result = new
                {
                    OS = _hardwareInfo.OperatingSystem,
                    Memory = _hardwareInfo.MemoryStatus,
                    //CPU = _hardwareInfo.CpuList,
                    //Drive = _hardwareInfo.DriveList
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
