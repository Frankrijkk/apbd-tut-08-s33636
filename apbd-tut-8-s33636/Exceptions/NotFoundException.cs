using System.Transactions;

namespace apbd_tut_8_s33636.Exceptions;

public class NotFoundException : Exception 
{
    public NotFoundException(string message) : base(message)
    {

    }
}