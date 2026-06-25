using AutoDrivingCarSimulation.Application.Interfaces;
using AutoDrivingCarSimulation.Domain.Interfaces;
using AutoDrivingCarSimulation.Domain.Models;
using AutoDrivingCarSimulation.Domain.Models.Enums;
using AutoDrivingCarSimulation.Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace AutoDrivingCarSimulation.Application.Services
{
    /// <summary>
    /// CarSimulation service that manages the interface display. 
    /// </summary>
    public class CarSimulationService : ICarSimulationService
    {
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Service is injected via constructor. 
        /// </summary>
        public CarSimulationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void DisplaySimulation()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Welcome to Auto Driving Car Simulation!\n");
                Console.WriteLine("Please enter the width and height of the simulation field in x y format:\n");

                var input = Console.ReadLine();
                string[]? lengths = input?.Split(' ');

                if (lengths == null ||
                    lengths.Length != 2 ||
                    !int.TryParse(lengths[0], out int width) ||
                    !int.TryParse(lengths[1], out int height))
                {
                    Console.WriteLine("Invalid input. Please try again.");
                    continue;
                }

                using var scope = _serviceProvider.CreateScope();
                var fieldService = scope.ServiceProvider.GetService<IFieldService>();

                fieldService!.InitFieldSize(width, height);

                Console.WriteLine(string.Format("You have created a field of {0} x {1}.\n", width, height));

                bool isSimulationInProgress = true;
                while (isSimulationInProgress)
                {
                    Console.WriteLine("Please choose from the following options:");
                    Console.WriteLine("[1] Add a car to field");
                    Console.WriteLine("[2] Run simulation");

                    var key = Console.ReadKey().Key;
                    switch (key)
                    {
                        case ConsoleKey.NumPad1:
                            RegisterSimulationCar(fieldService);
                            break;
                        case ConsoleKey.NumPad2:
                            RunSimulation(fieldService);
                            isSimulationInProgress = false;
                            break;
                    }
                }

                Console.WriteLine();
                Console.WriteLine("Please Choose from the following options:");
                Console.WriteLine("[1] Start over");
                Console.WriteLine("[2] Exit");
                var command = Console.ReadKey().Key;
                switch (command)
                {
                    case ConsoleKey.NumPad1:
                        break;
                    case ConsoleKey.NumPad2:
                        Console.WriteLine("Thank you for running the simulation. Goodbye!");
                        return;
                }
            }
        }

        private void RegisterSimulationCar(IFieldService service)
        {
            while (true)
            {
                Console.WriteLine("Please enter the name of the car.");
                var name = Console.ReadLine()!;

                if (!string.IsNullOrEmpty(name))
                {
                    try
                    {
                        Console.WriteLine(string.Format("Please enter initial position of car {0} in x y Direction format.", name));
                        var position = Console.ReadLine();
                        var points = position?.Split(" ");

                        if (points != null &&
                           points!.Length == 3 &&
                           int.TryParse(points[0], out int x) &&
                           int.TryParse(points[1], out int y) &&
                           Enum.TryParse(points[2], out Direction direction))
                        {
                            Console.WriteLine(string.Format("Please enter the commands for car {0}.\n", name));

                            var commands = Console.ReadLine();
                            service.ValidateAndRegisterFieldCar(name, x, y, direction, commands ?? string.Empty);

                            var field = service.GetSimulationField();
                            var cars = field.Cars;
                            Console.WriteLine("The current list of cars are:");
                            foreach (var car in cars)
                            {
                                var commandKeys = car.Commands.Select(x => x.ToString("d"));
                                Console.WriteLine(string.Format("- {0}, ({1},{2}) {3}, {4}", car.Name, car.PositionX, car.PositionY, car.Direction.ToString("d"), string.Concat(commandKeys)));
                            }

                            break;
                        }
                    }
                    catch (DuplicateNameException)
                    {
                        Console.WriteLine("Car name existed. Please try with another car name.");
                        continue;
                    }
                }
                Console.WriteLine("Invalid input. Please try again.");
            }
        }

        private void RunSimulation(IFieldService service)
        {
            var field = service.GetSimulationField();
            DisplayFieldCars(field);

            Console.WriteLine("After simulation, the result is:");
            service.ExecuteCarCommands();
        }

        private void DisplayFieldCars(Field field)
        {
            var cars = field.Cars;
            Console.WriteLine("The current list of cars are:");
            foreach (var car in cars)
            {
                var commandKeys = car.Commands.Select(x => x.ToString("d"));
                Console.WriteLine(string.Format("- {0}, ({1},{2}) {3}, {4}", car.Name, car.PositionX, car.PositionY, car.Direction.ToString("d"), string.Concat(commandKeys)));
            }
            Console.WriteLine();
        }
    }
}
