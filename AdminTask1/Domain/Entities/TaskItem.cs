namespace AdminTask.Domain.Entities
{
    /// <summary>
    ///     Enumeracion que representa el estado de una tarea.
    /// </summary>
    public enum TaskStatusEnm : byte
    {
        /// <summary>
        ///     Estado pendiente.
        /// </summary>
        Pending = 0,

        /// <summary>
        ///     Estado en progreso.
        /// </summary>
        InProgress = 1,

        /// <summary>
        ///     Estado completado.
        /// </summary>
        Completed = 2
    }

    /// <summary>
    ///     Tabla de entidad que representa una tarea.
    /// </summary>
    public sealed class TaskItem
    {
        /// <summary>
        ///     Identificador unico de la tarea.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Titulo de la tarea.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        ///     Descripcion de la tarea.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        ///     Estado de la tarea.
        /// </summary>
        public TaskStatusEnm Status { get; set; } = TaskStatusEnm.Pending;

        /// <summary>
        ///     Fecha de vencimiento de la tarea.
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        ///     Fecha de creacion de la tarea.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        ///     Fecha de ultima actualizacion de la tarea.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
