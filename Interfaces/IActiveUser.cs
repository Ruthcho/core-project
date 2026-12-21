using dotnet.Models;
using Microsoft.AspNetCore.Http;


namespace dotnet.Interfaces
{
    public interface IActiveUser
    {
        User ActiveUser { get; }
    }
}