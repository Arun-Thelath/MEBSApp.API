namespace MEBSApp.Domain.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(string userId, string userName);
    }
}
