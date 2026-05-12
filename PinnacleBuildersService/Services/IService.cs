using PinnacleBuildersDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PinnacleBuildersService.Services
{
    public interface IService
    {
        bool AddUserDetail(UserDetail userDetail);

        bool EditUserDetail(UserDetail userDetail);

        UserDetail GetUser(int id);

        List<UserDetail> GetUsersList();

        AdminUser ValidateAdminUser(string email, string password);

        bool RegisterAdmin(AdminUser adminUser);

        bool DeleteUser(int id);
    }
}
