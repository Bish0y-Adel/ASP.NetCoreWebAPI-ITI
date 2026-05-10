using APIAouth.DTOs.Auth;
using APIAouth.Entities;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace APIAouth.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }



        [HttpPost]
       public IActionResult Login(LoginDTO loginDTO)
        {
            var LoginResult = _signInManager.PasswordSignInAsync(loginDTO.UserName, loginDTO.Password, false, false).Result;
            if(LoginResult.Succeeded)
            {
                var user = _userManager.FindByNameAsync(loginDTO.UserName).Result;

                #region Claims
                var userClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user!.UserName!),
                    new Claim(ClaimTypes.Email, user!.Email!),
                    new Claim(ClaimTypes.NameIdentifier, user!.Id.ToString())
                };

                var userRoles = _userManager.GetRolesAsync(user).Result;

                foreach (var role in userRoles)
                {
                    userClaims.Add(new Claim(ClaimTypes.Role, role));
                }

                #endregion

                #region secret key
                string secertkey = "my key is pd intake 46 alex branch webapi course";
                var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secertkey));
                #endregion

                #region signing credentials

                var signcer = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                //login user => generate token 
                var token = new JwtSecurityToken(
                    claims: userClaims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: signcer);

                //token object => string

                var stringtoken = new JwtSecurityTokenHandler().WriteToken(token);

                return Ok(stringtoken);
                #endregion


            }
            else
            {
                return Unauthorized(new { Message = "Invalid Username or Password" });
            }
        }

        [HttpPost(nameof(Register))]
        public IActionResult Register(RegisterDTO registerDTO)
        {
            if (registerDTO == null) 
                return BadRequest();
            if(ModelState.IsValid)
            {
                AppUser user = new AppUser()
                {
                    FullName = registerDTO.FullName,
                    UserName = registerDTO.UserName,
                    Email = registerDTO.Email,
                    Address = registerDTO.Address,
                    Age = registerDTO.Age

                };


                var result = _userManager.CreateAsync(user, registerDTO.Password).Result;

                if (result.Succeeded)
                {
                    //Add User To Role
                    var roleResult = _userManager.AddToRoleAsync(user, "Student").Result;
                    if (roleResult.Succeeded) 
                    {
                   
                        return Created("",  new { Message = "User Registered Successfully" });
                    }
                    else
                        return BadRequest(roleResult.Errors);

                }
                else
                    return BadRequest(result.Errors);
            }
            else
                return BadRequest(ModelState);

        }


        [HttpGet]
        [Authorize(Roles = "Student")]
        public ActionResult Test()
        {
            return Ok("Authorized");
        }

    }
}
