using IdeaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace IdeaApi.Data;

public class IdeaStoreContext(DbContextOptions<IdeaStoreContext>options)
:DbContext(options)
{
    public DbSet<Roles>Roles=>Set<Roles>();
    public DbSet<Approver>Approvers=>Set<Approver>();
    public DbSet<Rights>Rights=>Set<Rights>();
}