using AutoDrivingCarSimulation.Domain.Models;
using AutoDrivingCarSimulation.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDrivingCarSimulation.Domain.Interfaces
{
    public interface IFieldService
    {
        Field GetSimulationField();
        void InitFieldSize(int width, int height);
        Car ValidateAndRegisterFieldCar(string name, int x, int y, Direction direction, string commands);
        void ExecuteCarCommands();
    }
}
