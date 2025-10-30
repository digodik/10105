using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Reflection;

namespace DZ_06_5
{
    internal class Counter
    {
        private int _count;
        private int _threshold;

        public event EventHandler<CounterEventArgs>? Changed;
        public event EventHandler<CounterEventArgs>? ThresholdReached;

        public Counter(int threshold)
        {
            _threshold = threshold;
        }
        public void Increment()
        {
            _count++;

            Changed?.Invoke(this, new CounterEventArgs(_count));

            if (_count >= _threshold)
            {
                ThresholdReached?.Invoke(this, new CounterEventArgs(_count));
            }
        }
        
    }
    public class CounterEventArgs : EventArgs
    {
        public int Value { get; }
        public CounterEventArgs(int value) => Value = value;
    }

    internal static class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var counter = new Counter(5);

            counter.Changed += (sender, value) =>
                Console.WriteLine($"Log: Подія Changed викликана (value={value.Value})");

            counter.Changed += (sender, value) =>
                Console.WriteLine($"Лічильник зараз = {value.Value}\n");

            counter.Changed += (sender, value) =>
            {
                if (value.Value == 3)
                    Console.WriteLine($"Тестовий виняток у Increment #3\n");
            };

            counter.ThresholdReached += (sender, value) =>
                Console.WriteLine($"Досягнуто поріг: {value.Value}");

            Console.WriteLine("-----------------------------------");

            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"\nIncrement #{i + 1}:");
                counter.Increment();
            }

        }

    }

}


