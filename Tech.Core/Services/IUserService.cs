using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Models;

namespace Tech.Core.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetUsersAsync();

        private Task<string> GetUserEmailAsync()
        {
            return Task.FromResult(string.Empty);
        }

        //public Task<string> GetUserNameAsync();

    }
}
