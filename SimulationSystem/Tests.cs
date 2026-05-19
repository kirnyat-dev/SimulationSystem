using System;
using System.Collections.Generic;

#nullable enable

namespace SimulationSystem
{
    public class TestFailureException : Exception
    {
        public TestFailureException(string message) : base(message) { }
    }

    public static class Assert
    {
        public static void IsTrue(bool condition, string msg)
        {
            if (!condition) throw new TestFailureException($"[assert.istrue] {msg}");
        }

        public static void IsFalse(bool condition, string msg)
        {
            if (condition) throw new TestFailureException($"[assert.isfalse] {msg}");
        }

        public static void AreEqual<T>(T expected, T actual, string msg)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new TestFailureException($"[assert.areequal] {msg} | expected: {expected}, actual: {actual}");
        }
    }

    public static class TaskUnitTests
    {
        private static int _passed;
        private static int _failed;

        public static void Run()
        {
            var Tests = new Action[]
            {
                Test_Coord_Operators,
                Test_Coord_EqualityAndHashContract,
                Test_Module_CreationAndPolymorphism,
                Test_Engine_EmptyAndNullMaps,
                Test_Engine_ProcessedCountAccuracy,
                Test_Engine_OutAndRefContract,
                Test_SealedClassesCheck
            };

            foreach (var Test in Tests)
            {
                try
                {
                    Test();
                    _passed++;
                }
                catch (Exception Ex)
                {
                    Console.WriteLine($"ошибка в {Test.Method.Name}: {Ex.Message}");
                    _failed++;
                }
            }

            Console.WriteLine($"\nитоги тестов: успешно: {_passed} | провалено: {_failed}");
        }

        private static void Test_Coord_Operators()
        {
            var C1 = new Coord(1, 2);
            var C2 = new Coord(3, 4);
            Assert.AreEqual(new Coord(4, 6), C1 + C2, "оператор + работает неверно");
            Assert.AreEqual(new Coord(-2, -2), C1 - C2, "оператор - работает неверно");
            Assert.AreEqual(new Coord(3, 6), C1 * 3, "оператор * работает неверно");
        }

        private static void Test_Coord_EqualityAndHashContract()
        {
            var C1 = new Coord(10, 20);
            var C2 = new Coord(10, 20);
            var C3 = new Coord(5, 5);

            Assert.IsTrue(C1 == C2, "оператор == должен возвращать true для одинаковых значений");
            Assert.IsTrue(C1.Equals(C2), "equals должен возвращать true для одинаковых значений");
            Assert.IsFalse(C1 == C3, "оператор == должен возвращать false для разных значений");
            Assert.IsTrue(C1 != C3, "оператор != должен возвращать true для разных значений");
            Assert.AreEqual(C1.GetHashCode(), C2.GetHashCode(), "hashcode для равных структур должен совпадать");
        }

        private static void Test_Module_CreationAndPolymorphism()
        {
            AbstractModule Scout = new ScoutModule(new Coord(0, 0), 10);
            AbstractModule Cargo = new CargoModule(new Coord(0, 0), 10);

            Scout.Act();
            Cargo.Act();

            Assert.AreEqual(new Coord(1, 0), Scout.GetPosition(), "scout должен смещаться на (1,0)");
            Assert.AreEqual(new Coord(0, 1), Cargo.GetPosition(), "cargo должен смещаться на (0,1)");
            Assert.AreEqual(9, Scout.GetFuel(), "scout должен потратить 1 единицу топлива");
            Assert.AreEqual(8, Cargo.GetFuel(), "cargo должен потратить 2 единицы топлива");
        }

        private static void Test_Engine_EmptyAndNullMaps()
        {
            var Engine = new SimulationEngine();
            int Fuel = 0;

            bool ResNull = Engine.TryStep(null, 1, out int ProcNull, ref Fuel);
            Assert.IsFalse(ResNull, "null карта должна возвращать false");
            Assert.AreEqual(0, ProcNull, "для null карты обработано должно быть 0");

            var EmptyMap = new AbstractModule[0][];
            bool ResEmpty = Engine.TryStep(EmptyMap, 1, out int ProcEmpty, ref Fuel);
            Assert.IsFalse(ResEmpty, "пустая карта должна возвращать false");
            Assert.AreEqual(0, ProcEmpty, "для пустая карты обработано должно быть 0");
        }

        private static void Test_Engine_ProcessedCountAccuracy()
        {
            var Engine = new SimulationEngine();
            var Map = new AbstractModule[3][];
            Map[0] = new AbstractModule[] { new ScoutModule(new Coord(0, 0), 100) };
            Map[1] = new AbstractModule[] { new CargoModule(new Coord(1, 1), 100), new ScoutModule(new Coord(2, 2), 100) };
            Map[2] = null!;

            int Fuel = 0;
            bool Res = Engine.TryStep(Map, 1, out int Processed, ref Fuel);

            Assert.IsTrue(Res, "наличие модулей должно возвращать true");
            Assert.AreEqual(3, Processed, "счётчик processed должен точно соответствовать количеству не-null модулей");
        }

        private static void Test_Engine_OutAndRefContract()
        {
            var Engine = new SimulationEngine();
            var Map = new AbstractModule[1][] { new AbstractModule[] { new ScoutModule(new Coord(0, 0), 10) } };

            int OutParam = -999;
            int RefParam = 50;

            Engine.TryStep(Map, 0, out OutParam, ref RefParam);

            Assert.AreEqual(1, OutParam, "out-параметр должен быть инициализирован методом (ожидаем 1 модуль)");
            Assert.IsFalse(RefParam == 50, "ref-параметр должен быть изменён внутри метода (ожидается изменение топлива)");
        }

        private static void Test_SealedClassesCheck()
        {
            Assert.IsTrue(typeof(ScoutModule).IsSealed, "scoutmodule должен быть объявлен как sealed");
            Assert.IsTrue(typeof(CargoModule).IsSealed, "cargomodule должен быть объявлен как sealed");
        }
    }
}

// Пример запуска программы:
// public class Program
// {
//     public static void Main()
//     {
//         TaskUnitTests.Run();
//     }
// }