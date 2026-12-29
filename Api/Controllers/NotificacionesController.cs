using Application.Features.Notifications.Commands.MarkNotificationRead;
using Application.Features.Notifications.Queries.GetUnreadNotifications;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>Avisos sin leer de quien tiene la sesión, sea cliente o personal del taller.</summary>
[Route("api/notificaciones")]
[Authorize]
public class NotificacionesController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public Task<List<NotificationDto>> GetUnread() => Sender.Send(new GetUnreadNotificationsQuery { UserId = UserId });

    [HttpPost("{id:int}/leida")]
    public Task<IActionResult> MarkRead(int id) => Send(new MarkNotificationReadCommand { NotificationId = id, UserId = UserId });
}
