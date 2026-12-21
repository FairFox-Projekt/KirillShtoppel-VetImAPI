namespace VetImAPI.Exceptions;

//Не найдено (404)
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

//Бизнес-правило (400)
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}

//Конфликт (409)
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
