namespace Domain.Constants;

public static class OrderStatusNames
{
    public const string Pending = "Pendiente";
    public const string Scheduled = "Programada";
    public const string UnderReview = "EnRevision";
    public const string Diagnosed = "DiagnosticoCompletado";
    public const string AwaitingApproval = "EsperandoAprobacionCliente";
    public const string AwaitingPayment = "EsperandoPago";
    public const string InProgress = "EnProceso";
    public const string Completed = "Completada";
    public const string Delivered = "Entregada";
    public const string Cancelled = "Cancelada";
    public const string NoShow = "Incumplimiento";

    /// <summary>Nombre del estado como lo lee una persona.</summary>
    public static string Label(string status) => status switch
    {
        UnderReview => "En revisión",
        Diagnosed => "Diagnóstico completado",
        AwaitingApproval => "Esperando aprobación del cliente",
        AwaitingPayment => "Esperando pago",
        InProgress => "En proceso",
        _ => status,
    };
}
