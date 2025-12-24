using CondERP.Domains.Companies.Customers.Models;
using CondERP.Domains.Companies.Suppliers.Models;
using CondERP.Domains.Notifications.Models;
using CondERP.Domains.Orders.Buys.Models;
using CondERP.Domains.Orders.Production.Models;
using CondERP.Domains.Orders.Sales.Models;
using CondERP.Domains.Personnel.Users.Models;
using CondERP.Domains.Stock.Organics.Models;
using CondERP.Domains.Stock.Packaging.Models;
using CondERP.Domains.Stock.Products.Models;

namespace CondERP.Common.Utilities
{
  public static class CommonUtilities
  {
    private static readonly Dictionary<Type, string> typePrefixes = new()
    {
      { typeof(BuyModel), "BY" },
      { typeof(CustomerModel), "CS" },
      { typeof(NotificationModel), "NT" },
      { typeof(OrganicModel), "RG" },
      { typeof(PackagingModel), "PC" },
      { typeof(ProductModel), "PD" },
      { typeof(ProductionModel), "PT" },
      { typeof(SaleModel), "SL" },
      { typeof(SupplierModel), "SM" },
      { typeof(UserModel), "SR" }
    };

    public static string GeneratePublicId<T>() =>
      string.Concat(
        typePrefixes[typeof(T)],
        Guid.NewGuid().ToString("N")[..5],
        DateTime.Now.ToString("yyMMddff")
      ).ToUpperInvariant();

    public static string? FormatStorageCode(string? storageCode) =>
      storageCode == null
        ? null
        : string.Concat(storageCode[..2].ToUpperInvariant(), storageCode.AsSpan(2));

    public static string? FormatWebsiteUrl(string? url) =>
      string.IsNullOrWhiteSpace(url)
        ? null
        : url.StartsWith("https://")
        ? url
        : string.Concat("https://", url);

    // Truncate {amount} value to two decimal places without rounding.
    public static double FormatAmount(double amount) =>
      Math.Truncate((double)amount * 100) / 100;

    public static string GetExceptionType(Exception exception) =>
      exception.GetType().Name.ToUpperInvariant();
  }
}
