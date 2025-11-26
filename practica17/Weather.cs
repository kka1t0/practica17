using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica17
{
    public struct Weather
    {
        public string City { get; set; }
        public double? Temperature { get; set; }
        public override string ToString()
        {
            string TemperatureDisplay = Temperature == null ? "Нет данных" : Temperature.ToString();
            return $"{City}: {TemperatureDisplay}";
        }
    }
}
