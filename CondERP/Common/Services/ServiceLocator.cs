using CondERP.Resources.Languages;
using Microsoft.Extensions.Localization;

namespace CondERP.Common.Services
{
  public static class ServiceLocator
  {
    private static IServiceProvider? _serviceProvider;
    private static IStringLocalizer<Language>? _stringLocalizer;

    public static IServiceProvider ServiceProvider
    {
      get => _serviceProvider
        ?? throw new InvalidOperationException("Service provider is not initialized.");
      set
      {
        if (_serviceProvider != null)
          throw new InvalidOperationException("Service provider is already set and cannot be reassigned.");

        _serviceProvider = value;
      }
    }

    public static IStringLocalizer<Language> StringLocalizer
    {
      get
      {
        if (_stringLocalizer == null)
        {
          if (_serviceProvider == null)
            throw new InvalidOperationException("Service provider is not initialized.");

          _stringLocalizer = _serviceProvider.GetRequiredService<IStringLocalizer<Language>>();
        }

        return _stringLocalizer;
      }
    }
  }
}
