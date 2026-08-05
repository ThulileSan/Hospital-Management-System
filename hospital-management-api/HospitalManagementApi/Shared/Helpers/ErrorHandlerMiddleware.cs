using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using HospitalManagement.Domain.Common.Exceptions;
using Microsoft.Data.SqlClient;

namespace HospitalManagementApi.Shared.Helpers
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private string _exceptionMessage = string.Empty;

        public ErrorHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {
                var response = context.Response;
                response.ContentType = "application/json";

                response.StatusCode = error switch
                {
                    NotFoundException => (int)HttpStatusCode.NotFound,
                    KeyNotFoundException => (int)HttpStatusCode.NotFound,
                    ReverseMapException => (int)HttpStatusCode.ExpectationFailed,
                    ValidationException => (int)HttpStatusCode.BadRequest,
                    AppointmentConflictException => (int)HttpStatusCode.Conflict,
                    BusinessRuleViolationException => (int)HttpStatusCode.Conflict,
                    UnauthorizeException => (int)HttpStatusCode.Unauthorized,
                    AppException => (int)HttpStatusCode.InternalServerError,
                    _ => (int)HttpStatusCode.InternalServerError
                };

                if (error.InnerException is SqlException dupEx && (dupEx.Number == 2627 || dupEx.Number == 2601))
                {
                    var regex = new Regex(@"object '(?<ObjectName>.+?)' with unique index '(?<IndexName>.+?)'. The duplicate key value is \((?<DuplicateValue>.+?)\)\.");
                    var match = regex.Match(error.InnerException.Message);
                    if (match.Success)
                    {
                        _exceptionMessage = $"Cannot insert duplicate. Value '{match.Groups["DuplicateValue"].Value}' already exists";
                    }
                    else
                    {
                        var pattern = new Regex(@"Violation of (?:UNIQUE|PRIMARY|FOREIGN|CHECK|DEFAULT)? ?KEY? constraint '(?<ObjectName>.+?)'.*?object 'dbo\\.([^']+)'.*?The duplicate key value is \((?<DuplicateValue>.+?)\)");
                        var matchedViolation = pattern.Match(error.InnerException.Message);
                        if (matchedViolation.Success)
                        {
                            _exceptionMessage = $"Cannot insert duplicate. Value '{matchedViolation.Groups["DuplicateValue"].Value}' already exists";
                        }
                    }
                }
                else if (error.InnerException is SqlException fkEx && fkEx.Number == 547)
                {
                    var regex = new Regex(@"The\s+(?<ActionName>INSERT|UPDATE|DELETE)\s+statement\s+conflicted\s+with\s+the\s+(?<ConflictReason>CHECK|REFERENCE|UNIQUE|FOREIGN KEY)\s+constraint\s+""(?<ConstraintName>[^""]+)""\.\s+The\s+conflict\s+occurred\s+in\s+database\s+""(?<Database>[^""]+)"",\s+table\s+""(?<Table>[^""]+)"",\s+column\s+'(?<Column>[^']+)'", RegexOptions.IgnoreCase);
                    var match = regex.Match(error.InnerException.Message);
                    if (match.Success)
                    {
                        if (match.Groups["ActionName"].Value == "INSERT" && match.Groups["ConflictReason"].Value == "FOREIGN KEY")
                        {
                            _exceptionMessage = $"Cannot insert into table because foreign key provided for table {match.Groups["Table"].Value} doesn't exist";
                        }
                        else
                        {
                            _exceptionMessage = $"{match.Groups["ActionName"].Value} cannot be performed, {match.Groups["ConflictReason"].Value} constraint with value: '{match.Groups["ConstraintName"].Value}'";
                        }
                    }
                }
                else if (error.InnerException is SqlException truncEx && truncEx.Number == 2628)
                {
                    var regex = new Regex(@"'[^']*'", RegexOptions.IgnoreCase);
                    var match = regex.Match(error.InnerException.Message);
                    if (match.Success)
                    {
                        var columnName = match.NextMatch().Value.Replace("'", string.Empty);
                        var truncatedVal = match.NextMatch().NextMatch().Value.Replace("'", string.Empty);
                        _exceptionMessage = $"Value for {columnName} has exceeded the max length of {truncatedVal?.Count()}";
                    }
                }
                else
                {
                    _exceptionMessage = error.Message;
                }

                var result = JsonSerializer.Serialize(new { message = _exceptionMessage });
                await response.WriteAsync(result);
            }
        }
    }
}
