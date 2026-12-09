using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using Unite.Data.Context;
using Unite.Data.Context.Repositories;
using Unite.Indices.Search.Services.Filters.Criteria;

namespace Unite.Composer.Data.Access;

/// <summary>
/// Checks whether a user can access the data of a project, donor, image or specimen.
/// Accessible entries of each user are loaded from SQL and kept in memory for a while.
/// Registered as a singleton, so that <see cref="Reset"/> clears the entries of all users.
/// </summary>
public class UserAccessService
{
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(10);

    private readonly UserRepository _userRepository;
    private readonly IMemoryCache _memoryCache;

    private CancellationTokenSource _resetTokenSource = new();


    public UserAccessService(IDbContextFactory<DomainDbContext> dbContextFactory, IMemoryCache memoryCache)
    {
        _userRepository = new UserRepository(dbContextFactory);
        _memoryCache = memoryCache;
    }


    public Task<bool> HasProjectAccess(UserClaims user, int id)
    {
        return HasAccess(user, id, "projects", userIds => _userRepository.GetRelatedProjects(userIds));
    }

    public Task<bool> HasDonorAccess(UserClaims user, int id)
    {
        return HasAccess(user, id, "donors", userIds => _userRepository.GetRelatedDonors(userIds));
    }

    public Task<bool> HasImageAccess(UserClaims user, int id)
    {
        return HasAccess(user, id, "images", userIds => _userRepository.GetRelatedImages(userIds));
    }

    public Task<bool> HasSpecimenAccess(UserClaims user, int id)
    {
        return HasAccess(user, id, "specimens", userIds => _userRepository.GetRelatedSpecimens(userIds));
    }

    /// <summary>
    /// Forgets accessible entries of all users. Call it when project users or project visibility change.
    /// </summary>
    public void Reset()
    {
        var resetTokenSource = Interlocked.Exchange(ref _resetTokenSource, new CancellationTokenSource());

        resetTokenSource.Cancel();
    }


    /// <summary>
    /// Checks the cached entries first. An entry missing from them is checked once more against SQL,
    /// so that data added after caching (e.g. a new specimen) is not denied until the cache expires.
    /// </summary>
    private async Task<bool> HasAccess(UserClaims user, int id, string type, Func<int[], Task<int[]>> loadIds)
    {
        if (user.IsRoot == true)
            return true;

        if (user.UserId == null)
            return false;

        var key = $"access-{type}-{user.UserId}";

        if (_memoryCache.TryGetValue(key, out HashSet<int> cachedIds) && cachedIds.Contains(id))
            return true;

        // Taken before loading, so that a reset during loading also drops what was loaded.
        var resetToken = _resetTokenSource.Token;

        var ids = await loadIds([user.UserId.Value]);
        var accessibleIds = ids.ToHashSet();

        var options = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(CacheLifetime)
            .AddExpirationToken(new CancellationChangeToken(resetToken));

        _memoryCache.Set(key, accessibleIds, options);

        return accessibleIds.Contains(id);
    }
}
