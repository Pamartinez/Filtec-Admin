using AntDesign;
using Microsoft.AspNetCore.Components;

namespace Filtec.Admin.Helpers;

public static class NotificationHelper
{
    public const string ErrorKey = "modal-validation-error";

    private static NotificationConfig ErrorConfig(string title, RenderFragment? description = null) => new()
    {
        Key = ErrorKey,
        Message = title,
        Description = description,
        NotificationType = NotificationType.Error,
        Duration = 0,
        ClassName = "notification-error",
    };

    private static NotificationConfig ErrorConfig(string title, string description)
        => ErrorConfig(title, builder => builder.AddContent(0, description));

    public static async Task ShowErrorAsync(this NotificationService ns, string title, string description)
    {
        await ns.Close(ErrorKey);
        await ns.Open(ErrorConfig(title, description));
    }

    public static async Task ShowErrorsAsync(this NotificationService ns, string title, IEnumerable<string> errors)
    {
        await ns.Close(ErrorKey);
        var list = errors.ToList();
        await ns.Open(ErrorConfig(title, builder =>
        {
            builder.OpenElement(0, "ul");
            foreach (var error in list)
            {
                builder.OpenElement(1, "li");
                builder.AddContent(2, error);
                builder.CloseElement();
            }
            builder.CloseElement();
        }));
    }
}
