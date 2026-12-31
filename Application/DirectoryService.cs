using FluentValidation;
namespace Harbor;

public record Input(string Name, string Email, string Role = "Member", string? Password = null);
public class Rules : AbstractValidator<Input>
{
    public Rules()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.Role).Must(r => r is "Admin" or "Member").WithMessage("Select a valid role.");
    }
}
public class DirectoryService(IDirectory repo, IValidator<Input> validator) : IUserService
{
    public Task<List<Member>> All() => repo.All();
    public Task<Member?> Find(string id) => repo.Find(id);
    public Task<Member> Save(Input input, string? id = null, string? actor = null)
    {
        if (id != null && id == actor) throw new InvalidChange("You cannot change your own administrator account.");
        validator.ValidateAndThrow(input);
        if (id == null && string.IsNullOrEmpty(input.Password)) throw new InvalidChange("Password required.");
        return repo.Save(id, input.Name.Trim(), input.Email.Trim(), Enum.Parse<Access>(input.Role), input.Password);
    }
    public Task Delete(string id, string actor) => id == actor ? throw new InvalidChange("You cannot delete your own account.") : repo.Delete(id);
}

