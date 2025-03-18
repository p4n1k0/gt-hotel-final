using Microsoft.AspNetCore.Mvc;
using TrybeHotel.Models;
using TrybeHotel.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TrybeHotel.Dto;


namespace TrybeHotel.Controllers
{
    [ApiController]
    [Route("booking")]

    public class BookingController : Controller
    {
        private readonly IBookingRepository _repository;
        public BookingController(IBookingRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [Authorize(Policy = "Client")]
        public IActionResult Add([FromBody] BookingDtoInsert bookingInsert)
        {
            try
            {
                var identity = HttpContext.User.Identity as ClaimsIdentity;
                return Created("", _repository.Add(bookingInsert, identity!.Claims.First(claim => claim.Type == ClaimTypes.Email).Value));
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }


        [HttpGet("{Bookingid}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [Authorize(Policy = "Client")]
        public IActionResult GetBooking(int Bookingid)
        {
            try
            {
                var identity = HttpContext.User.Identity as ClaimsIdentity;
                return Ok(_repository.GetBooking(Bookingid, identity!.Claims.First(claim => claim.Type == ClaimTypes.Email).Value));

            }
            catch (Exception)
            {
                return Unauthorized();
            }
        }
    }
}
