using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulationSystem
{
    public readonly struct Coord
    {
        private readonly int _x;
        private readonly int _y;

        public Coord(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public int X => _x;

        public int Y => _y;

        public static Coord operator +(Coord c1, Coord c2) => new Coord(c1._x + c2._x, c1._y + c2._y);

        public static Coord operator -(Coord c1, Coord c2) => new Coord(c1._x - c2._x, c1._y - c2._y);

        public static Coord operator *(Coord c, int scalar) => new Coord(c._x * scalar, c._y * scalar);

        public static Coord operator *(int scalar, Coord c) => new Coord(c._x * scalar, c._y * scalar);

        public static bool operator ==(Coord c1, Coord c2) => c1.Equals(c2);

        public static bool operator !=(Coord c1, Coord c2) => !c1.Equals(c2);

        public override bool Equals(object obj) => obj is Coord Other && _x == Other._x && _y == Other._y;

        public override int GetHashCode() => HashCode.Combine(_x, _y);

        public override string ToString() => $"[{_x}, {_y}]";
    }
}