using IMS.Application.Contracts.Persistence;
using IMS.Application.Contracts.Services;
using IMS.Application.Projections;
using IMS.Domain.Entities;
using IMS.Domain.Events;
using IMS.Infrastructure.Contexts;
using IMS.Infrastructure.Repositories;
using IMS.Infrastructure.BarcodeGenerator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using IMS.Infrastructure.GmailSender;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Logging;

namespace IMS.Infrastructure
{
    public static class PersistenceServiceRegistration
    {
        //connecton strings here 
      //  const string IMS_CONNECTION_STRING="Server/=localhost;Port/=5432;Database/=IMSDb;User/=postgres;Password/=postgres"; 
       // const string IMS_PROJECTIONS_CONNECTION_STRING="Server/=localhost;Port/=5432;Database/=IMSDbProjections;User/=postgres;Password/=postgrs";
       const string IMS_CONNECTION_STRING = "IMSConnectionString";
        const string IMS_PROJECTIONS_CONNECTION_STRING = "IMSProjectionsConnectionString";
     
        public static IServiceCollection AddPersistenceService(this IServiceCollection services, IConfiguration config)
        {
            NpgsqlDataSourceBuilder imsBuilder;
            NpgsqlDataSourceBuilder imsProjectionsBuilder;
            NpgsqlDataSource imsDataSource;
            NpgsqlDataSource imsProjectionsDataSource;
            string? imsConnectionString;
            string? imsProjectionsConnectionString;
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
         
            imsConnectionString = GetConnectionString(IMS_CONNECTION_STRING, config);
            imsProjectionsConnectionString = GetConnectionString(IMS_PROJECTIONS_CONNECTION_STRING, config);
            
            try
            {
                imsBuilder = new NpgsqlDataSourceBuilder(imsConnectionString);
            }
            catch (Exception ex)
            {
                throw new Exception("there is an issue here " + ex.Message);
            }

            imsProjectionsBuilder = new NpgsqlDataSourceBuilder(imsProjectionsConnectionString);

            imsBuilder.MapEnum<EItemEventTypes>();
            imsProjectionsBuilder.MapEnum<ENotificationTypes>();

            imsDataSource = imsBuilder.Build();
            imsProjectionsDataSource = imsProjectionsBuilder.Build();

             services.AddSingleton(GetEmailConfig(config));
            services.AddDbContextPool<IMSDbContext>(options => options.UseNpgsql(imsDataSource));
            services.AddDbContextPool<IMSDbProjectionsContext>(options => options.UseNpgsql(imsProjectionsDataSource));
            services.AddScoped<IBaseCRUDRepository<Department>, DepartmentRepository>();
            services.AddScoped<IBaseCRUDRepository<Instrument>, InstrumentRepository>();
            services.AddScoped<IBaseCRUDRepository<Item>, ItemRepository>();
            services.AddScoped<IEventsRepository, EventRepository>();
            services.AddScoped<IBaseProjectionRepository<ItemQuantityProjection>, ItemQuantityProjectionRepository>();
            services.AddScoped<IBaseProjectionRepository<ItemNotificationProjection>, ItemNotificationProjectionRepository>();
         //   services.AddScoped<IBarcodeGenerator, ZXingBarcodeGenerator>();
            services.AddScoped<IBarcodeGenerator, ZXingNewBarcodeGenerator>();
            services.AddScoped<IEmailSender, GmailSender.GmailSender>();
            services.AddHangfire(config => config.UsePostgreSqlStorage(imsConnectionString));
            services.AddHangfireServer();
            JobStorage.Current = new PostgreSqlStorage(new NpgsqlConnection(imsConnectionString));

            return services;
        }

        private static string? GetConnectionString(string databaseName, IConfiguration config)
        {
            
            //wtf is IMS_database_url???
            const string IMS_DATABASE_URL = "IMS_DATABASE_URL";
            const string IMS_PROJECTIONS_DATABASE_URL = "IMS_PROJECTIONS_DATABASE_URL";
            string? connectionString = string.Empty;
            string? databaseUrl = string.Empty;

            if (databaseName == IMS_CONNECTION_STRING)
            {
               connectionString = config.GetConnectionString(IMS_CONNECTION_STRING);
               if (connectionString == null)
               {
                   throw new Exception("IMS_CONNECTION_STRING configuration Error");
               }
                databaseUrl = Environment.GetEnvironmentVariable(IMS_DATABASE_URL);
                if (databaseUrl != null) throw new Exception("IMS_DATABASE_URL configuration Erroradjflskadfj");   
  
            }
            else if (databaseName == IMS_PROJECTIONS_CONNECTION_STRING)
            {
                connectionString = config.GetConnectionString(IMS_PROJECTIONS_CONNECTION_STRING);
                databaseUrl = Environment.GetEnvironmentVariable(IMS_PROJECTIONS_DATABASE_URL);
            }

            return string.IsNullOrEmpty(connectionString) ? BuildConnectionString(databaseUrl) : connectionString;
        }

