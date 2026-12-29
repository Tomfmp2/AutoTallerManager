using Domain.Constants;
using Domain.Rules;

namespace AutoTaller.Tests.Unit;

public class OrderWorkflowTests
{
    [Fact]
    public void El_recorrido_normal_va_de_la_cita_a_la_entrega()
    {
        string[] path =
        [
            OrderStatusNames.Pending, OrderStatusNames.Scheduled, OrderStatusNames.UnderReview, OrderStatusNames.Diagnosed,
            OrderStatusNames.AwaitingApproval, OrderStatusNames.AwaitingPayment, OrderStatusNames.InProgress,
            OrderStatusNames.Completed, OrderStatusNames.Delivered
        ];

        Assert.All(path.Zip(path.Skip(1)), step => Assert.True(OrderWorkflow.CanMove(step.First, step.Second)));
    }

    [Theory]
    [InlineData(OrderStatusNames.Pending, OrderStatusNames.UnderReview)] // sin cita confirmada no hay diagnóstico del mecánico
    [InlineData(OrderStatusNames.AwaitingApproval, OrderStatusNames.InProgress)] // sin aprobación no hay pago
    [InlineData(OrderStatusNames.InProgress, OrderStatusNames.Cancelled)] // lo pagado ya no se cancela
    [InlineData(OrderStatusNames.Completed, OrderStatusNames.InProgress)]
    [InlineData("EnEsperaPiezas", OrderStatusNames.InProgress)] // estado de una versión anterior
    public void No_se_pueden_saltar_pasos(string current, string target) =>
        Assert.False(OrderWorkflow.CanMove(current, target));

    [Theory]
    [InlineData(OrderStatusNames.Delivered)]
    [InlineData(OrderStatusNames.Cancelled)]
    [InlineData(OrderStatusNames.NoShow)]
    public void Una_orden_cerrada_no_se_vuelve_a_abrir(string closed) =>
        Assert.All(OrderWorkflow.Statuses, target => Assert.False(OrderWorkflow.CanMove(closed, target)));
}
