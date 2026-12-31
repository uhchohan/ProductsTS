namespace Harbor;

public record Credentials(string Email, string Password);
public record Session(string Token, Member User, string Ticket, DateTimeOffset End);
public interface IAuthService
{
    Task<Session?> Login(Credentials credentials);
    Task<Session?> Refresh(string cookie);
    Task Logout(string cookie);
}
public interface ITokenService
{
    Session Issue(Member user, string stamp, DateTimeOffset end);
    (string Id, string Stamp, DateTimeOffset End)? Read(string cookie);
}
public interface IUserService
{
    Task<List<Member>> All();
    Task<Member?> Find(string id);
    Task<Member> Save(Input input, string? id = null, string? actor = null);
    Task Delete(string id, string actor);
}
