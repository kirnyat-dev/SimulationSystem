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

        public AbstractModule(Coord position, int fuel)
        {
            Position = position;
            Fuel = fuel;
        }

        public Coord CurrentPosition => Position;

        public int CurrentFuel => Fuel;

        public abstract void Act();

        public virtual void ConsumeFuel(int amount)
        {
            Fuel -= amount;
            if (Fuel < 0)
            {
                Fuel = 0;
            }
        }

        public override string ToString() => $"тип: {GetType().Name} | позиция: {Position} | топливо: {Fuel}";
    }
}