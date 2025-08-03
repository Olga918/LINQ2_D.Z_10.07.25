using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ2_D.Z_10._07._25
{
    public class Phone
    {
        public string Название { get; set; }
        public string Производитель { get; set; }
        public decimal Цена { get; set; }
        public DateTime ДатаВыпуска { get; set; }

        public override string ToString()
        {
            return $"{Название} ({Производитель}) - {Цена} грн., выпущен: {ДатаВыпуска.ToShortDateString()}";
        }
    }
}
