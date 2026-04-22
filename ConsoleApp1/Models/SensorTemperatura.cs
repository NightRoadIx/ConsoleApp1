using System;

namespace Models
{
    public class SensorTemperatura : Sensor
    {
        public SensorTemperatura(double lecturaInicial) : base("Temperatura", lecturaInicial)
        {
            Unidad = "°C";
        }

        protected override void Validar(double value)
        {
            if (value < -40 || value > 150)
                throw new ArgumentOutOfRangeException(nameof(value), "Temperatura fuera de rango.");
        }

        public override bool EsCritico()
        {
            return Lectura > 95;
        }
    }
}