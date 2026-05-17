using ECommerce.Domain.Contract;
using ECommerce.Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.IdentityData.DataSeed
{
    public class IdentityDataIntalizer : IDataIntializer
    {
        private readonly UserManager<ApplactionUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataIntalizer> _logger;

        public IdentityDataIntalizer(UserManager<ApplactionUser> userManager
            , RoleManager<IdentityRole> roleManager
            ,ILogger<IdentityDataIntalizer> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }
        public async Task DataSeedingAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));

                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                if (!_userManager.Users.Any())
                {
                    var user01 = new ApplactionUser
                    {
                        DisplayName="Aya Ragab",
                        UserName="AyaRagab",
                        Email="AyaRagab@gmail.com",
                        PhoneNumber="01210867707"
                    };

                    var user02 = new ApplactionUser
                    {
                        DisplayName = "Ahmed Ragab",
                        UserName = "AhmedNasser",
                        Email = "AhmrdNasser@gmail.com",
                        PhoneNumber = "01210872707"
                    };

                    await _userManager.CreateAsync(user01,"P@ssw0rd");
                    await _userManager.CreateAsync(user02, "P@ssw0rd");

                    await _userManager.AddToRoleAsync(user01, "Admin");
                    await _userManager.AddToRoleAsync(user02, "SuperAdmin");
                }
            }
            catch (Exception ex)
            {

                _logger.LogError($"Erorr While Seeding Data {ex.Message} happend");
            }
        }
    }
}
