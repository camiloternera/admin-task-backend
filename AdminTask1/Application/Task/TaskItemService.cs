namespace AdminTask.Application.Task
{
    using AdminTask.Application.Common;
    using AdminTask.Domain.Entities;
    using AdminTask.DTOs.Task.Requests;
    using AdminTask.DTOs.Task.Responses;
    using AdminTask.Interfaces.TaskItem;

    /// <summary>
    ///     Servicio para la gestion de tareas.
    /// </summary>
    public class TaskItemService : ITaskItemService
    {
        private readonly ITaskItemRepository _taskItemRepository;

        /// <summary>
        ///     Inicializa una nueva instancia de la clase <see cref="TaskItemService"/>.
        /// </summary>
        /// <param name="taskItemRepository"> Repositorio de tareas.</param>
        public TaskItemService(ITaskItemRepository taskItemRepository)
        {
            _taskItemRepository = taskItemRepository;
        }

        /// <inheritdoc/>
        public async Task<Result<GetAllDataTaskDto>> CreateTask(CreateTaskRequestDto request)
        {
            if (string.IsNullOrEmpty(request.Title))
            {
                return Result<GetAllDataTaskDto>.Failure("Title cannot be empty", (int)ErrorTypeEnm.BadRequest);
            }

            var newTask = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                Status = (byte)TaskStatusEnm.Pending,
                DueDate = request.DueDate,
            };

            await _taskItemRepository.AddTaskItemAsync(newTask);

            var result = new GetAllDataTaskDto(
                newTask.Id,
                newTask.Title,
                newTask.Description,
                (byte)newTask.Status,
                newTask.DueDate,
                newTask.CreatedAt,
                newTask.UpdatedAt
            );

            return Result<GetAllDataTaskDto>.Success(result);
        }
    }
}
