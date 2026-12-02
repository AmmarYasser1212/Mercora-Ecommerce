
using FluentValidation;
using MediatR;
using Mercora.Application.Behaviours;
using Mercora.Application.Options;
using Mercora.Domain.Exceptions;
using Mercora.Infrastructure.Data;
using Mercora.Middlewares;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mercora
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            /////
            var jwtoptions = builder.Configuration.GetSection("jwt").Get<JwtOptions>() ?? throw new InvalidOperationException("JWT configuration is missing");
            builder.Services.AddSingleton(jwtoptions);
            builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("jwt"));
            /////////
            
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("cs")));
            ////

            builder.Services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(Application.IAssemplyMarker).Assembly));
            builder.Services.AddValidatorsFromAssembly(typeof(Application.IAssemplyMarker).Assembly);
            builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviors<,>));


            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            var app = builder.Build();

            app.UseExceptionHandler();

            app.MapControllers();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
