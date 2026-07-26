using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;

namespace ExpenseTrackerC_.Auth
{
    /// <summary>
    /// Fetches and caches Supabase's public signing keys (JWKS) so JWTs can be
    /// verified locally, without calling the Supabase Auth server on every
    /// request. Supabase's own edge cache holds these for ~10 minutes, so we
    /// mirror that here rather than caching longer 
    /// </summary>
    public class SupabaseJwksProvider
    {
        private const string CacheKey = "supabase_jwks_keys";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        public SupabaseJwksProvider(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;
        }

        public async Task<IEnumerable<SecurityKey>> GetSigningKeysAsync()
        {
            if (_cache.TryGetValue(CacheKey, out IEnumerable<SecurityKey>? cachedKeys) && cachedKeys is not null)
            {
                return cachedKeys;
            }

            var supabaseUrl = Environment.GetEnvironmentVariable(Constants.Supabase.Url)
                ?? throw new InvalidOperationException("SUPABASE_URL environment variable is not set.");

            var jwksJson = await _httpClient.GetStringAsync($"{supabaseUrl}{Constants.Supabase.JwtEndpoint}");
            var jwks = new JsonWebKeySet(jwksJson);
            var keys = jwks.GetSigningKeys();

            _cache.Set(CacheKey, keys, CacheDuration);

            return keys;
        }
    }
}
