class Pila {
    constructor() {
        this.pila = [];
    }

    push(dato) {
        this.pila.push(dato);
    }

    pop() {
        if (this.pila.length === 0) {
            console.log("La pila está vacía");
            return null;
        }
        return this.pila.pop();
    }

    peek() {
        if (this.pila.length === 0) {
            console.log("La pila está vacía");
            return null;
        }
        return this.pila[this.pila.length - 1];
    }

    isEmpty() {
        return this.pila.length === 0;
    }
}

// Ejemplo
let pila = new Pila();
pila.push(10);
pila.push(20);
pila.push(30);
console.log("Elemento superior:", pila.peek());
console.log("Elemento eliminado:", pila.pop());
console.log("Elemento superior ahora:", pila.peek());
