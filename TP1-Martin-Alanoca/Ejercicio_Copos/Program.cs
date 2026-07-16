using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ejercicio_Copos
{
    class Copo
    {
        private int x;
        private int y;
        public int X
        {
            set
            {
                x = value;
            }
            get
            {
                return x;
            }
        }
        public int Y
        {
            set
            {
                y = value;
            }
            get
            {
                return y;
            }
        }
        public Copo(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Mover()
        {
            Y++;
        }

        public void Mostrar()
        {
            Console.SetCursorPosition(X, Y);
            Console.Write("*");
        }
    }
    class Configuracion
    {
        private int filas;
        private int columnas;
        private int velocidad;

        public int Filas
        {
            set
            {
                filas = value;
            }
            get
            {
                return filas;
            }
        }
        public int Columnas
        {
            set
            {
                columnas = value;
            }
            get
            {
                return columnas;
            }
        }
        public int Velocidad
        {
            set
            {
                velocidad = value;
            }
            get
            {
                return velocidad;
            }
        }

        public Configuracion(int filas, int columnas, int velocidad)
        {
            Filas = filas;
            Columnas = columnas;
            Velocidad = velocidad;
        }
    }
    internal class Program
    {
        /*
            Realizar un programa que represente una simulación de copos de nieve cayendo en la consola, utilizando el símbolo "*" para cada copo.

                El programa debe cumplir con las siguientes condiciones:
                Definir una clase Configuracion que almacene parámetros de la simulación, como la cantidad de filas, columnas y la velocidad de caída de los copos.
                Definir una clase Copo que modele el comportamiento de un copo de nieve. Cada copo debe tener una posición en la consola y un método para mostrarse y desplazarse hacia abajo.
                Usar una lista para administrar todos los copos activos durante la simulación.
                Implementar una lógica que controle la caída de los copos de nieve, evitando que se superpongan en la misma posición.
                Al completarse una fila con copos en todas las columnas, esta debe eliminarse para permitir que continúe la simulación.
                El programa debe ejecutarse en un ciclo continuo, simulando de manera animada la caída de los copos.
         */
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Configuracion config = new Configuracion(5, 10, 100);

            List<Copo> copos = new List<Copo>();

            bool[,] tablero = new bool[config.Filas, config.Columnas];

            Random random = new Random();

            while (true)
            {
                int columna = random.Next(config.Columnas);

                if (!tablero[0, columna])
                {
                    copos.Add(new Copo(columna, 0));
                }

                for (int i = copos.Count - 1; i >= 0; i--)
                {
                    Copo c = copos[i];

                    if (c.Y + 1 >= config.Filas)
                    {
                        tablero[c.Y, c.X] = true;
                        copos.RemoveAt(i);
                    }
                    else if (tablero[c.Y + 1, c.X])
                    {
                        tablero[c.Y, c.X] = true;
                        copos.RemoveAt(i);
                    }
                    else
                    {
                        c.Mover();
                    }
                }

                for (int fila = config.Filas - 1; fila >= 0; fila--)
                {
                    bool completa = true;

                    for (int col = 0; col < config.Columnas; col++)
                    {
                        if (!tablero[fila, col])
                        {
                            completa = false;
                            break;
                        }
                    }

                    if (completa)
                    {
                        for (int f = fila; f > 0; f--)
                        {
                            for (int col = 0; col < config.Columnas; col++)
                            {
                                tablero[f, col] = tablero[f - 1, col];
                            }
                        }

                        for (int col = 0; col < config.Columnas; col++)
                        {
                            tablero[0, col] = false;
                        }

                        fila++;
                    }
                }

                Console.Clear();

                for (int f = 0; f < config.Filas; f++)
                {
                    for (int c = 0; c < config.Columnas; c++)
                    {
                        if (tablero[f, c])
                        {
                            Console.SetCursorPosition(c, f);
                            Console.Write("*");
                        }
                    }
                }

                foreach (Copo c in copos)
                {
                    c.Mostrar();
                }

                Thread.Sleep(config.Velocidad);
            }
        }
    }
}
