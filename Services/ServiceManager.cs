using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Services.Abstractions;

namespace Services
{
    public class ServiceManager(UserManager<AppUser> userManager) : IServicesManager
    {
        public IAuthService AuthService { get; } = new AuthServices(userManager);
    }
}
