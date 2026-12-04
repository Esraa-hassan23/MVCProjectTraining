using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;

namespace MVC02.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedData(GymDbContext dbContext ,string seedFilePath, ILogger logger , CancellationToken ct = default!)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>(seedFilePath, "plans.json");

                    if (plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans);
                        logger.LogInformation($"seeding {plans.Count} Plans Successfully");

                    }

                    if (dbContext.ChangeTracker.HasChanges())
                    {
                        await dbContext.SaveChangesAsync(ct);

                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex ," Gym Seeding Data Failed");
                throw;
            }

        }

        private static List<T> LoadDataFromJsonFile<T>(string folderPath, string fileName )
        {
            string filePath = Path.Combine(folderPath, fileName);

            if(!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed Data File is Not Found => {filePath} ");
            }

            //json => string 
            var stringData = File.ReadAllText(filePath);

            //Deserialization
            //1)options

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            //2)converters 
            options.Converters.Add(new JsonStringEnumConverter());

            //3)deserialization 

            return JsonSerializer.Deserialize<List<T>>(stringData, options) ?? [];



        }


    }
}
