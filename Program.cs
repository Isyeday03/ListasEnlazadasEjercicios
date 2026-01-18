using System;

namespace ListasEnlazadas
{
    // Clase Nodo: Representa cada elemento de la lista
    public class Nodo
    {
        public int Dato { get; set; }
        public Nodo Siguiente { get; set; }

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }

    // Clase ListaEnlazada: Gestiona la lista completa
    public class ListaEnlazada
    {
        private Nodo cabeza;

        public ListaEnlazada()
        {
            cabeza = null;
        }

        // Método para agregar elementos al final
        public void AgregarAlFinal(int dato)
        {
            Nodo nuevoNodo = new Nodo(dato);

            if (cabeza == null)
            {
                cabeza = nuevoNodo;
                return;
            }

            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevoNodo;
        }

        // Método para agregar elementos al inicio
        public void AgregarAlInicio(int dato)
        {
            Nodo nuevoNodo = new Nodo(dato);
            nuevoNodo.Siguiente = cabeza;
            cabeza = nuevoNodo;
        }

        // ========================================
        // EJERCICIO 1: Calcular número de elementos
        // ========================================
        public int ContarElementos()
        {
            int contador = 0;
            Nodo actual = cabeza;

            // Recorrer la lista contando los nodos
            while (actual != null)
            {
                contador++;
                actual = actual.Siguiente;
            }

            return contador;
        }

        // ========================================
        // EJERCICIO 2: Invertir la lista enlazada
        // ========================================
        public void InvertirLista()
        {
            if (cabeza == null || cabeza.Siguiente == null)
            {
                // Lista vacía o con un solo elemento
                return;
            }

            Nodo anterior = null;
            Nodo actual = cabeza;
            Nodo siguiente = null;

            while (actual != null)
            {
                siguiente = actual.Siguiente;  // Guardar el siguiente nodo
                actual.Siguiente = anterior;   // Invertir el enlace
                anterior = actual;             // Mover anterior un paso adelante
                actual = siguiente;            // Mover actual un paso adelante
            }

            cabeza = anterior;  // Actualizar la cabeza
        }

        // Método para mostrar todos los elementos
        public void MostrarLista()
        {
            if (cabeza == null)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Nodo actual = cabeza;
            Console.Write("Lista: ");
            while (actual != null)
            {
                Console.Write(actual.Dato);
                if (actual.Siguiente != null)
                    Console.Write(" -> ");
                actual = actual.Siguiente;
            }
            Console.WriteLine();
        }

        // Método para verificar si la lista está vacía
        public bool EstaVacia()
        {
            return cabeza == null;
        }
    }

    // Clase principal con el menú
    class Program
    {
        static void Main(string[] args)
        {
            ListaEnlazada lista = new ListaEnlazada();
            int opcion;

            do
            {
                MostrarMenu();
                opcion = LeerOpcion();

                switch (opcion)
                {
                    case 1:
                        AgregarElementos(lista);
                        break;
                    case 2:
                        EjecutarEjercicio1(lista);
                        break;
                    case 3:
                        EjecutarEjercicio2(lista);
                        break;
                    case 4:
                        lista.MostrarLista();
                        break;
                    case 5:
                        Console.WriteLine("\n¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("\n❌ Opción inválida.");
                        break;
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 5);
        }

        static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║      LISTA ENLAZADA - EJERCICIOS 1 Y 2           ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("1. Agregar elementos a la lista");
            Console.WriteLine("2. EJERCICIO 1: Contar elementos de la lista");
            Console.WriteLine("3. EJERCICIO 2: Invertir la lista");
            Console.WriteLine("4. Mostrar lista actual");
            Console.WriteLine("5. Salir");
            Console.WriteLine();
            Console.Write("Seleccione una opción: ");
        }

        static int LeerOpcion()
        {
            try
            {
                return int.Parse(Console.ReadLine());
            }
            catch
            {
                return -1;
            }
        }

        static void AgregarElementos(ListaEnlazada lista)
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║           AGREGAR ELEMENTOS A LA LISTA           ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("¿Cómo desea agregar elementos?");
            Console.WriteLine("1. Agregar uno por uno");
            Console.WriteLine("2. Generar lista de ejemplo (5 elementos)");
            Console.Write("\nOpción: ");

            int subOpcion = LeerOpcion();

            if (subOpcion == 1)
            {
                Console.Write("\n¿Cuántos elementos desea agregar? ");
                int cantidad = LeerOpcion();

                for (int i = 0; i < cantidad; i++)
                {
                    Console.Write($"Elemento {i + 1}: ");
                    int dato = LeerOpcion();
                    lista.AgregarAlFinal(dato);
                }

                Console.WriteLine($"\n✅ Se agregaron {cantidad} elementos.");
            }
            else if (subOpcion == 2)
            {
                int[] ejemplo = { 10, 20, 30, 40, 50 };
                foreach (int num in ejemplo)
                {
                    lista.AgregarAlFinal(num);
                }
                Console.WriteLine("\n✅ Lista de ejemplo creada: 10 -> 20 -> 30 -> 40 -> 50");
            }

            lista.MostrarLista();
        }

        static void EjecutarEjercicio1(ListaEnlazada lista)
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║  EJERCICIO 1: CONTAR ELEMENTOS DE LA LISTA       ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝");
            Console.WriteLine();

            if (lista.EstaVacia())
            {
                Console.WriteLine("⚠️  La lista está vacía. Agregue elementos primero.");
                return;
            }

            Console.WriteLine("Lista actual:");
            lista.MostrarLista();
            Console.WriteLine();

            int cantidad = lista.ContarElementos();
            Console.WriteLine($"📊 La lista contiene {cantidad} elemento(s).");
            Console.WriteLine();
            Console.WriteLine("Explicación:");
            Console.WriteLine("El algoritmo recorre cada nodo de la lista desde");
            Console.WriteLine("la cabeza hasta el final, incrementando un contador");
            Console.WriteLine("en cada salto hasta llegar a null.");
        }

        static void EjecutarEjercicio2(ListaEnlazada lista)
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║     EJERCICIO 2: INVERTIR LA LISTA ENLAZADA      ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝");
            Console.WriteLine();

            if (lista.EstaVacia())
            {
                Console.WriteLine("⚠️  La lista está vacía. Agregue elementos primero.");
                return;
            }

            Console.WriteLine("Lista ANTES de invertir:");
            lista.MostrarLista();
            Console.WriteLine();

            lista.InvertirLista();

            Console.WriteLine("Lista DESPUÉS de invertir:");
            lista.MostrarLista();
            Console.WriteLine();
            Console.WriteLine("✅ La lista ha sido invertida exitosamente.");
            Console.WriteLine();
            Console.WriteLine("Explicación:");
            Console.WriteLine("El algoritmo invierte los enlaces entre nodos,");
            Console.WriteLine("haciendo que el primer elemento sea el último");
            Console.WriteLine("y viceversa, usando tres punteros auxiliares:");
            Console.WriteLine("anterior, actual y siguiente.");
        }
    }
}