using AutoDrivingCarSimulation.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace AutoDrivingCarSimulation.Domain.Models
{
    /// <summary>
    /// Car collection encapsulated with access modifiers to control 
    /// the car properties and can be assessed and modified within the object. 
    /// While grid point is currently adapted, integer data type for PositionX, PositionY and OrientationAngle 
    /// can be enhanced with double data type for better precision in future.
    /// </summary>
    public class Car
    {
        public string Name { get; private set; }
        public int PositionX { get; private set; }
        public int PositionY { get; private set; }
        public Direction Direction { get; private set; }
        public int OrientationAngle { get; private set; }
        public List<Command> Commands { get; private set; }

        public Car(string name)
        {
            Name = name;
        }

        #region "Builders"
        internal Car LocatedAt(int positionX, int positionY, Direction direction)
        {
            PositionX = positionX;
            PositionY = positionY;
            Direction = direction;
            OrientationAngle = direction.ConvertToOrientationAngle();

            return this;
        }

        internal Car AddCommand(Command command)
        {
            Commands.Add(command);

            return this;
        }

        internal void MoveForward(int fieldWidth, int fieldHeight)
        {        
            // Converting orientation angle to radian
            var radian = OrientationAngle * (Math.PI / 180);
            // Cosine of orientation angle in radian to obtain the max/min x-coordinate as car movement in X direction.
            var unitX = (int)Math.Cos(radian);
            // Sine of orientation angle in radian to obtain the max/min y-coordinate as car movement in Y direction.
            var unitY = (int)Math.Sin(radian);

            if (unitX != 0 && IsPositionXWithinFieldBoundary(fieldWidth))
            {
                // Increase by a unit towards if car moving towards east direction, else decrease by a unit in west direction.
                PositionX += 1 * unitX;
            }

            if (unitY != 0 && IsPositionYWithinFieldBoundary(fieldHeight))
            {
                // Increase by a unit towards if car moving towards north direction, else decrease by a unit in south direction.
                PositionY += 1 * unitY;
            }

        }

        internal void RotateLeft()
        {
            // Rotate car clockwise by increasing the existing orientation angle with 90 degrees.
            // Perform modulo operation to ensure orientation angle stays within 0 to 359 degress.
            OrientationAngle = (OrientationAngle + 90) % 360;
        }

        internal void RotateRight()
        {
            // Rotate car counterclockwise by decreasing the existing orientation angle with 90 degrees.
            // Perform modulo operation to ensure orientation angle stays within 0 to 359 degress.
            OrientationAngle = (OrientationAngle + (360 - 90)) % 360;
        }
        #endregion

        #region "Builders"
        internal bool IsPositionXWithinFieldBoundary(int fieldWidth)
        {
            return PositionX > 0 && PositionX < fieldWidth - 1;
        }

        internal bool IsPositionYWithinFieldBoundary(int fieldHeight)
        {
            return PositionY > 0 && PositionX < fieldHeight - 1;
        }
        #endregion


    }
}

