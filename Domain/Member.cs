namespace Harbor;

public enum Access { Member, Admin }
public record Member(string Id, string Name, string Email, string Role);
public interface IDirectory
{
    Task<List<Member>> All();
    Task<Member?> Find(string id);
    Task<Member> Save(string? id, string name, string email, Access role, string? password);
    Task Delete(string id);
}
public class InvalidChange(string message) : Exception(message);
