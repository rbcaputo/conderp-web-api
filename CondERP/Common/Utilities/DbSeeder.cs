using CondERP.Data;
using CondERP.Domains.Personnel.Users.Models;
using Microsoft.AspNetCore.Identity;

namespace CondERP.Common.Utilities
{
  public static class DbSeeder
  {
    public static void SeedAdminUser(DataContext dataContext)
    {
      if (!dataContext.Users.Any(u => u.Email == "admin@domain.com.br"))
      {
        UserModel admin = new()
        {
          Name = "Administrador",
          Cpf = "21735765007",
          Email = "admin@domain.com.br",
          Street = "Avenida Paulista",
          Number = "777",
          District = "Bela Vista",
          City = "São Paulo",
          State = "SP",
          PostalCode = "01310100",
          UserType = 0
        };

        admin.PasswordHash = new PasswordHasher<UserModel>().HashPassword(admin, "adm1234");

        dataContext.Users.Add(admin);
        dataContext.SaveChanges();
      }
    }
  }
}
