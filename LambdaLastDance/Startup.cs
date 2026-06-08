using LambdaLastDance.Data;
using LambdaLastDance.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace LambdaLastDance
{
    public class Startup
    {
        public static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", true, true)
                .Build();
            string connection = configuration.GetConnectionString("MySql");
            services.AddDbContext<CineContext>(options => options.UseMySQL(connection));
            services.AddTransient<RepositoryPeliculas>();
            return services.BuildServiceProvider();
        }
    }
}
