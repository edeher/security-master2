using Compras.Dto;
using Compras.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Compras.Api.Controllers
{
    [ApiController]
    [Route("api/personal")]
    public class PersonalController : ControllerBase
    {
        private readonly IPersonService service;

        public PersonalController(IPersonService service)
        {
            this.service = service;
        }
        
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, 
            Roles = $"{Constants.RoleAdmin},{Constants.RoleCustomer}")] //Así se hace para dar persmiso a varios roles
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var response = await service.GetPersonaAsync(id);
            return response.Success ? Ok(response) : NotFound(response);
        }
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = Constants.RoleAdmin)]
        [HttpPost]
        public async Task<IActionResult> RegisterUser(RegisterUserRequestDto request)
        {
            var response = await service.RegisterUserAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }

       // [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = Constants.RoleAdmin)]
        [HttpPost("RegisterPerson")]
        public async Task<IActionResult> RegisterPerson(PersonRequestDto request)
        {
            var response = await service.AddAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }
    }
}
