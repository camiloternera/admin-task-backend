namespace AdminTask.Application.Common
{
    /// <summary>
    ///     Enumeracion de tipos de errores estandarizados.
    /// </summary>
    public enum ErrorTypeEnm : int
    {
        Success = 200,
        NotFound = 401,
        Conflict = 403,
        BadRequest = 404,
        ValidationError = 405,
        InternalServerError = 500
    }
}
