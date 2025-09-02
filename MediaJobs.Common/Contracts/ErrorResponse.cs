namespace MediaJobs.Common.Contracts;
public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string? StatusPhrase { get; set; }
    public List<string> Errors { get; } = [];
    public string Timestamp { get; private set; } = DateTime.Now.ToString("G");
}
