using CondERP.Data;
using CondERP.Domains.Stock.Products.Models;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Stock.Products.Services
{
  public class ProductGetterService(DataContext dataContext, IStringLocalizer<Language> stringLocalizer) : IProductGetterService
  {
    private readonly DataContext _dataContext = dataContext;
    private readonly IStringLocalizer _stringLocalizer = stringLocalizer;

    public async Task<ProductModel> GetProductModelByPublicIdAsync(string productPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <ProductModel> from database if found, otherwise throw exception.
      return await _dataContext.Products
       .Include(p => p.Organic)
       .Include(p => p.Packaging)
       .SingleOrDefaultAsync(p => EF.Functions.Like(p.PublicId, productPublicId), cancellationToken)
         ?? throw new DataNotFoundException(_stringLocalizer["DataNotFoundException", _stringLocalizer["EntityTypeProduct"], productPublicId]);
    }
  }
}