        private static string? BuildConnectionString(string? databaseUrl)
        {
          
            Uri databaseUri;
            string[] userInfo;
            NpgsqlConnectionStringBuilder builder;
        

            databaseUri = new Uri(databaseUrl);
            userInfo = databaseUri.UserInfo.Split(':');
            builder = new NpgsqlConnectionStringBuilder
            {
                Database = databaseUri.LocalPath.TrimStart('/'),
                Host = databaseUri.Host,
                Port = databaseUri.Port,
                SslMode = SslMode.Require,
                TrustServerCertificate = true,
                Username = userInfo[0],
                Password = userInfo[1]
            };

            return builder.ToString();
        }

        private static EmailConfiguration GetEmailConfig(IConfiguration config) 
        {
            const string EMAILER_FROM = "IMS_EMAILER_FROM";
            const string EMAILER_USERNAME = "IMS_EMAILER_USERNAME";
            const string EMAILER_SMTP = "IMS_EMAILER_SMTP";
            const string EMAILER_PORT = "IMS_EMAILER_PORT";
            const string EMAILER_PASSWORD = "IMS_EMAILER_PASSWORD";
            const string EMAILER_SECTION = "EmailConfiguration";
            const string EMAILER_SECTION_FROM = "From";
            const string EMAILER_SECTION_USERNAME = "Username";
            const string EMAILER_SECTION_SMTP = "SmtpServer";
            const string EMAILER_SECTION_PORT = "Port";
            const string EMAILER_SECTION_PASSWORD = "Password";
            string from;
            string username;
            string smtp;
            string port;
            string password;
            int nPort;
            EmailConfiguration emailConfig;

            from = GetEmailConfigValue(EMAILER_SECTION_FROM, EMAILER_FROM, config);
            username = GetEmailConfigValue(EMAILER_SECTION_USERNAME, EMAILER_USERNAME, config);
            smtp = GetEmailConfigValue(EMAILER_SECTION_SMTP, EMAILER_SMTP, config);
            port = GetEmailConfigValue(EMAILER_SECTION_PORT, EMAILER_PORT, config);
            password = GetEmailConfigValue(EMAILER_SECTION_PASSWORD, EMAILER_PASSWORD, config);

            if (!int.TryParse(port, out nPort) || 
                string.IsNullOrEmpty(from) || 
                string.IsNullOrEmpty(username) || 
                string.IsNullOrEmpty(smtp) || 
                string.IsNullOrEmpty(port) || 
                string.IsNullOrEmpty(password)) {
               // throw new Exception("Environment variables not found-dude.");
               emailConfig = new EmailConfiguration
               {
                   From = from,
                   Username = username,
                   SmtpServer = smtp,
                   Port = nPort,
                   Password = password
               };
               return emailConfig;
               
            }
            // if (!int.TryParse(port, out nPort)) throw new Exception("this is the valu of the port" + nPort.ToString());
            // if (string.IsNullOrEmpty(from)) throw new Exception("From email address not found-dude.");
            // if (string.IsNullOrEmpty(username)) throw new Exception("username");
            // if (string.IsNullOrEmpty(smtp)) throw new Exception("smtp.");
            // if (string.IsNullOrEmpty(port)) throw new Exception("port");
            // if (string.IsNullOrEmpty(password)) throw new Exception("password.");

            else
            {
                emailConfig = new EmailConfiguration
                {
                    From = from,
                    Username = username,
                    SmtpServer = smtp,
                    Port = nPort,
                    Password = password
                };
            }

            return emailConfig;
        }

        private static string GetEmailConfigValue(string localConfigField, string remoteConfigField, IConfiguration config)
        {
            const string EMAILER_SECTION = "EmailConfiguration";

            try
            {
                var emailSection = config.GetSection(EMAILER_SECTION);
                var configFieldValue = emailSection.GetSection(localConfigField).Value;

                if (string.IsNullOrEmpty(configFieldValue) ||
                    (int.TryParse(configFieldValue, out int nConfigFieldValue) &&
                     nConfigFieldValue == 0))
                {
                    configFieldValue = Environment.GetEnvironmentVariable(remoteConfigField);
                }

                return configFieldValue;
            }
            catch (Exception ex)
            {
                throw new Exception("There is an issue here " + ex.Message);
            }
        }
    }
}
