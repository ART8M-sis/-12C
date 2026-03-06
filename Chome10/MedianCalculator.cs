using System;
using System.Collections.Generic;
using System.Text;

namespace Chome10
{
    public class MedianCalculator
    {
        public static object FindMedian<T>(IEnumerable<T> collection) where T : IComparable<T>
        {
            if (collection == null || !collection.Any())
                throw new InvalidOperationException("Колекція не може бути порожньою");

            var list = collection.OrderBy(x => x).ToList();
            int count = list.Count;
            int mid = count / 2;

            if (count % 2 == 1)
                return list[mid];

            if (typeof(T) == typeof(int) || typeof(T) == typeof(double) ||
                typeof(T) == typeof(decimal) || typeof(T) == typeof(float))
            {
                dynamic first = list[mid - 1];
                dynamic second = list[mid];
                return (first + second) / 2.0;
            }

            return list[mid - 1];
        }
    }
}
