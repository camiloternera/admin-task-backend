namespace AdminTask.DTOs.Task.Responses
{
    /// <summary>
    ///     Datos de salida para una tarea.
    /// </summary>
    /// <param name="Id">Identificador unico de la tarea.</param>
    /// <param name="Title">Titulo de la tarea.</param>
    /// <param name="Description">Descripcion de la tarea.</param>
    /// <param name="Status">Estado de la tarea.</param>
    /// <param name="DueDate">Fecha de vencimiento de la tarea.</param>
    /// <param name="CreatedAt">Fecha de creacion de la tarea.</param>
    /// <param name="UpdatedAt">Fecha de ultima actualizacion de la tarea.</param>
    public sealed record GetAllDataTaskDto(
        int Id,
        string Title,
        string? Description,
        byte Status,
        DateTime? DueDate,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
