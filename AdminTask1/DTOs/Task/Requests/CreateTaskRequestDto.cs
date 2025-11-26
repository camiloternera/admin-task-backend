namespace AdminTask.DTOs.Task.Requests
{
    /// <summary>
    ///     Datos de entrada para la creacion de una nueva tarea.
    /// </summary>
    /// <param name="Title"> Titulo de la tarea.</param>
    /// <param name="Description"> Descripcion de la tarea.</param>
    /// <param name="DueDate"> Fecha de vencimiento de la tarea.</param>
    public sealed record CreateTaskRequestDto(
        string Title,
        string? Description,
        DateTime? DueDate
    );
}
