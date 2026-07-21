using IMS.Infrastructure;
using IMS.Application;
using System.Text.Json.Serialization;
using System.Reflection;
using IMS.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Hangfire;
using IMS.API.Configuration.Services;
using IMS.API.Auth;
using Microsoft.AspNetCore.Mvc;

namespace IMS.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();

        builder.Services.Configure<JsonOptions>(ops => ops.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        // Add services to the container.
        builder.Services.AddControllers()
                        .AddJsonOptions(opt =>
                        {
                            opt.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                            opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                        });

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(config =>
        {
            string xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            string xmlFilePath = Path.Combine(AppContext.BaseDirectory, xmlFileName);
            config.IncludeXmlComments(xmlFilePath);
        });
        builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
        builder.Services.AddPersistenceService(builder.Configuration);
        builder.Services.AddApplicationServices();
        builder.Services.AddCorsPolicies();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseCors(Cors.DEV_CORS_POLICY);
        }
        else
        {
            app.UseCors(Cors.PROD_CORS_POLICY);
        }
        
        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        
                
 
        

        
        // TODO - BS - replace with db upgrade scripts as we move away from Entity Framework
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
        
            var imsDbContext = services.GetRequiredService<IMSDbContext>();
            var imsDbProjectionsContext = services.GetRequiredService<IMSDbProjectionsContext>();
            
            string rootPath = Directory.GetCurrentDirectory();
            string seedDataPath = Path.Combine(rootPath, "SeedData");
            string imsDbSeedDataPath = Path.Combine(seedDataPath, "IMSDb");
            string imsDbProjectionsSeedDataPath = Path.Combine(seedDataPath, "IMSDbProjections");
            
            //insure creation in develeopment 
        imsDbContext.Database.EnsureCreated();
        imsDbProjectionsContext.Database.EnsureCreated();

            
            
            if (imsDbContext.Database.GetPendingMigrations().Any())
            {
                imsDbContext.Database.EnsureCreated();
        
                if (app.Environment.IsDevelopment())
                {                    
                    string departmentsPath = Path.Combine(imsDbSeedDataPath, "DepartmentsData.sql");
                    string departmentsSql = File.ReadAllText(departmentsPath);
                    imsDbContext.Database.ExecuteSqlRaw(departmentsSql);
        
                    string instrumentsPath = Path.Combine(imsDbSeedDataPath, "InstrumentsData.sql");
                    string instrumentsSql = File.ReadAllText(instrumentsPath);
                    imsDbContext.Database.ExecuteSqlRaw(instrumentsSql);
        
                    string itemsPath = Path.Combine(imsDbSeedDataPath, "ItemsData.sql");
                    string itemsSql = File.ReadAllText(itemsPath);
                    imsDbContext.Database.ExecuteSqlRaw(itemsSql);
        
                    string instrumentItemsPath = Path.Combine(imsDbSeedDataPath, "InstrumentItemsData.sql");
                    string instrumentItemsSql = File.ReadAllText(instrumentItemsPath);
                    imsDbContext.Database.ExecuteSqlRaw(instrumentItemsSql);
        
                    string eventsPath = Path.Combine(imsDbSeedDataPath, "EventsData.sql");
                    string eventsSql = File.ReadAllText(eventsPath);
                    StringBuilder eventsModifiedSql = new StringBuilder(eventsSql);
                    eventsModifiedSql.Replace("{", "{{");  // NOTE - BS - required due to the way EF Core
                    eventsModifiedSql.Replace("}", "}}");  //             handles inserting JSON.
                    imsDbContext.Database.ExecuteSqlRaw(eventsModifiedSql.ToString());
                    imsDbContext.Database.EnsureCreated();
                    imsDbProjectionsContext.Database.EnsureCreated();
                }
            }
            if (imsDbProjectionsContext.Database.GetPendingMigrations().Any())
            {
                imsDbProjectionsContext.Database.EnsureCreated();
        
                if (app.Environment.IsDevelopment())
                {
                    string itemQuantityProjectionsPath = Path.Combine(imsDbProjectionsSeedDataPath, "ItemQuantityProjectionsData.sql");
                    string itemQuantityProjectionsSql = File.ReadAllText(itemQuantityProjectionsPath);
                    imsDbProjectionsContext.Database.ExecuteSqlRaw(itemQuantityProjectionsSql);
                    imsDbContext.Database.EnsureCreated();
                    imsDbProjectionsContext.Database.EnsureCreated();
                }
            }
        }

       
        app.UseHangfireServer(new BackgroundJobServerOptions
        {
            // NOTE - BS - Hangfire defaults to Environment.ProcessorCount * 5.
            //             Increase the WorkerCount as we introduce more background jobs.
            WorkerCount = Environment.ProcessorCount
        });
        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = new[] { new AllUserAccessAuthFilter() }
        });
        ApplicationMiddleware.UseBackgroundJobs();


        app.Run();

    }
}
