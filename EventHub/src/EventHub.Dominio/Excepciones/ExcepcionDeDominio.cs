namespace EventHub.Dominio.Excepciones;

public abstract class ExcepcionDeDominio : Exception
{
    public string Code { get; }
    public int HttpStatus { get; }

    protected ExcepcionDeDominio(string code, string message, int httpStatus = 400) : base(message)
    {
        Code = code;
        HttpStatus = httpStatus;
    }
}