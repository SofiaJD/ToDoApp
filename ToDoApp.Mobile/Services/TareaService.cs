using System.Net.Http.Json;
using ToDoApp.Mobile.Models;

namespace ToDoApp.Mobile.Services;

public class TareaService
{
    private readonly HttpClient _httpClient;

    public TareaService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Tarea>> ObtenerTareasAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Tarea>>("tareas")
               ?? new List<Tarea>();
    }

    public async Task<Tarea?> ObtenerTareaAsync(int id)
    {
        var response = await _httpClient.GetAsync($"tareas/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Tarea>();
    }

    public async Task<bool> CrearTareaAsync(Tarea tarea)
    {
        var response = await _httpClient.PostAsJsonAsync("tareas", tarea);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ActualizarTareaAsync(Tarea tarea)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"tareas/{tarea.Id}", tarea);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> EliminarTareaAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"tareas/{id}");

        return response.IsSuccessStatusCode;
    }
}
