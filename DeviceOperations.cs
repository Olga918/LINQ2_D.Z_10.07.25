using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ2_D.Z_10._07._25
{
    public static class DeviceOperations
    {
        public static IEnumerable<Device> Разница(List<Device> first, List<Device> second)
        {
            var producersSecond = second.Select(d => d.Производитель).ToHashSet();
            return first.Where(d => !producersSecond.Contains(d.Производитель));
        }

        public static IEnumerable<Device> Пересечение(List<Device> first, List<Device> second)
        {
            var producersSecond = second.Select(d => d.Производитель).ToHashSet();
            return first.Where(d => producersSecond.Contains(d.Производитель));
        }

        public static IEnumerable<Device> Объединение(List<Device> first, List<Device> second)
        {
            return first.Concat(second)
                        .GroupBy(d => d.Производитель)
                        .Select(g => g.First());
        }
    }

}
