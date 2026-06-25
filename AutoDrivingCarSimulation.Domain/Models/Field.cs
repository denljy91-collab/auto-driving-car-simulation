using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDrivingCarSimulation.Domain.Models
{
    /// <summary>
    /// Field collection encapsulated with access modifiers to control 
    /// the simulation field properties and can be assessed and modified within the object.
    /// </summary>
    public class Field
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public List<Car> Cars { get; private set; } 

        public Field(int width, int height) 
        {
            Width = width;
            Height = height;
            Cars = new List<Car>();
        }

        #region "Builders"
        public Field AreaLength(int width, int height)
        {
            Width = width;
            Height = height;

            return this;
        }
        #endregion
    }
}
