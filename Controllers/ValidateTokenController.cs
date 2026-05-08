using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWTTESTAPP.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ValidateTokenController : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        [Route("Publicapi")]
        public ActionResult Publicapi()
        {
            return Ok("this is all abt public api");
        }
        [Authorize(Policy = "UserPolicy")]
        [HttpGet]
        [Route("userapi")]
        public ActionResult userapi()
        {
            return Ok("this is all abt userapi");

        }
        [Authorize(Policy = "AdminPolicy")]
        [HttpGet]
        [Route("Adminapi")]
        public ActionResult Adminapi()
        {
            return Ok("this is all abt Admin api");
        }
    }
}

