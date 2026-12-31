using SQLite;
using ToDoApp.Mobile.Models;

namespace ToDoApp.Mobile.Services;

public class TareaService
{
    private readonly SQLiteAsyncConnection _database;
    private readonly Lazy<Task> _inicializacion;

    public TareaService()
    {
        var ruta = Path.Combine(
            FileSystem.AppDataDirectory,
            "ToDoApp.db3"
        );

        _database = new SQLiteAsyncConnection(ruta);

        _inicializacion = new Lazy<Task>(
            async () => await _database.CreateTableAsync<Tarea>()
        );
    }

    private Task InicializarAsync()
    {
        return _inicializacion.Value;
    }

    public async Task<List<Tarea>> ObtenerTareasAsync()
    {
        await InicializarAsync();

        return await _database.Table<Tarea>()
            .OrderByDescending(t => t.FechaCreacion)
            .ToListAsync();
    }

    public async Task<Tarea?> ObtenerTareaAsync(int id)
    {
        await InicializarAsync();

        return await _database.FindAsync<Tarea>(id);
    }

    public async Task<bool> CrearTareaAsync(Tarea tarea)
    {
        await InicializarAsync();

        tarea.FechaCreacion = DateTime.Now;

        return await _database.InsertAsync(tarea) > 0;
    }

    public async Task<bool> ActualizarTareaAsync(Tarea tarea)
    {
        await InicializarAsync();

        return await _database.UpdateAsync(tarea) > 0;
    }

    public async Task<bool> EliminarTareaAsync(int id)
    {
        await InicializarAsync();

        return await _database.DeleteAsync<Tarea>(id) > 0;
    }
}