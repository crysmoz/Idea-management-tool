using IdeaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace IdeaApi.Data;


public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope=app.Services.CreateScope();
        var dbContext=scope.ServiceProvider.GetRequiredService<IdeaStoreContext>();
        dbContext.Database.Migrate();
    }
    public static void AddIdeaStoreDb(this WebApplicationBuilder builder)
    {
        var connString=builder.Configuration.GetConnectionString("IdeaStore");
        builder.Services.AddScoped<IdeaStoreContext>();
        builder.Services.AddSqlite<IdeaStoreContext>(
            connString,
            optionsAction:options=>options.UseSeeding((context,_)=>
            {
                if(!context.Set<Roles>().Any())
                {
                    context.Set<Roles>().AddRange(
                        new Roles {Type="Developer"},
                        new Roles {Type="Manager"},
                        new Roles {Type="QA"},
                        new Roles {Type="Product Manager"}
                    );
                    context.SaveChanges();
                }
                if(!context.Set<Approver>().Any())
                {
                    context.Set<Approver>().AddRange(
                        new Approver {Name="Tommy Vercetti",RoleId=2,RightsId=1},
                        new Approver {Name="Michael",RoleId=1,RightsId=1},
                        new Approver {Name="Trevor",RoleId=3,RightsId=1},
                        new Approver {Name="CJ",RoleId=4,RightsId=1}

                    );
                    context.SaveChanges();
                }
                if(!context.Set<Rights>().Any())
                {
                    context.Set<Rights>().AddRange(
                        new Rights {rights="Approve/Unapprove/CRUD"},
                        new Rights {rights="CRUD"},
                        new Rights {rights="Read Only"}


                    );
                    context.SaveChanges();
                }
            })
        );
    }
}