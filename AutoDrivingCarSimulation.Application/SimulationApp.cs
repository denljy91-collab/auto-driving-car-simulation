using AutoDrivingCarSimulation.Application.Interfaces;
using AutoDrivingCarSimulation.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDrivingCarSimulation.Application
{
    /// <summary>
    /// Serve as the entry point to run the simulator
    /// </summary>
    public class SimulationApp
    {
        private readonly ICarSimulationService _carSimulationService;
        SimulationApp(ICarSimulationService carSimulationService)
        {
            _carSimulationService = carSimulationService;
        }

        public void Run()
        {
            _carSimulationService.DisplaySimulation();
        }
    }
}
