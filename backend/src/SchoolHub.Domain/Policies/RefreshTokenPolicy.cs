namespace SchoolHub.Domain.Policies;

public class RefreshTokenPolicy
{
    public static readonly TimeSpan LifeTime = TimeSpan.FromDays(15);
    public const int TokenLength = 64;
}
