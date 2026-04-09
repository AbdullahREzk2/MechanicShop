namespace MechanicShop.Domain.Abstractions.Results;
public readonly record struct Error
{
    private Error(string code,string message,ErrorKind type)
    {
        Code = code;
        Message = message;
        Type = type;
    }
    public string Code { get;}
    public string Message { get;}
    public ErrorKind Type { get;}

    public static Error Failure(string code = nameof(Failure),string message = "General Failure.") 
        =>new (code,message,ErrorKind.Failure);

    public static Error Unexpected(string code = nameof(Unexpected),string message = "Unexpected Errpr.") 
        =>new (code,message,ErrorKind.Failure);

    public static Error Validation(string code = nameof(Validation),string message = "Validation Error.") 
        =>new (code,message,ErrorKind.Failure);

    public static Error Conflict(string code = nameof(Conflict),string message = "Conflict Error.") 
        =>new (code,message,ErrorKind.Failure);

    public static Error NotFound(string code = nameof(NotFound),string message = "Not Found Error.") 
        =>new (code,message,ErrorKind.Failure);

    public static Error Unauthorized(string code = nameof(Unauthorized),string message = "Unauthorized Error.") 
        =>new (code,message,ErrorKind.Failure);

    public static Error Forbidden(string code = nameof(Forbidden),string message = "Forbidden Error.") 
        =>new (code,message,ErrorKind.Failure);

    public static Error Create(int type,string code,string description) 
        =>new (code,description,(ErrorKind)type);
}
