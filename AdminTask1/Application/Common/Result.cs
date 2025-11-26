namespace AdminTask.Application.Common
{
    /// <summary>
    ///     Resultado de una operacion, que puede ser exitosa o fallida.
    /// </summary>
    /// <typeparam name="T"> Tipo del valor devuelto en caso de exito.</typeparam>
    public sealed class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public string? ErrorMessage { get; }
        public int ErrorType { get; }

        /// <summary>
        ///     Inicializa una nueva instancia de la clase <see cref="Result{T}"/>.
        /// </summary>
        /// <param name="isSuccess"> Indica si la operacion fue exitosa.</param>
        /// <param name="value"> Valor devuelto en caso de exito.</param>
        /// <param name="errorMessage"> Mensaje de error en caso de fallo.</param>
        /// <param name="errorType"> Tipo de error en caso de fallo.</param>
        private Result(bool isSuccess, T? value, string? errorMessage, int errorType)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorMessage = errorMessage;
            ErrorType = errorType;
        }

        /// <summary>
        ///     Metodo estatico para crear un resultado exitoso.
        /// </summary>
        /// <param name="value"> Valor devuelto en caso de exito.</param>
        /// <returns> Resultado exitoso.</returns>
        public static Result<T> Success(T value) => new(true, value, null, (int)ErrorTypeEnm.Success);

        /// <summary>
        ///     Metodo estatico para crear un resultado fallido.
        /// </summary>
        /// <param name="errorMessage"> Mensaje de error en caso de fallo.</param>
        /// <param name="errorType"> Tipo de error en caso de fallo.</param>
        /// <returns> Resultado fallido.</returns>
        public static Result<T> Failure(string? errorMessage, int errorType) => new(false, default, errorMessage, errorType);
    }
}
