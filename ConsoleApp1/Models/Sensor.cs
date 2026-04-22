using System;

namespace Models
{
    public abstract class Sensor : IMedible, IAlerta
    {
        public string Tipo { get; }
        public string Unidad { get; protected set; }
        public double Lectura { get; protected set; }
        public DateTime Timestamp { get; protected set; }

        public Sensor(string tipo, double lecturaInicial)
        {
            if (string.IsNullOrWhiteSpace(tipo))
                throw new ArgumentException("Tipo inválido.");

            Tipo = tipo;
            Actualizar(lecturaInicial);
        }

        public void Actualizar(double nuevaLectura)
        {
            Validar(nuevaLectura);
            Lectura = nuevaLectura;
            Timestamp = DateTime.Now;
        }

        protected abstract void Validar(double value);

        public double ObtenerValor()
        {
            return Lectura;
        }

        public abstract bool EsCritico();

        public override string ToString()
        {
            string estado = EsCritico() ? "CRÍTICO" : "OK";
            return $"{Tipo,-12} | {Lectura,8:F2} {Unidad,-5} | {estado}";
        }
    }
}