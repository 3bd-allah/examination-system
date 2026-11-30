using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Identity.Register.Errors;

public class RegisterErrors
{
    public static Error DuplicateEmail =>
        new("Email.Duplicate", "Email already exist", ErrorType.Conflict, "email");

    public static Error Failure =>
        new("Register.Fail", "Can't create user account.", ErrorType.Failure);

}
