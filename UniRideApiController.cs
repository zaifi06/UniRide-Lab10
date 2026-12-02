using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace UniRide.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RidesController : ControllerBase
    {
        private static List<string> _rides = new List<string>
        {
            "Sabzazar to PTUT - 08:00 AM - Rs. 400",
            "Johar Town to PTUT - 08:30 AM - Rs. 350"
        };

        [HttpGet]
        public IActionResult GetRides() => Ok(_rides);

        [HttpGet("{id}")]
        public IActionResult GetRideById(int id)
        {
            if (id < 0 || id >= _rides.Count) return NotFound();
            return Ok(_rides[id]);
        }

        [HttpPost]
        public IActionResult CreateRide([FromBody] string rideInfo)
        {
            _rides.Add(rideInfo);
            return CreatedAtAction(nameof(GetRides), rideInfo);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRide(int id, [FromBody] string updatedInfo)
        {
            if (id < 0 || id >= _rides.Count) return NotFound();
            _rides[id] = updatedInfo;
            return Ok(_rides[id]);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRide(int id)
        {
            if (id < 0 || id >= _rides.Count) return NotFound();
            _rides.RemoveAt(id);
            return NoContent();
        }
    }
}
