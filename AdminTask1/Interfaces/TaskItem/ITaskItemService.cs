namespace AdminTask.Interfaces.TaskItem
{
    using AdminTask.Application.Common;
    using AdminTask.DTOs.Task.Requests;
    using AdminTask.DTOs.Task.Responses;

    /// <summary>
    ///     Interfaz de los servicios de la tarea
    /// </summary>
    public interface ITaskItemService
    {
        /// <summary>
        ///     Crea una nueva tarea
        /// </summary>
        /// <param name="request"> Datos para crear la tarea </param>
        /// <returns> Resultado de la operacion </returns>
        Task<Result<GetAllDataTaskDto>> CreateTask(CreateTaskRequestDto request);
    }
}
