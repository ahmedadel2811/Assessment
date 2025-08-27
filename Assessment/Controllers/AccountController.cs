using Assessment.Models;
using Jwt_Learn.DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Assessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly IConfiguration _config;

        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(UserManager<ApplicationUser> userManager, IConfiguration config)
        {
            _userManager = userManager;
            _config = config;
        }

        [HttpPost("Register")] //post/api/Account/Register
        public async Task<IActionResult> Register(RegisterDto UserFromRequest)
        {
            if (ModelState.IsValid)
            {
                //save db

                ApplicationUser user = new ApplicationUser()
                {
                    UserName = UserFromRequest.UserName,
                    Email = UserFromRequest.Email
                };

                IdentityResult result = await _userManager.CreateAsync(user, UserFromRequest.Password);
                if (result.Succeeded)
                {

                    return Ok(result);

                }
                //error
                foreach (var items in result.Errors)
                {
                    ModelState.AddModelError("Password", items.Description);
                }
            }
            return BadRequest(ModelState);
        }

        [HttpPost("Login")] //post/api/Account/Login
        public async Task<IActionResult> Login(LoginDto userFromRequrst)
        {
            if (ModelState.IsValid)
            {
                //check
                ApplicationUser UserFromDb = await _userManager.FindByNameAsync(userFromRequrst.UserName);

                if (UserFromDb != null)
                {
                    bool found = await _userManager.CheckPasswordAsync(UserFromDb, userFromRequrst.Password);

                    if (found == true)
                    {
                        //Generate Token


                        List<Claim> UserClaims = new List<Claim>();

                        //token genrated id change (JWT Predefind Claims)

                        UserClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

                        UserClaims.Add(new Claim(ClaimTypes.NameIdentifier, UserFromDb.Id));
                        UserClaims.Add(new Claim(ClaimTypes.Name, UserFromDb.UserName));



                        var UserRoles = await _userManager.GetRolesAsync(UserFromDb);
                        foreach (var RoleName in UserRoles)
                        {
                            UserClaims.Add(new Claim(ClaimTypes.Role, RoleName));

                        }
                        var SignInKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("asnhdjkdk@kdkk!Lmdmd@!#kjdfjkddk!2mddkdl"));

                        SigningCredentials signingCred =
                            new SigningCredentials(SignInKey, SecurityAlgorithms.HmacSha256);


                        // design Token
                        JwtSecurityToken mytoken = new JwtSecurityToken(
                            audience: "http://localhost:4200/",
                            issuer: "http://localhost:5152/",
                            expires: DateTime.Now.AddHours(1),
                            claims: UserClaims,
                            signingCredentials: signingCred// الاربع سطور دول يعتبروا البايلود

                            );

                        // Generate token response


                        return Ok(new

                        {
                            token = new JwtSecurityTokenHandler().WriteToken(mytoken),
                            expiration = DateTime.Now.AddHours(1)


                        });



                    }
                }

                ModelState.AddModelError("UserName", "User Name Or  Password is InValid");

            }
            return BadRequest(ModelState);

        }


    }
}
