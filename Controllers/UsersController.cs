using CodeKeepShop.Data;
using CodeKeepShop.DTO;
using CodeKeepShop.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeKeepShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly DB_API _db;
        public UsersController(DB_API dB) 
        {
            _db= dB;

        }

        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser([FromBody]CreateUserDTO dto)
        {
            var newUser = new Users
            {
                Name =dto. name,
                LastName =dto. lastname

            };

            _db.Add(newUser);
            _db.SaveChanges();

            return Ok(new
            {
                StatusCode=200,
                Message = "کاربر با موفقیت ایجاد شد"
            });

        }

        [HttpGet("AllUsers")]

        public async Task<IActionResult> GetAllUsers() 
        {
            var users =await  _db.Users.ToListAsync();

            var dto = users.Select(u => new GetAllUsersDTO
            {
                Id = u.Id,
                Name = u.Name,
                LastName = u.LastName
            }).ToList();


            return Ok(new
            {
                dto

            });

        }

    }
}
