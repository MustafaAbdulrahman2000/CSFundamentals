using Lecture_004.Project001;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture_004.Project003
{
    public static class Extensions
    {
        public static void PrintCall<TSource>(this TSource[][] sources)
        {
            foreach (var item in sources)
            {
                item.Print();
            }
        }
    }
}
