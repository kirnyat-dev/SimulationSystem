using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulationSystem
{
    public class SimulationEngine
    {
        public bool TryStep(AbstractModule[][] map, in int turnNumber, out int processedCount, ref int totalFuelConsumed)
        {
            processedCount = 0;
            if (map == null) return false;

            for (int i = 0; i < map.Length; i++)
            {
                if (map[i] == null) continue;

                for (int j = 0; j < map[i].Length; j++)
                {
                    AbstractModule Module = map[i][j];
                    if (Module != null && Module.CurrentFuel > 0)
                    {
                        int FuelBefore = Module.CurrentFuel;
                        Module.Act();
                        int FuelAfter = Module.CurrentFuel;

                        totalFuelConsumed += (FuelBefore - FuelAfter);
                        processedCount++;
                    }
                }
            }

            return processedCount > 0;
        }

        public static void ShiftMapCoords(AbstractModule[][] map, in Coord offset)
        {
            if (map == null) return;

            for (int i = 0; i < map.Length; i++)
            {
                if (map[i] == null) continue;

                for (int j = 0; j < map[i].Length; j++)
                {
                    AbstractModule Module = map[i][j];
                    if (Module != null)
                    {
                        var Field = typeof(AbstractModule).GetField("Position", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (Field != null)
                        {
                            Coord Current = Module.CurrentPosition;
                            Field.SetValue(Module, Current + offset);
                        }
                    }
                }
            }
        }

        public static void PrintMap(AbstractModule[][] map)
        {
            if (map == null) return;

            for (int i = 0; i < map.Length; i++)
            {
                if (map[i] == null) continue;

                for (int j = 0; j < map[i].Length; j++)
                {
                    AbstractModule Module = map[i][j];
                    if (Module != null)
                    {
                        Console.WriteLine($"строка {i}, индекс {j} -> {Module}");
                    }
                }
            }
        }
    }
}