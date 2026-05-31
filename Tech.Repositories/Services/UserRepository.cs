using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Data;
using Tech.Core.Models;

namespace Tech.Repositories.Services
{
    public class UserRepository : IUserRepository
    {
        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            return await Task.FromResult(new List<User>());
        }
    }
}
