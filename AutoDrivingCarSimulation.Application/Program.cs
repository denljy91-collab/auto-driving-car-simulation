// See https://aka.ms/new-console-template for more information
using System.ComponentModel.DataAnnotations;
using AutoDrivingCarSimulation.Domain.Models;
using AutoDrivingCarSimulation.Domain.Services;
using AutoDrivingCarSimulation.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using AutoDrivingCarSimulation.Application.Services;
using AutoDrivingCarSimulation.Application.Interfaces;

namespace AutoDrivingCarSimulation.Application
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Resolving services for dependency injection
            var serviceProvider = new ServiceCollection()
                .AddTransient<ICarSimulationService, CarSimulationService>()
                .AddScoped<IFieldService, FieldService>()
                .AddTransient<SimulationApp>()
                .BuildServiceProvider();

            var app = serviceProvider.GetRequiredService<SimulationApp>();

            app.Run();

        }
    }
}