using MediaJobs.Common.Enums;

namespace MediaJobs.Common.Models;
public class Error
{
    public ErrorCode Code { get; set; }
    public string ErrorMessage { get; set; } = "";
}
