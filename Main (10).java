import java.util.LinkedList;

public class Main {
    static class Pila {
        LinkedList<Integer> lista = new LinkedList<>();

        void push(int dato) {
            lista.addLast(dato); // agrega al final (cima de la pila)
        }

        int pop() {
            if (lista.isEmpty()) {
                System.out.println("La pila está vacía");
                return -1;
            }
            return lista.removeLast(); // elimina el último elemento
        }

        int peek() {
            if (lista.isEmpty()) {
                System.out.println("La pila está vacía");
                return -1;
            }
            return lista.getLast();
        }

        boolean isEmpty() {
            return lista.isEmpty();
        }
    }

    public static void main(String[] args) {
        Pila pila = new Pila();
        pila.push(10);
        pila.push(20);
        pila.push(30);

        System.out.println("Elemento superior: " + pila.peek());
        System.out.println("Elemento eliminado: " + pila.pop());
        System.out.println("Elemento superior ahora: " + pila.peek());
    }
}
