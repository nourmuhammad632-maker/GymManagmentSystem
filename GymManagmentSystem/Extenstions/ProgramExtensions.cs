using GymManagmentSystem.Contexts;
using GymManagmentSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Extenstions
{
    public  static class ProgramExtensions
    {
        public async static Task MigrateAndSeedAsync(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();//you hold the contaiter all needed objects
            //create di scop manually
            //explict injection
            var dbContext = scope.ServiceProvider.GetRequiredService<GymContextDb>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pending = (await dbContext.Database.GetPendingMigrationsAsync());
            if (pending.Count() > 0)
            {
                logger.LogInformation($"Apply Pending Migration with count {pending.Count()}");
                await dbContext.Database.MigrateAsync();
            }


            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            var folderSeedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            await GymDataSeeding.SeedAsync(dbContext, folderSeedPath, logger);
        }

    }
}
