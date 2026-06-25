using AutoDrivingCarSimulation.Domain.Models;
using AutoDrivingCarSimulation.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoDrivingCarSimulation.Domain.Models.Enums;
using System.Data;
using System.Runtime.ConstrainedExecution;

namespace AutoDrivingCarSimulation.Domain.Services
{
    /// <summary>
    /// Field service that manages the business objects(simulation field size, cars registered with the field and etc) and logics. Business logics are decoupled from 
    /// application layer to ease the unit testing, better security and maintanability. 
    /// </summary>
    public class FieldService : IFieldService
    {
        /// <Summary>
        /// Field object is stored within the scope so that the object can be accessed with multiple 
        /// functions called within this service without the need of passing in the Field object from outside of the service.
        /// </Summary>
        private Field _field;

        public FieldService()
        {
            _field = new Field(0, 0);
        }
        /// <Summary>
        /// Method to initialize the simulation field size
        /// </Summary>
        /// <Parameter>
        /// 
        /// </Parameter>
        public void InitFieldSize(int width, int height)
        {
            _field.AreaLength(width, height);
        }

        /// <Summary>
        /// Retrieve simulation field within the scope
        /// </Summary>
        /// <Parameter>
        /// </Parameter>
        public Field GetSimulationField()
        {
            return _field;
        }

        /// <Summary>
        /// Execute car commands according to the commands initialized
        /// </Summary>
        /// <Parameter>
        /// </Parameter>
        public void ExecuteCarCommands()
        {
            var cars = _field.Cars;
            var steps = cars.Select(x => x.Commands.Count()).OrderDescending().First(); // Maximum number of commands or steps to be executed
            Dictionary<(int, int), List<Car>> collisionLookUp = new Dictionary<(int, int), List<Car>>();

            //Execute car commands simultaneously to check for collision by looping the car commands in sequence.
            for (int i = 0; i < steps; i++)
            {
                var totalCars = cars;
                foreach(var car in totalCars)
                {
                    var commands = car.Commands;
                    if(commands.Count() >= i+1)
                    {
                        var command = commands[i];
                        switch (command)
                        {
                            case Command.Forward:
                                car.MoveForward(_field.Width, _field.Height);
                                break;
                            case Command.Left:
                                car.RotateLeft();
                                break;
                            case Command.Right:
                                car.RotateRight();
                                break;
                        }
                    }

                    var position = (car.PositionX, car.PositionY);
                    if(collisionLookUp.ContainsKey(position))
                    {
                        var lookUp = collisionLookUp[position];
                        if (lookUp.Count() == 1)
                        {
                            Console.WriteLine(string.Format("- {0}, collides with {1} at ({2},{3}) at step {4}", lookUp[0].Name, car.Name, lookUp[0].PositionX, lookUp[0].PositionY, i + 1));
                        }
                        Console.WriteLine(string.Format("- {0}, collides with {1} at ({2},{3}) at step {4}", car.Name, lookUp.Last().Name, car.PositionX, car.PositionY, i+1));

                        // Add collided car here.
                        lookUp.Add(car);
                        collisionLookUp[position] = lookUp;

                        continue;
                    }

                    collisionLookUp[position] = new List<Car>() { car };
                }

                // Remain collided cars in the lookup to check for further car collision.
                collisionLookUp = collisionLookUp.Where(x => x.Value.Distinct().Count() > 1).ToDictionary();
                var collidedCars = collisionLookUp.SelectMany(x => x.Value);                
                totalCars = totalCars.Where(x => !collidedCars.Contains(x)).ToList(); // Remove collided cars for further command execution.
            }
        }

        /// <Summary>
        /// Validate car name existance for it's uniqueness and create car with the name if car name is not in used
        /// </Summary>
        /// <Parameter>
        /// </Parameter>
        public Car ValidateAndRegisterFieldCar(string name , int positionX, int positionY, Direction direction, string commands)
        {
            var cars = _field.Cars;

            // Check if car name is unique within the registered list of cars in the field
            if (cars.Any(x => x.Name.ToUpper().Equals(name.ToUpper())))
            {
                throw new DuplicateNameException("Car name existed.");
            }

            var car = new Car(name);

            // Check if initial position of car exceeds field boundary and ensure car stays at boundary if exceeded.
            positionX = ConsolidateCarPosition(positionX, _field.Width);
            positionY = ConsolidateCarPosition(positionY, _field.Height);

            car.LocatedAt(positionX, positionY, direction);

            var commandChars = commands.ToUpper().ToList();
            foreach (char value in commandChars)
            {
                if(!Enum.TryParse(value.ToString(), out Command command))
                {
                    continue;
                }

                car.AddCommand(command);
            }

            _field.Cars.Add(car);
            return car;
        }

        /// <Summary>
        /// Consolidate car position based on field boundary
        /// </Summary>
        /// <Parameter>
        /// </Parameter>
        private int ConsolidateCarPosition(int position, int length)
        {
            var result = position;
            var maxPosition = length - 1;
            if (position > maxPosition)
            {
                position = maxPosition;
            }
            else if (position < 0)
            {
                position = 0;
            }

            return result;
        }

    }
}
