using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EmployeeService.Domain.Entities;

namespace EmployeeService.Infrastructure.Services
{
    // JWT token service interface
    public interface ITokenService
    {
        string GenerateToken(EmployeeService.Domain.Entities.User user);
    }
}
