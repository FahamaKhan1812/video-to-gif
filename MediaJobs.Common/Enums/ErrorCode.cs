namespace MediaJobs.Common.Enums;
public enum ErrorCode
{
    NotFound = 404,
    ServerError = 500,

    InvalidModelSelection = 100,
    InvalidRequest = 102,
    ValidationError = 101,

    Ok = 200,
    IdentityUserAlreadyExists = 201,
    IdentityCreationFailed = 202,
    IdentityUserNotFound = 203,
    IncorrectPassword = 204,
    TokenExpired = 205,
    UserLocked = 206,
    InvalidCredentials = 207,
    InvalidToken = 208,
    UserNotAllowed = 300,
    UnAuthorizedAccountRemoval = 306,

    UnknownError = 999
}
