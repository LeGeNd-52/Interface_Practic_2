using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Practic_2
{
    internal class Program
    {
        interface ISwitch
        {
            void On();
            void Off();
        }
        interface ILevel
        {
            void SetLevel(int lvl);
        }
        class Lamp : ISwitch, ILevel
        {
            private bool isPowered = false;
            private int level;

            public bool IsPowered { get; set; }
            public int Level { get; set; }

            public void On()
            {
                IsPowered = true;
                Level = 100;
            }
            public void Off()
            {
                IsPowered = false;
                Level = 0;
            }
            public void SetLevel(int lvl)
            {
                Level = lvl;
            }
            public void Status()
            {
                Console.WriteLine($"Лампочка включена: {IsPowered},яркость: {Level}");
            }

        }
        class Fan : ISwitch
        {
            private bool isPowered = false;

            public bool IsPowered { get; set; }

            public void On()
            {
                IsPowered = true;
            }
            public void Off()
            {
                IsPowered = false;
            }
            public void Status()
            {
                Console.WriteLine($"Вентилятор включен: {IsPowered}");
            }

        }
        static void Main(string[] args)
        {
            Lamp Lampa = new Lamp();
            Fan Vent = new Fan();

            Lampa.On();
            Lampa.Status();
            Lampa.SetLevel(35);
            Lampa.Status();
            Lampa.Off();
            Lampa.Status();

            Vent.On();
            Vent.Status();
            Vent.Off();
            Vent.Status();


        }
    }
}

