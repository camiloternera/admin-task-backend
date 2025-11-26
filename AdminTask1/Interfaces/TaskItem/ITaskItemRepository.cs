namespace AdminTask.Interfaces.TaskItem
{
    using AdminTask.Domain.Entities;

    /// <summary>
    ///     Interfaz para el repositorio de tareas.
    /// </summary>
    public interface ITaskItemRepository
    {
        /// <summary>
        ///     Obtiene todas las tareas, opcionalmente filtradas por estado.
        /// </summary>
        /// <param name="status"> Estado de la tarea para filtrar (opcional).</param>
        /// <param name="ct"> Token de cancelación.</param>
        /// <returns> Lista de tareas.</returns>
        Task<IReadOnlyList<TaskItem>> GetAllTaskItemAsync(TaskStatusEnm? status, CancellationToken ct = default);

        /// <summary>
        ///     Obtene una tarea por su ID.
        /// </summary>
        /// <param name="id"> ID de la tarea.</param>
        /// <param name="ct"> Token de cancelación.</param>
        /// <returns> La tarea si se encuentra, de lo contrario null.</returns>
        Task<TaskItem?> GetTaskItemByIdAsync(int id, CancellationToken ct = default);

        /// <summary>
        ///     Crea una nueva tarea.
        /// </summary>
        /// <param name="task"> La tarea a crear.</param>
        /// <param name="ct"> Token de cancelación.</param>
        /// <returns> Tarea creada.</returns>
        Task<TaskItem> AddTaskItemAsync(TaskItem task, CancellationToken ct = default);

        /// <summary>
        ///     Actualiza una tarea existente.
        /// </summary>
        /// <param name="task"> La tarea a actualizar.</param>
        /// <param name="ct"> Token de cancelación.</param>
        /// <returns> Tarea actualizada.</returns>
        Task UpdateTaskItemAsync(TaskItem task, CancellationToken ct = default);

        /// <summary>
        ///     Elimina una tarea.
        /// </summary>
        /// <param name="task"> La tarea a eliminar.</param>
        /// <param name="ct"> Token de cancelación.</param>
        /// <returns> Tarea eliminada.</returns>
        Task DeleteTaskItemAsync(TaskItem task, CancellationToken ct = default);
    }
}
