using Microsoft.AspNetCore.Mvc;
using apbd_cw7_git_s33735.Data;
using apbd_cw7_git_s33735.Service;

namespace apbd_cw7_git_s33735.Controllers;

[Serializable]
internal class NotFoundException : Exception
{
    public NotFoundException()
    {
    }

    public NotFoundException(string? message) : base(message)
    {
    }

    public NotFoundException(string? message, Exception? innerException) : base(message, innerException)
    {
        
    }
}