using CondERP.Resources.Types;

namespace CondERP.Domains.Personnel.Users.Dtos
{
  public class UserGetDto
  {
    public string PublicId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Cpf { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? WhatsApp { get; set; }

    public string? Email { get; set; }

    public string Street { get; set; } = string.Empty;

    public string Number { get; set; } = string.Empty;

    public string? Complement { get; set; }

    public string District { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string PostalCode { get; set; } = string.Empty;

    public UserType UserType { get; set; }
  }
}
