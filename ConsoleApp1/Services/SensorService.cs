using System;
using System.Collections.Generic;
using Models;

public class SensorService
{
    private Random rnd = new Random();

    public List<Sensor> GenerarSensores(int cantidad)
    {
        string[] tipos = { "Motor", "Temperatura", "Velocidad", "Oxigenación" };

        List<Sensor> sensores = new List<Sensor>();

        for (int i = 0; i < cantidad; i++)
        {
            string tipo = tipos[rnd.Next(tipos.Length)];
            double valor = GenerarValor(tipo);

            sensores.Add(CrearSensor(tipo, valor));
        }

        return sensores;
    }

    private Sensor CrearSensor(string tipo, double valor)
    {
        return tipo switch
        {
            "Motor" => new SensorMotor(valor),
            "Temperatura" => new SensorTemperatura(valor),
            "Velocidad" => new SensorVelocidad(valor),
            "Oxigenación" => new SensorOxigenacion(valor),
            _ => throw new Exception("Tipo desconocido")
        };
    }

    private double GenerarValor(string tipo)
    {
        return tipo switch
        {
            "Motor" => rnd.Next(1000, 8000),
            "Temperatura" => rnd.Next(20, 120),
            "Velocidad" => rnd.Next(0, 200),
            "Oxigenación" => rnd.Next(90, 100),
            _ => 0
        };
    }
}