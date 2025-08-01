using aismartsearch.Data;
using ClassLibrary1.Domain;
using ClassLibrary1.Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace aismartsearch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AismartsearchController : ControllerBase
    {
        private readonly Aismartdbcontext dbContext;

        private readonly IConfiguration configuration;

        public AismartsearchController(Aismartdbcontext dbcontext, IConfiguration configuration)
        {
            this.dbContext = dbcontext;
            this.configuration = configuration;
        }
       
        [Route("Token")]
        [HttpPost]
        public IActionResult Login([FromBody] Logindto loginDto)
        {
            var result = dbContext.Users.FirstOrDefault(p => p.Email == loginDto.Email && p.Password == loginDto.Password);
            var tokenDto = new Tokendto();
            if (result != null)
            {
                var claims = new[]
                {
            new Claim(JwtRegisteredClaimNames.Sub, loginDto.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: configuration["JwtSettings:Issuer"],
                    audience: configuration["JwtSettings:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: creds
                    );

                string tokenKey = new JwtSecurityTokenHandler().WriteToken(token);
                if (tokenKey == null)
                {
                    return Unauthorized();
                }

                
                tokenDto = new Tokendto
                {
                    Token = tokenKey,
                    UserId = result.Id,
                    RoleId = result.RoleId,
                    UserName = result.UserName

                };


            }

            return Ok(tokenDto);
        }
       
        [Route("PostUser")]
        [HttpPost]
        public IActionResult PostUser([FromBody] Userdto userdto)
        {
            var result = new User()
            {

                UserName = userdto.UserName,
                Email = userdto.Email,
                Password = userdto.Password,
                Gender = userdto.Gender,
                Place = userdto.Place,
                RoleId = userdto.RoleId,
            };
            dbContext.Users.Add(result);
            dbContext.SaveChanges();
            return Ok(result);
        }
        [Route("PostRole")]
        [HttpPost]
        public IActionResult PostRole([FromBody] Roledto roledto)
        {
            var result = new Role()
            {

                RoleName = roledto.RoleName

            };
            dbContext.Roles.Add(result);
            dbContext.SaveChanges();
            return Ok(result);
        }
        [Route("PostRule")]
        [HttpPost]
        public IActionResult PostRule([FromBody] Ruledto ruledto)
        {
            var result = new Rule()
            {

                EmpireId = ruledto.EmpireId,
                Name = ruledto.Name,
                Description = ruledto.Description,
                satus = ruledto.satus,
                RecommendedCapability = ruledto.RecommendedCapability,
                Portfolio = ruledto.Portfolio

            };
            dbContext.Rules.Add(result);
            dbContext.SaveChanges();
            return Ok(result);
        }
        [Route("PostChat")]
        [HttpPost]
        public IActionResult PostChat([FromBody] Chatdto chatdto)
        {
            if (string.IsNullOrWhiteSpace(chatdto.Question) || string.IsNullOrWhiteSpace(chatdto.Answer))
            {
                return BadRequest("Question and Answer are required.");
            }

            var result = new Chat()
            {
                Question = chatdto.Question,
                Answer = chatdto.Answer
            
            };
            dbContext.Chats.Add(result);
            dbContext.SaveChanges();
            return Ok(result);
        }
        [Route("GetUser")]
        [HttpGet]
        public IActionResult GetUser()
        {
            var userList = dbContext.Users.ToList();
            List<Userdto> result = new List<Userdto>();
            foreach (var item in userList)
            {
                result.Add(new Userdto()
                {

                    Id = item.Id,
                    UserName = item.UserName,
                    Email = item.Email,
                    Password = item.Password,
                    RoleId = item.RoleId,
                    Gender = item.Gender,
                    Place = item.Place
                   
                });
            }
            return Ok(result);
        }

        [Route("GetRole")]
        [HttpGet]
        public IActionResult GetRole()
        {
            var roleList = dbContext.Roles.ToList();
            List<Roledto> result = new List<Roledto>();
            foreach (var item in roleList)
            {
                result.Add(new Roledto()
                {

                    Id = item.Id,
                    RoleName = item.RoleName


                });
            }
            return Ok(result);
        }
        [Route("GetRule")]
        [HttpGet]
        public IActionResult GetRule()
        {
            var ruleList = dbContext.Rules.ToList();
            List<Ruledto> result = new List<Ruledto>();
            foreach (var item in ruleList)
            {
                result.Add(new Ruledto()
                {

                    Id = item.Id,
                    EmpireId = item.EmpireId,
                    Name = item.Name,
                    Description = item.Description,
                    satus = item.satus,
                    RecommendedCapability = item.RecommendedCapability,
                    Portfolio = item.Portfolio


                });
            }
            return Ok(result);
        }
        [Route("GetChat")]
        [HttpGet]
        public IActionResult GetChat()
        {
            var chatList = dbContext.Chats.ToList();
            List<Chatdto> result = new List<Chatdto>();
            foreach (var item in chatList)
            {
                result.Add(new Chatdto()
                {
                    Id = item.Id,
                    Question = item.Question,
                    Answer = item.Answer
                    
                });
            }
            return Ok(result);
        }
        [HttpGet("GetAnswer")]
        public async Task<IActionResult> GetAnswerAsync([FromQuery] string userQuestion)
        {
            var answer = await dbContext.Chats
                .Where(q => q.Question.ToLower().Contains(userQuestion.ToLower()))
                .Select(q => q.Answer)
                .FirstOrDefaultAsync();

            var result = new { answer = answer ?? "Sorry, I don't know the answer to that question." };
            return Ok(result); 
        }
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found");
            }

            var result = new Userdto()
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Password = user.Password,
                RoleId = user.RoleId,
                Gender = user.Gender,
                Place = user.Place
            };

            return Ok(result);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            dbContext.Users.Remove(user);
            dbContext.SaveChanges();

            return Ok();
        }


    }

}
