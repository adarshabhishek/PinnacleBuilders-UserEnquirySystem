using PinnacleBuildersDAL.Models;
using PinnacleBuildersDAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PinnacleBuildersService.Services
{
    public class Service : IService
    {
        private readonly IRepository _repository;
        public Service(IRepository repository)
        {
            _repository = repository;
        }

        public bool AddUserDetail(UserDetail userDetail)
        {
            return _repository.AddUserDetail(userDetail);
        }

        public bool EditUserDetail(UserDetail userDetail)
        {
            return _repository.EditUserDetail(userDetail);
        }

        public UserDetail GetUser(int id)
        {
            return _repository.GetUser(id);
        }

        public List<UserDetail> GetUsersList()
        {
            return _repository.GetUsersList();
        }

        public bool RegisterAdmin(AdminUser adminUser)
        {
            return _repository.RegisterAdmin(adminUser);
        }

        public AdminUser ValidateAdminUser(string email, string password)
        {
            return _repository.ValidateAdminUser(email, password);
        }

        public bool DeleteUser(int id)
        {
            return _repository.DeleteUser(id);
        }
    }
}
