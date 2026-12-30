using ADManager.Application.Abstractions;
using ADManager.Application.Tests.Fakes;
using ADManager.Application.UseCases;
using ADManager.Domain;
using Xunit;

namespace ADManager.Application.Tests.UseCases;

public sealed class ResetPasswordUseCaseTests
{
    private sealed class FixedPasswordGenerator : IPasswordGenerator
    {
        public string Generate() => "@Qua241224!VN7";
    }

    private sealed class FakeNotificationSender : INotificationSender
    {
        public List<NotificationMessage> Sent { get; } = new();
        public Task NotifyAsync(NotificationMessage message, CancellationToken ct = default)
        {
            Sent.Add(message);
            return Task.CompletedTask;
        }
    }

    private sealed class FollowUpFailsGateway : FakeActiveDirectoryGateway
    {
        public override Task ResetPasswordAsync(string username, string newPassword, bool requireChange, string scope, CancellationToken ct = default) =>
            throw new PasswordSetButFollowUpFailedException(newPassword, new InvalidOperationException("Access is denied."));
    }

    [Fact]
    public async Task ExecuteAsync_PartialFailure_WarningAlertWithoutPassword_PasswordReturned()
    {
        var gateway = new FollowUpFailsGateway();
        var audit = new FakeAuditLogger();
        var notifications = new FakeNotificationSender();
        var useCase = new ResetPasswordUseCase(gateway, new FixedPasswordGenerator(), audit, notifications);

        var result = await useCase.ExecuteAsync(new ResetPasswordCommand("jdoe", null, true, "ou", "admin1"));

        Assert.Equal("@Qua241224!VN7", result.Value);
        var sent = Assert.Single(notifications.Sent);
        Assert.Equal(AlertSeverity.Warning, sent.Severity);
        Assert.DoesNotContain(sent.Fields.Values, v => v.Contains("@Qua241224!VN7"));
        Assert.DoesNotContain("@Qua241224!VN7", sent.Description);
    }
}
