using System;

namespace Models
{
    public class SensorVelocidad : Sensor
    {
        public SensorVelocidad(double lecturaInicial) : base("Velocidad", lecturaInicial)
        {
            Unidad = "km/h";
        }

        protected override void Validar(double value)
        {
            if (value < 0 || value > 260)
                throw new ArgumentOutOfRangeException(nameof(value), "Velocidad fuera de rango.");
        }

        public override bool EsCritico()
        {
            return Lectura > 180;
        }
    }
}