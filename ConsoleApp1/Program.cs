using System;
using System.Collections.Generic;
using Models;

class Program
{
    static void Main()
    {
        List<Sensor> sensores = new List<Sensor>
        {
            new SensorMotor(3000),
            new SensorTemperatura(100),
            new SensorVelocidad(120),
            new SensorOxigenacion(95),
        };

        foreach (var sensor in sensores)
        {
            Console.WriteLine(sensor);
        }
    }
}