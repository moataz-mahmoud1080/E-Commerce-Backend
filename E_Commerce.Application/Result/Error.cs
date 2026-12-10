using System.Security.Principal;

namespace E_Commerce.Application.Result
{
    public sealed record Error (string Code, string Message , ErrorType type = ErrorType.Failure)
    {
        public static Error Failure (string code = "General.Failure", string message ="A General Failure Has Been Occured") 
            => new(code,message, ErrorType.Failure);
        public static Error Validation(string code = "General.Validation", string message = "A General Validation Has Been Occured") 
            => new(code,message, ErrorType.Validation);
        public static Error NotFound(string code = "General.NotFound", string message ="The Reqeste Resoure Is Not Found") 
            => new(code,message, ErrorType.NotFound);
        public static Error Conflict(string code = "General.Conflict", string message = "A General Conflict Was Occured") 
            => new(code,message, ErrorType.Conflict);
        public static Error Unauthorized(string code = "General.Unauthorized", string message = "Access Is Dein") 
            => new(code,message, ErrorType.Unauthorized);
        public static Error Forbidden(string code = "General.Forbidden", string message = "The  Operation Is Forbidden") 
            => new(code,message, ErrorType.Forbidden);
        public static Error InvalidCredentials(string code = "General.InvalidCredentials", string message = "The Provided Credentials as")
            => new (code,message, ErrorType.InvalidCredentials);


    }
}