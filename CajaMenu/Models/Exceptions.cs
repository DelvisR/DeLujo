using System.Runtime.Serialization;

namespace CajaMenu.Models;

[Serializable]
public class CajaException : Exception
{
    public CajaException()
    {
    }

    public CajaException(string message)
        : base(message)
    {
    }

    public CajaException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    protected CajaException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }
}