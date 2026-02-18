using AuthServer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthServer.Application.Interfaces.Context;

public interface IApplicationContext
{
    DbSet<Product> Products { get; set; }
}