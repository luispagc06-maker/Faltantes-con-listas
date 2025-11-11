#include <iostream>
#include <list>
using namespace std;

class Pila {
    list<int> pila;

public:
    void push(int dato) {
        pila.push_back(dato);
    }

    int pop() {
        if (pila.empty()) {
            cout << "La pila está vacía" << endl;
            return -1;
        }
        int valor = pila.back();
        pila.pop_back();
        return valor;
    }

    int peek() {
        if (pila.empty()) {
            cout << "La pila está vacía" << endl;
            return -1;
        }
        return pila.back();
    }

    bool isEmpty() {
        return pila.empty();
    }
};

int main() {
    Pila pila;
    pila.push(10);
    pila.push(20);
    pila.push(30);

    cout << "Elemento superior: " << pila.peek() << endl;
    cout << "Elemento eliminado: " << pila.pop() << endl;
    cout << "Elemento superior ahora: " << pila.peek() << endl;
}
