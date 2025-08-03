using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ2_D.Z_10._07._25
{
    public static class CountriesOperations
    {
        public static IEnumerable<string> Разница(string[] first, string[] second)
            => first.Except(second.Where(s => s != "Россия"));

        public static IEnumerable<string> Пересечение(string[] first, string[] second)
            => first.Intersect(second.Where(s => s != "Россия"));

        public static IEnumerable<string> Объединение(string[] first, string[] second)
            => first.Union(second.Where(s => s != "Россия"));

        public static IEnumerable<string> Уникальные(string[] first)
            => first.Distinct().Where(s => s != "Россия");
    }
}
