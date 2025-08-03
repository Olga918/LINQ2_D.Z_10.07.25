using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ2_D.Z_10._07._25
{
    public class Device
    {
        public string Название { get; set; }
        public string Производитель { get; set; }
        public decimal Стоимость { get; set; }

        public override string ToString()
        {
            return $"{Название} ({Производитель}) - {Стоимость} грн.";
        }
    }
}
