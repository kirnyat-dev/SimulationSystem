namespace SimulationSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AbstractModule[][] Map = new AbstractModule[3][];
            Map[0] = new AbstractModule[2] { new ScoutModule(new Coord(0, 0), 10), new CargoModule(new Coord(1, 1), 5) };
            Map[1] = new AbstractModule[1] { new ScoutModule(new Coord(2, 2), 0) };
            Map[2] = new AbstractModule[3] { null, new CargoModule(new Coord(3, 3), 12), new ScoutModule(new Coord(4, 4), 15) };

            SimulationEngine Engine = new SimulationEngine();

            int Turn = 1;
            int Processed;
            int FuelConsumed = 0;

            Console.WriteLine("исходные позиции модулей:");
            SimulationEngine.PrintMap(Map);

            bool HasActive = Engine.TryStep(Map, in Turn, out Processed, ref FuelConsumed);

            Console.WriteLine("\nсостояние после выполнения первого шага симуляции:");
            Console.WriteLine($"обработано активных модулей: {Processed}");
            Console.WriteLine($"суммарно потрачено топлива за шаг: {FuelConsumed}");
            SimulationEngine.PrintMap(Map);

            Coord Offset = new Coord(10, 10);
            Console.WriteLine($"\nприменяем глобальное смещение координат карты на {Offset}:");
            SimulationEngine.ShiftMapCoords(Map, in Offset);
            SimulationEngine.PrintMap(Map);

            Console.ReadLine();
        }
    }
}