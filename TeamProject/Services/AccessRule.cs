namespace TeamProject.Services;

public static class AccessRule
{
    public static bool CanEditTopic(string? ownerUserId, string userId, bool isAdmin) =>
        isAdmin || (userId.Length > 0 && ownerUserId == userId);
}
