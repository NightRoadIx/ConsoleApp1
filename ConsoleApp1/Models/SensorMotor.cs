using System;

namespace Models
{
    public class SensorMotor : Sensor
    {
        public SensorMotor(double lecturaInicial) : base("Motor", lecturaInicial)
        {
            Unidad = "RPM";
        }

        protected override void Validar(double value)
        {
            if (value < 0 || value > 9000)
                throw new ArgumentOutOfRangeException(nameof(value), "RPM fuera de rango.");
        }

        public override bool EsCritico()
        {
            return Lectura > 6500;
        }
    }
}