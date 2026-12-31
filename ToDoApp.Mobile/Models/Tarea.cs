using SQLite;

namespace ToDoApp.Mobile.Models;

[Table("Tareas")]
public class Tarea
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Titulo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public bool Completada { get; set; }
}