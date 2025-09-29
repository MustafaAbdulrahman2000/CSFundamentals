using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture_004.Project001
{
    public static class Extensions
    {
        public static void Print<TSource>(this TSource[] source)
        {
            var count = 0;

            if (source.Length == 0)
            {
                Console.WriteLine(" { } ");
            }

            else
            {
                Console.Write(" { ");
                foreach (var item in source)
                {
                    if (count != source.Length - 1)
                        Console.Write(item + ", ");
                    else
                        Console.Write(item + " ");

                    count++;
                }
                Console.WriteLine("} ");
            }
        }
    }
}
