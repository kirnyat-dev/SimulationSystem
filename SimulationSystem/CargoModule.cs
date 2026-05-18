using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulationSystem
{
    public sealed class CargoModule : AbstractModule
    {
        public CargoModule(Coord position, int fuel) : base(position, fuel)
        {
        }

        public override void Act()
        {
            if (Fuel >= 2)
            {
                Position += new Coord(0, 1);
                ConsumeFuel(2);
            }
        }
    }
}