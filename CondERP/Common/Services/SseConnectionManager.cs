using CondERP.Resources.Types;

namespace CondERP.Common.Services
{
  public static class SseConnectionManager
  {
    public static readonly Dictionary<UserType, List<HttpResponse>> _clients = [];
    public static readonly object _lock = new();

    public static void AddClient(UserType userType, HttpResponse httpResponse)
    {
      lock (_lock)
      {
        if (!_clients.ContainsKey(userType))
          _clients[userType] = [];

        if (!_clients[userType].Contains(httpResponse))
          _clients[userType].Add(httpResponse);
      }
    }

    public static void RemoveClient(UserType userType, HttpResponse httpResponse)
    {
      lock (_lock)
      {
        if (_clients.TryGetValue(userType, out List<HttpResponse>? httpResponses))
        {
          httpResponses.Remove(httpResponse);

          if (httpResponses.Count == 0)
            _clients.Remove(userType);

        }
      }
    }

    public static IEnumerable<HttpResponse> GetDomainClients(IEnumerable<UserType> userTypes)
    {
      lock (_lock)
        return [.. _clients
          .Where(kv => userTypes.Contains(kv.Key))
          .SelectMany(kv => kv.Value)];
    }

    public static IEnumerable<(UserType UserType, HttpResponse HttpResponse)> GetAllClients()
    {
      lock (_lock)
        return _clients
          .SelectMany(kv => kv.Value.Select(response => (kv.Key, response)))
          .ToList();
    }
  }
}
