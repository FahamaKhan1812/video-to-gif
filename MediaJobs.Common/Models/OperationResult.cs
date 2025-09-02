using MediaJobs.Common.Enums;

namespace MediaJobs.Common.Models;
public class OperationResult<T>
{
    public T? Data { get; set; } = default;
    public bool IsError { get; private set; } = false;
    public List<Error> Errors { get; } = [];

    /// <summary>
    /// Adds an error to the Error list and sets the IsError flag to true
    /// </summary>
    /// <param name="code"></param>
    /// <param name="message"></param>
    public void AddError(ErrorCode code, string message)
    {
        HandleError(code, message);
    }

    #region Private methods

    private void HandleError(ErrorCode code, string message)
    {
        IsError = true;
        Errors.Add(new Error { Code = code, ErrorMessage = message });
    }

    #endregion
}