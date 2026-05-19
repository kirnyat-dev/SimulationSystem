using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace SimulationSystem
{
    public class SimulationEngine
    {
        public bool TryStep(AbstractModule[][]? map, in int turnNumber, out int processedCount, ref int totalFuelConsumed)
        {
            processedCount = 0;
            if (map == null) return false;

            bool HasModules = false;

            for (int i = 0; i < map.Length; i++)
            {
                if (map[i] == null) continue;
                for (int j = 0; j < map[i].Length; j++)
                {
                    var Module = map[i][j];
                    if (Module != null)
                    {
                        HasModules = true;
                        processedCount++;
                        int FuelBefore = Module.GetFuel();
                        Module.Act();
                        totalFuelConsumed += (FuelBefore - Module.GetFuel());
                    }
                }
            }

            return HasModules;
        }

        public static void ShiftMapCoords(AbstractModule[][]? map, in Coord offset)
        {
            if (map == null) return;
            for (int i = 0; i < map.Length; i++)
            {
                if (map[i] == null) continue;
                for (int j = 0; j < map[i].Length; j++)
                {
                    var Module = map[i][j];
                    if (Module != null)
                    {
                        FieldInfo? Field = typeof(AbstractModule).GetField("Position", BindingFlags.NonPublic | BindingFlags.Instance);
                        if (Field != null)
                        {
                            Coord Current = (Coord)Field.GetValue(Module)!;
                            Field.SetValue(Module, Current + offset);
                        }
                    }
                }
            }
        }
    }
}