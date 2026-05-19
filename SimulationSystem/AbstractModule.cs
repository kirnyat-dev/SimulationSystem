using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulationSystem
{
    public abstract class AbstractModule
    {
        protected Coord Position;
        protected int Fuel;

        public Coord GetPosition() => Position;
        public int GetFuel() => Fuel;

        protected AbstractModule(Coord position, int fuel)
        {
            Position = position;
            Fuel = fuel;
        }

        public abstract void Act();

        public virtual void ConsumeFuel(int amount)
        {
            Fuel -= amount;
            if (Fuel < 0) Fuel = 0;
        }
    }
}