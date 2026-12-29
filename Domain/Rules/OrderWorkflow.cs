using Domain.Constants;

namespace Domain.Rules;

/// <summary>
/// Recorrido de una orden de servicio, de la cita a la entrega. Es el único lugar que dice
/// de qué estado a cuál se puede pasar; los casos de uso no comparan estados por su cuenta.
/// </summary>
public static class OrderWorkflow
{
    private static readonly Dictionary<string, string[]> Transitions = new()
    {
        [OrderStatusNames.Pending] = [OrderStatusNames.Scheduled, OrderStatusNames.Diagnosed, OrderStatusNames.Cancelled, OrderStatusNames.NoShow],
        [OrderStatusNames.Scheduled] = [OrderStatusNames.UnderReview, OrderStatusNames.Cancelled, OrderStatusNames.NoShow],
        [OrderStatusNames.UnderReview] = [OrderStatusNames.Diagnosed, OrderStatusNames.Cancelled],
        [OrderStatusNames.Diagnosed] = [OrderStatusNames.AwaitingApproval, OrderStatusNames.Cancelled],
        // Si el cliente rechaza la factura, el jefe de taller revisa el diagnóstico y se genera otra.
        [OrderStatusNames.AwaitingApproval] = [OrderStatusNames.AwaitingPayment, OrderStatusNames.UnderReview, OrderStatusNames.Cancelled],
        [OrderStatusNames.AwaitingPayment] = [OrderStatusNames.InProgress, OrderStatusNames.Cancelled],
        [OrderStatusNames.InProgress] = [OrderStatusNames.Completed],
        [OrderStatusNames.Completed] = [OrderStatusNames.Delivered],
        [OrderStatusNames.Delivered] = [],
        [OrderStatusNames.Cancelled] = [],
        [OrderStatusNames.NoShow] = [],
    };

    public static IReadOnlyCollection<string> Statuses => Transitions.Keys;

    public static bool CanMove(string from, string to) =>
        Transitions.TryGetValue(from, out var targets) && targets.Contains(to);
}
