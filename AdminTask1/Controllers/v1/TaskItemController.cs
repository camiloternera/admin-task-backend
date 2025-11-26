namespace AdminTask.Controllers.v1
{
    using AdminTask.Application.Common;
    using AdminTask.DTOs.Task.Requests;
    using AdminTask.DTOs.Task.Responses;
    using AdminTask.Interfaces.TaskItem;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    ///     Controlador para la gestion de tareas.
    /// </summary>
    /// <param name="taskItemService"> Servicio para la gestion de tareas.</param>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TaskItemController(ITaskItemService taskItemService) : ControllerBase
    {
        private readonly ITaskItemService _taskItemService = taskItemService;

        /// <summary>
        ///     Metodo para crear una nueva tarea.
        /// </summary>
        /// <param name="request"> Solicitud para crear una nueva tarea.</param>
        /// <returns> Resultado de la creacion de la tarea.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateTask(CreateTaskRequestDto request)
        {
            var r = await _taskItemService.CreateTask(request);
            if (!r.IsSuccess)
            {
                // Traducimos el ErrorType a StatusCode
                return r.ErrorType switch
                {
                    (int)ErrorTypeEnm.NotFound =>
                        NotFound(Result<GetAllDataTaskDto>.Failure(r.ErrorMessage ?? "Not found", (int)r.ErrorType)),

                    (int)ErrorTypeEnm.ValidationError =>
                        BadRequest(Result<GetAllDataTaskDto>.Failure(r.ErrorMessage ?? "Validation error", (int)r.ErrorType)),

                    (int)ErrorTypeEnm.BadRequest =>
                        BadRequest(Result<GetAllDataTaskDto>.Failure(r.ErrorMessage ?? "Bad request", (int)r.ErrorType)),

                    _ =>
                        StatusCode(StatusCodes.Status500InternalServerError,
                            Result<GetAllDataTaskDto>.Failure(r.ErrorMessage ?? "Unexpected error", (int)ErrorTypeEnm.InternalServerError))
                };
            }

            return Ok(r);
        }
    }
}
