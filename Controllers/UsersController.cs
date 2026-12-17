using CodeKeepShop.Data;
using CodeKeepShop.DTO;
using CodeKeepShop.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Generators;

namespace CodeKeepShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        //Dependency Inversion
        //Dependency Injection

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
                LastName =dto. lastname,
                

            };

            _db.Add(newUser);
            _db.SaveChanges();


            bool PasswordValid=false;

            if (PasswordValid == true)
            {
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "کاربر با موفقیت ایجاد شد"
                });
            }
            else
            {
                return BadRequest(new
                {
                    StatusCode = 401,
                    Message = "کاربر با موفقیت ایجا نشد"
                });

            }
          // API register (username name latname password)
          //Api Login (Uasername password)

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



        [HttpPost("Register")]
        public async Task<IActionResult> Rergister([FromBody] RegisterDTO dto)
        {
            var newUser = new Users
            {
                Name = dto.name,
                LastName = dto.lastname,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Username= dto.UserName,

            };

            _db.Add(newUser);
            _db.SaveChanges();


            bool PasswordValid = false;

            if (PasswordValid == true)
            {
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "کاربر با موفقیت ایجاد شد"
                });
            }
            else
            {
                return BadRequest(new
                {
                    StatusCode = 401,
                    Message = "کاربر با موفقیت ایجا نشد"
                });

            }
            // API register (username name latname password)
            //Api Login (Uasername password)

        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var newUser = new Users
            {
               
                Password = dto.Password,
                Username = BCrypt.Net.BCrypt.HashPassword(dto.Password),

            };

            _db.Add(newUser);
            _db.SaveChanges();


            bool PasswordValid = false;

            if (PasswordValid == true)
            {
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "کاربر با موفقیت ایجاد شد"
                });
            }
            else
            {
                return BadRequest(new
                {
                    StatusCode = 401,
                    Message = "کاربر با موفقیت ایجا نشد"
                });

            }
            // API register (username name latname password)
            //Api Login (Uasername password)

        }


    }
}
