class Pila:
    def __init__(self):
        self.pila = []

    def push(self, dato):
        self.pila.append(dato)

    def pop(self):
        if not self.pila:
            print("La pila está vacía")
            return None
        return self.pila.pop()

    def peek(self):
        if not self.pila:
            print("La pila está vacía")
            return None
        return self.pila[-1]

    def is_empty(self):
        return len(self.pila) == 0


# Ejemplo
p = Pila()
p.push(10)
p.push(20)
p.push(30)
print("Elemento superior:", p.peek())
print("Elemento eliminado:", p.pop())
print("Elemento superior ahora:", p.peek())
