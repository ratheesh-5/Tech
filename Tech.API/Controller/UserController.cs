using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Models;
using Tech.Core.Services;

namespace Tech.API.Controller
{
    [Route("api")]
    [ApiController]
    public class UserController
    {
        private readonly IUserService userService;

        public UserController(IUserService userService)
        {
                this.userService = userService;
        }

        [HttpGet("tech/user")]
        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            return await this.userService.GetUsersAsync();
        }

    }
}
