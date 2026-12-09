using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagmentSystem.DataSeeding
{
    public  static class GymDataSeeding
    {


        public static   async Task SeedAsync(GymContextDb dbContext,string seedFolderPath,ILogger logger,CancellationToken ct=default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedFolderPath);
                    if (plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans);
                        logger.LogInformation($"Seeds{plans.Count} plans in Ram");
                    }
                }
                
                // بيشوف هل فيه تغيرات فعلا ولا لا من خلالchangetracker
                //optimization
                if (dbContext.ChangeTracker.HasChanges()) 

                    await dbContext.SaveChangesAsync();
                        }
               catch (Exception ex)
            {
                logger.LogError(ex, "GYM seeding Failed");
                throw;
            }
        
        }

        private static List<T>LoadDataFromJsonFile<T>(string fileName,string folderPath)
        {
            var filePath= Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Seeded File Not Found");
            
            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
