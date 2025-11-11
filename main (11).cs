using System;
using System.Collections.Generic;

class Pila {
    List<int> pila = new List<int>();

    public void Push(int dato) {
        pila.Add(dato);
    }

    public int Pop() {
        if (pila.Count == 0) {
            Console.WriteLine("La pila está vacía");
            return -1;
        }
        int valor = pila[pila.Count - 1];
        pila.RemoveAt(pila.Count - 1);
        return valor;
    }

    public int Peek() {
        if (pila.Count == 0) {
            Console.WriteLine("La pila está vacía");
            return -1;
        }
        return pila[pila.Count - 1];
    }

    public bool IsEmpty() {
        return pila.Count == 0;
    }
}

class Program {
    static void Main() {
        Pila pila = new Pila();
        pila.Push(10);
        pila.Push(20);
        pila.Push(30);
        Console.WriteLine("Elemento superior: " + pila.Peek());
        Console.WriteLine("Elemento eliminado: " + pila.Pop());
        Console.WriteLine("Elemento superior ahora: " + pila.Peek());
    }
}
