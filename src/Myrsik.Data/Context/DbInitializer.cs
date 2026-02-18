using System;
using System.Linq;

using Myrsik.Data.Models;
using Myrsik.Data.Services;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;
using Myrsik.Data.Common;

namespace Myrsik.Data.Context
{
    public static class DbInitializer
    {
        public static void Initialize(DataContext context)
        {
            try
            {
                if (!context.Roles.Any())
                {
                    context.Roles.AddRange(
                      new Role
                      {
                          Id = new Guid(),
                          Name = "User"
                      },
                      new Role
                      {
                          Id = new Guid(),
                          Name = "Manager"
                      },
                      new Role
                      {
                          Id = new Guid(),
                          Name = "Admin"
                      });
                    context.SaveChanges();
                }

                if (!context.Users.Any())
                {
                    context.Users.Add(GenerateUser(context, "admin", "admin"));
                    context.Users.Add(GenerateUser(context, "user", "user"));
                    context.Users.Add(GenerateUser(context, "manager", "manager"));

                    context.SaveChanges();
                }
            }
            catch (Exception)
            { }
        }

        public static User GenerateUser(DataContext context, string login = "admin", string password = "admin")
        {
            var user = new User()
            {
                IsActive = true,
                Login = login,
                Password = Utils.HashPassword(password),
                UserRoles = new List<UserRoles> {
                           new UserRoles {
                               Role = context.Roles.FirstOrDefault(r=>r.Name.ToLowerInvariant() == login.ToLowerInvariant())}
                        }
            };

            return user;
        }
    }
}
