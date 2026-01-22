using DemoASPNET_CORS_server.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DemoASPNET_CORS_server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {


        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            if (id == 1)
                return Ok(new Student("Lisa", "Lisa@gmail.com"));
            else
                return Ok(new Student("Kalle", "Kalle@gmail.com"));


        }

    }
}
