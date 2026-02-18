using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shared.Models;

namespace AuthServer.Persistence.Context;

public class IdentityDbContext(DbContextOptions<IdentityDbContext> options) :IdentityDbContext<ApplicationUser>(options);