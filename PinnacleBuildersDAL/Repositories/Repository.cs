using Microsoft.EntityFrameworkCore;
using PinnacleBuildersDAL.Context;
using PinnacleBuildersDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PinnacleBuildersDAL.Repositories
{
    public class Repository : IRepository
    {
        private readonly UserDetailDbContext _db;
        public Repository(UserDetailDbContext _db)
        {
            this._db= _db;
        }

        public bool AddUserDetail(UserDetail userDetail)
        {
            try
            {
                _db.UserDetails.Add(userDetail);

                int result = _db.SaveChanges();

                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        public bool EditUserDetail(UserDetail userDetail)
        {
            _db.UserDetails.Update(userDetail);

            return _db.SaveChanges() > 0;
        }

        public UserDetail GetUser(int id)
        {
            return _db.UserDetails.FirstOrDefault(x => x.Id == id);
        }

        public List<UserDetail> GetUsersList()
        {
            return _db.UserDetails.ToList();
        }

        public bool RegisterAdmin(AdminUser adminUser)
        {
            _db.AdminUsers.Add(adminUser);
            return _db.SaveChanges() > 0;
        }

        public AdminUser ValidateAdminUser(string email, string password)
        {
            return _db.AdminUsers
                .FirstOrDefault(x =>
                    x.EmailId == email &&
                    x.Password == password);
        }

        public bool DeleteUser(int id)
        {
            var user = _db.UserDetails
                .FirstOrDefault(x => x.Id == id);

            if (user != null)
            {
                _db.UserDetails.Remove(user);

                return _db.SaveChanges() > 0;
            }

            return false;
        }
    }
}
