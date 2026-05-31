using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Data;
using Tech.Core.Models;

namespace Tech.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;
        public UserService(IUserRepository userRepository)
        {
                this.userRepository = userRepository;
        }
        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            return await this.userRepository.GetUsersAsync();
        }

    }
}
