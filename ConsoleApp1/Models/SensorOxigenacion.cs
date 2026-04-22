using System;

namespace Models
{
    public class SensorOxigenacion : Sensor
    {
        public SensorOxigenacion(double lecturaInicial) : base("Oxigenación", lecturaInicial)
        {
            Unidad = "%";
        }

        protected override void Validar(double value)
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Oxigenación fuera de rango.");
        }

        public override bool EsCritico()
        {
            return Lectura < 92;
        }
    }
}