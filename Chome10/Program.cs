namespace Chome10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Числа:");
            var numbers1 = new List<int> { 5, 2, 9, 1, 6 };
            Console.WriteLine($"[{string.Join(", ", numbers1)}]");
            Console.WriteLine($"[{string.Join(", ", numbers1.OrderBy(x => x))}]");
            Console.WriteLine($"Медіана:{MedianCalculator.FindMedian(numbers1)}\n");

            Console.WriteLine("Параметри:");
            var strings1 = new List<string> { "apple", "banana", "cherry", "date", "fig" };
            Console.WriteLine($"[{string.Join(", ", strings1)}]");
            Console.WriteLine($"[{string.Join(", ", strings1.OrderBy(x => x))}]");
            Console.WriteLine($"Медіана:\"{MedianCalculator.FindMedian(strings1)}\"\n");

            Console.WriteLine("Числа:");
            var numbers2 = new List<int> { 4, 1, 7, 9, 3, 8 };
            Console.WriteLine($"[{string.Join(", ", numbers2)}]");
            Console.WriteLine($"[{string.Join(", ", numbers2.OrderBy(x => x))}]");
            Console.WriteLine($"Медіана:{MedianCalculator.FindMedian(numbers2)}\n");

            Console.WriteLine("Параметри:");
            var strings2 = new List<string> { "apple", "banana", "cherry", "date" };
            Console.WriteLine($"[{string.Join(", ", strings2)}]");
            Console.WriteLine($"[{string.Join(", ", strings2.OrderBy(x => x))}]");
            Console.WriteLine($"Медіана:\"{MedianCalculator.FindMedian(strings2)}\"\n");

            Console.WriteLine("Порожня колекція:");
            try
            {
                var empty = new List<int>();
                MedianCalculator.FindMedian(empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}
