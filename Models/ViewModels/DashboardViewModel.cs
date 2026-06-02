namespace MiProyectoMVC.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalUsuariosActivos { get; set; }

        public int TotalActivos { get; set; }

        public int TotalActivosAsignados { get; set; }

        public int TotalActivosDisponibles { get; set; }

        public int TotalActivosMantenimiento { get; set; }

        public int TotalActivosPerdidos { get; set; }

        public int TotalActivosDadosDeBaja { get; set; }

        public int TotalActasGeneradas { get; set; }

        public int TotalAsignacionesSinActa { get; set; }

        public int TotalUsuariosConActivos { get; set; }

        public int TotalUsuariosSinActivos { get; set; }

        public List<DashboardConteoItem> ActivosPorTipo { get; set; } = new();

        public List<DashboardConteoItem> ActivosPorEstado { get; set; } = new();

        public List<DashboardUltimaActaItem> UltimasActas { get; set; } = new();

        public List<DashboardUltimaEntregaItem> UltimasEntregas { get; set; } = new();
    }

    public class DashboardConteoItem
    {
        public string Nombre { get; set; } = string.Empty;

        public int Cantidad { get; set; }
    }

    public class DashboardUltimaActaItem
    {
        public string NumeroActa { get; set; } = string.Empty;

        public DateTime FechaActa { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public string Documento { get; set; } = string.Empty;

        public string EstadoActa { get; set; } = string.Empty;
    }

    public class DashboardUltimaEntregaItem
    {
        public string CodigoActivo { get; set; } = string.Empty;

        public string TipoActivo { get; set; } = string.Empty;

        public string NombreActivo { get; set; } = string.Empty;

        public string Usuario { get; set; } = string.Empty;

        public DateTime FechaEntrega { get; set; }

        public string EstadoAsignacion { get; set; } = string.Empty;

        public string? ActaEntrega { get; set; }
    }
}