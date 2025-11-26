namespace AdminTask.DTOs.Task.Requests
{
    /// <summary>
    ///     Datos de entrada para la actualizacion de una tarea.
    /// </summary>
    /// <param name="Title"> Titulo de la tarea.</param>
    /// <param name="Description"> Descripcion de la tarea.</param>
    /// <param name="Status"> Estado de la tarea.</param>
    /// <param name="DueDate"> Fecha de vencimiento de la tarea.</param>
    public sealed record UpdateTaskRequestDto(
        string Title,
        string? Description,
        byte Status,
        DateTime? DueDate
    );
}
