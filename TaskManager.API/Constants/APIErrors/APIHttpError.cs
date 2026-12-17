using System.Net;

namespace TaskManager.API.Constants.APIErrors;

public sealed record APIHttpError(HttpStatusCode StatusCode, string Code, string Message);
