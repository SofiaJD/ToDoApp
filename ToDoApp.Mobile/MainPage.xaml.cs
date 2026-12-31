
using ToDoApp.Mobile.Models;
using ToDoApp.Mobile.Services;

namespace ToDoApp.Mobile;

public partial class MainPage : ContentPage
{
    private readonly TareaService _tareaService;

    private List<Tarea> _tareas = new();

    private int? _tareaIdEnEdicion;

    public MainPage(TareaService tareaService)
    {
        InitializeComponent();

        _tareaService = tareaService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarTareasAsync();
    }

    // CONSULTAR TAREAS
    private async Task CargarTareasAsync()
    {
        try
        {
            _tareas = await _tareaService.ObtenerTareasAsync();

            cvTareas.ItemsSource = null;
            cvTareas.ItemsSource = _tareas;

            ActualizarResumen();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                $"No fue posible obtener las tareas.\n\n{ex.Message}",
                "Aceptar"
            );
        }
    }

    // ACTUALIZAR CONTADORES
    private void ActualizarResumen()
    {
        lblTotal.Text = _tareas.Count.ToString();

        lblCompletadas.Text = _tareas
            .Count(t => t.Completada)
            .ToString();
    }

    // REGISTRAR Y ACTUALIZAR
    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitulo.Text))
        {
            await DisplayAlertAsync(
                "Validación",
                "Debes escribir el título de la tarea.",
                "Aceptar"
            );

            return;
        }

        var tarea = new Tarea
        {
            Titulo = txtTitulo.Text.Trim(),
            Descripcion = txtDescripcion.Text?.Trim(),
            Completada = false
        };

        try
        {
            bool resultado;

            if (_tareaIdEnEdicion.HasValue)
            {
                tarea.Id = _tareaIdEnEdicion.Value;

                var tareaOriginal = _tareas.FirstOrDefault(
                    t => t.Id == tarea.Id
                );

                if (tareaOriginal == null)
                    return;

                tarea.FechaCreacion = tareaOriginal.FechaCreacion;
                tarea.Completada = tareaOriginal.Completada;
                tarea.FechaVencimiento = tareaOriginal.FechaVencimiento;

                resultado = await _tareaService.ActualizarTareaAsync(tarea);
            }
            else
            {
                resultado = await _tareaService.CrearTareaAsync(tarea);
            }

            if (!resultado)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No fue posible guardar la tarea.",
                    "Aceptar"
                );

                return;
            }

            LimpiarFormulario();

            await CargarTareasAsync();

            await DisplayAlertAsync(
                "Correcto",
                "La operación se realizó correctamente.",
                "Aceptar"
            );
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "Aceptar");
        }
    }

    // CARGAR TAREA PARA EDITAR
    private async void OnEditarClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.CommandParameter is not int id)
            return;

        var tarea = _tareas.FirstOrDefault(t => t.Id == id);

        if (tarea == null)
            return;

        _tareaIdEnEdicion = tarea.Id;

        txtTitulo.Text = tarea.Titulo;
        txtDescripcion.Text = tarea.Descripcion;

        lblFormulario.Text = "Editar tarea";
        btnGuardar.Text = "Guardar cambios";
        btnCancelar.IsVisible = true;

        await Task.CompletedTask;
    }

    // CANCELAR EDICIÓN
    private void OnCancelarClicked(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        txtTitulo.Text = string.Empty;
        txtDescripcion.Text = string.Empty;

        _tareaIdEnEdicion = null;

        lblFormulario.Text = "Nueva tarea";
        btnGuardar.Text = "Agregar tarea";
        btnCancelar.IsVisible = false;
    }

    // CAMBIAR ESTADO
    private async void OnEstadoClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.CommandParameter is not int id)
            return;

        var tarea = _tareas.FirstOrDefault(t => t.Id == id);

        if (tarea == null)
            return;

        tarea.Completada = !tarea.Completada;

        try
        {
            bool resultado = await _tareaService.ActualizarTareaAsync(tarea);

            if (!resultado)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No fue posible cambiar el estado de la tarea.",
                    "Aceptar"
                );

                return;
            }

            await CargarTareasAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Aceptar");
        }
    }

    // ELIMINAR TAREA
    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.CommandParameter is not int id)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Eliminar tarea",
            "¿Estás seguro de que deseas eliminar esta tarea?",
            "Eliminar",
            "Cancelar"
        );

        if (!confirmar)
            return;

        try
        {
            bool resultado = await _tareaService.EliminarTareaAsync(id);

            if (!resultado)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No fue posible eliminar la tarea.",
                    "Aceptar"
                );

                return;
            }

            if (_tareaIdEnEdicion == id)
                LimpiarFormulario();

            await CargarTareasAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "Aceptar");
        }
    }

    // ACTUALIZAR LISTADO
    private async void OnActualizarClicked(object sender, EventArgs e)
    {
        await CargarTareasAsync();
    }
}
