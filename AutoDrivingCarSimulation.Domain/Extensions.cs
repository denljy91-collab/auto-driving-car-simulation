using AutoDrivingCarSimulation.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDrivingCarSimulation.Domain
{
    public static class Extensions
    {
        public static int ConvertToOrientationAngle(this Direction direction)
        {
            int orientationAngle;
            // Assuming orientation angle starts from east(0) and rotates counter-clockwise.
            switch (direction)
            {
                case Direction.North:
                    orientationAngle = 90;
                    break;
                case Direction.South:
                    orientationAngle = 270;
                    break;
                case Direction.East:
                    orientationAngle = 0;
                    break;
                case Direction.West:
                    orientationAngle = 180;
                    break;
                default:
                    throw new ArgumentException($"Invalid argument: {nameof(Direction)}");
            }

            return orientationAngle;
        }


    }
}
