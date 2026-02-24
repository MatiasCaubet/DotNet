namespace EventHub.Aplicacion.DTOs.Eventos;

public sealed class EventoQuery
{
    public int Pagina { get; set; } = 1;
    public int TamanioPagina { get; set; } = 10;
    public string? Buscar { get; set; }
    public string? Lugar { get; set; }
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public string SortBy { get; set; } = "fechaHoraInicio";
    public string SortDir { get; set; } = "asc";
}
