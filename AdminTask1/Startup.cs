namespace AdminTask
{
    using AdminTask.Application.Task;
    using AdminTask.Infrastructure.Data;
    using AdminTask.Infrastructure.Repositories.Task;
    using AdminTask.Interfaces.TaskItem;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.OpenApi;
    using System.Text.Json.Serialization;

    /// <summary>
    ///     Clase de inicio para la configuracion de la aplicacion.
    /// </summary>
    /// <param name="configuration"> Configuracion de la aplicacion.</param>
    public class Startup(IConfiguration configuration)
    {
        private readonly IConfiguration _configuration = configuration;

        /// <summary>
        ///     Metodo para configurar los servicios de la aplicacion.
        /// </summary>
        /// <param name="services"> Coleccion de servicios.</param>
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Admin Task API", Version = "v1" });
            });

            // Configure database
            ConfigureDatabase(services);

            // Configure services and repositories
            ConfigureDependencies(services);
        }

        /// <summary>
        ///     Metodo para configurar el pipeline de la aplicacion.
        /// </summary>
        /// <param name="app"> Constructor de la aplicacion.</param>
        /// <param name="env"> Entorno de alojamiento web.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Configure the HTTP request pipeline.
            if (env.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Admin Task Api v1");
                });
            }

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }

        /// <summary>
        ///     Metodo para configurar la base de datos.
        /// </summary>
        /// <param name="services"></param>
        private void ConfigureDatabase(IServiceCollection services)
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));
        }

        /// <summary>
        ///     Metodo para configurar las dependencias de la aplicacion.
        /// </summary>
        /// <param name="services"> Coleccion de servicios.</param>
        private void ConfigureDependencies(IServiceCollection services)
        {
            // Register repositories
            services.AddScoped<ITaskItemRepository, TaskItemRespository>();

            // Register services
            services.AddScoped<ITaskItemService, TaskItemService>();
        }
    }
}
