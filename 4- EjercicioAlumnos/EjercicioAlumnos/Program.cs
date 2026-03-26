using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioAlumnos
{
    internal class Program
    {
        static List<Alumnos> lista = new List<Alumnos>();
        static void Main(string[] args)
        {
            int op = -1;

            Alumnos nuevo = new Alumnos();

            do
            {
                Console.Clear();
                Console.WriteLine("**** ALUMNOS ****");
                Console.WriteLine("1. Ingresar Alumnos");
                Console.WriteLine("2. Alumnos aprobados");
                Console.WriteLine("3. Buscar alumno");
                Console.WriteLine("4. Borrar alumno");
                Console.WriteLine("5. Mejor alumno");
                Console.WriteLine("6. Listar alumnos");
                Console.WriteLine("6. Modificar alumno");
                Console.WriteLine("0. Salir");

                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        Console.Clear();
                        lista = Opcion1();
                        Console.ReadKey();
                        break;
                    case 2:
                        Console.Clear();
                        Opcion2();
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.Clear();
                        Opcion3();
                        Console.ReadKey();
                        break;
                    case 4:
                        Console.Clear();
                        Opcion4();
                        Console.ReadKey();
                        break;
                    case 5:
                        Console.Clear();
                        Opcion5();
                        Console.ReadKey();
                        break;
                    case 6:
                        Console.Clear();
                        Opcion6();
                        Console.ReadKey();
                        break;

                    case 0:
                        Console.Clear();
                        Console.WriteLine("Nos vemos!");
                        Console.ReadKey();
                        break;
                    default:

                        Console.WriteLine("Opción no implementada!");

                        break;

                }
            }
            while (op != 0);

            Console.ReadKey();

        }
        public static List<Alumnos> Opcion1()
        {
            string respuesta;
            do
            {
                Console.WriteLine("Ingresar nombre");
                string nombre= Console.ReadLine();
                Console.WriteLine("Ingresar apellido");
                string apellido = Console.ReadLine();
                Console.WriteLine("Ingresar documento");
                int documento = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingresar edad");
                int edad = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingresar nota");
                int nota= int.Parse(Console.ReadLine());

                Alumnos nuevo = new Alumnos(nombre, apellido, documento, edad, nota);
                lista.Add(nuevo);

                Console.WriteLine("Desea agregar otro alumno | S si | N no");
                respuesta = Console.ReadLine();

            } while (respuesta == "S");
            return lista;
        }
        public static void Opcion2()
        {
            Console.WriteLine("Alumnos aprobados:" +lista.Count);
            foreach (Alumnos i in lista)
            {
                if (i.GetNota() >= 70)
                {
                    Console.WriteLine("Nombre: " + i.GetNombre());
                    Console.WriteLine("Apellido: "+i.GetApellido());
                    Console.WriteLine("Documento: "+i.GetDocumento());
                    Console.WriteLine("Edad: " + i.GetEdad());
                    Console.WriteLine("----------------------");
                }
            }
        }

        public static void Opcion3()
        {
            Console.WriteLine("Ingrese número de documento del alumno");
            int documento = int.Parse(Console.ReadLine());

            foreach (Alumnos i in lista)
            {
                if (documento == i.GetDocumento())
                {
                    Console.WriteLine("Datos del alumno:");
                    Console.WriteLine("Nombre: " + i.GetNombre());
                    Console.WriteLine("Apellido: " + i.GetApellido());
                    Console.WriteLine("Edad: " + i.GetEdad());
                    Console.WriteLine("Nota: " + i.GetNota());
                }
            }
        }
        public static void Opcion4()
        {
            Console.WriteLine("Ingrese número de documento del alumno a borrar");
            int documento = int.Parse(Console.ReadLine());

            foreach (Alumnos i in lista)
            {
                if (documento == i.GetDocumento())
                {
                    lista.Remove(i);
                    Console.WriteLine("Alumno eliminado");
                }
            }
        }

        public static void Opcion5()
        {

        }
        public static void Opcion6()
        {
            Console.WriteLine("Listado de alumnos");
            foreach (Alumnos i in lista)
            {
               
                Console.WriteLine("Nombre: " + i.GetNombre());
                Console.WriteLine("Apellido: " + i.GetApellido());
                Console.WriteLine("Documento: " + i.GetDocumento());
                Console.WriteLine("Edad: " + i.GetEdad());
                Console.WriteLine("Nota: " + i.GetNota());
                Console.WriteLine("----------------------");
               
            }
        }
        public static void Opcion7()
        {
            Console.WriteLine("Ingrese número de documento del alumno a modificar");
            int documento = int.Parse(Console.ReadLine());

            foreach (Alumnos i in lista)
            {
                if (documento == i.GetDocumento())
                {
                    Console.WriteLine("Ingresar nombre");
                    string nombre = Console.ReadLine();
                    i.SetNombre(nombre);
                    Console.WriteLine("Ingresar apellido");
                    string apellido = Console.ReadLine();
                    i.SetApellido(apellido);
                    Console.WriteLine("Ingresar edad");
                    int edad = int.Parse(Console.ReadLine());
                    i.SetEdad(edad);
                    Console.WriteLine("Ingresar nota");
                    int nota = int.Parse(Console.ReadLine());
                    i.SetNota(nota);

                }
                
            }
        }
        string nuevo1 = "nuevo1";
        string nuevo2 = "nuevo2";
    }
    }

