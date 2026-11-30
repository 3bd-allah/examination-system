using exam_system.Common.Abstractions;
using exam_system.Common.Enums.Account;
using exam_system.Common.Enums.User;
using exam_system.Common.Helpers;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Register.Errors;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.Register.Commands;

public sealed record RegisterStudentCommand(
    string FullName,
    string Email,
    string Password) : ICommand<RequestResponse>;


public sealed class RegisterStudentCommandHandler(
    UserManager<ApplicationUser> userManager,
    IEmailOtpVerificationService emailOtp,
    IOtpHasher otpHasher,
    IGenericRepository<OtpCode> repository,
    IUnitOfWork uow)
    : ICommandHandler<RegisterStudentCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(RegisterStudentCommand request, CancellationToken cancellationToken)
    {
        var isDuplicateEmail = await userManager.Users
            .AnyAsync(u => u.Email == request.Email, cancellationToken);

        if (isDuplicateEmail)
            return RegisterErrors.DuplicateEmail;

        var user = new ApplicationUser()
        {
            Id = Guid.CreateVersion7(),
            FullName = request.FullName,
            Email = request.Email,
            UserName = request.Email,
            CreatedAt = DateTime.UtcNow,
            UserType = UserTypes.Student,
            Status = AccountStatus.Pending
        };

        var userResult = await userManager.CreateAsync(user, request.Password);

        if (!userResult.Succeeded)
            return RegisterErrors.Failure;

        var assignToRoleResult = await userManager.AddToRoleAsync(user, user.UserType.ToString());

        if (!assignToRoleResult.Succeeded)
            return RegisterErrors.Failure;

        string plainOtp = OtpGenerator.Generate();

        await emailOtp.SendOtpAsync(user.Email, plainOtp, cancellationToken);

        var otp = otpHasher.Hash(user.Id, plainOtp);

        var otpCode = new OtpCode()
        {
            UserId= user.Id,
            Email = user.Email,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = otp.expirationTime,
            CodeHash = otp.hashedOtp
        };

        await repository.AddAsync(otpCode, cancellationToken);

        await uow.CompleteAsync(cancellationToken);

        return RequestResponse.Ok();

    }
}