using GymManagmentSystem.Contexts;
using GymManagmentSystem.DataSeeding;
using GymManagmentSystem.Extenstions;
using GymManagmentSystem.ModelServices;
using GymManagmentSystem.Profiles;
using GymManagmentSystem.Repositeries;
using GymManagmentSystem.Repsoitories.Contract;
using GymManagmentSystem.Service.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddDbContext<GymContextDb>(options=>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
                
                );
           
            builder.Services.AddScoped<IMembershipRepository, MemberShipRepository>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddAutoMapper(mapper=>mapper.AddProfile(new MappingProfile()));
            //builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();

            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();

            var app = builder.Build();
            await app.MigrateAndSeedAsync();
            // Configure the HTTP request pipeline.



            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.UseStaticFiles();
            app.Run();
        }
    }
}
