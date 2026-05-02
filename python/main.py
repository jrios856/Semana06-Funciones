# =========================
# FUNCIONES BÁSICAS
# =========================

def mostrar_linea(c, n):
    print(c * n)

def es_par(n):
    return n % 2 == 0

def factorial(n):
    f = 1
    for i in range(1, n + 1):
        f *= i
    return f

def max_de3(a, b, c):
    return max(a, b, c)

def conv_temp(c):
    return (c * 9/5) + 32

def area_rect(b, h):
    return b * h


# =========================
# PRUEBAS
# =========================

print("=== PRUEBAS ===")
mostrar_linea('*', 10)
print("Es par:", es_par(4))
print("Factorial:", factorial(5))
print("Max de 3:", max_de3(3, 7, 5))
print("Fahrenheit:", conv_temp(30))
print("Área rect:", area_rect(5, 4))


# =========================
# RETO FINAL (MODULAR)
# =========================

def leer_nota():
    while True:
        entrada = input("Ingresa nota (0-20): ")

        if entrada == "":
            print("⚠️ No puedes dejar vacío")
            continue

        try:
            n = float(entrada)
            if 0 <= n <= 20:
                return n
            else:
                print("⚠️ Nota fuera de rango (0-20)")
        except:
            print("⚠️ Ingresa un número válido")


def es_aprobado(n):
    return n >= 11


def clasificar(n):
    if n >= 17:
        return "Excelente"
    elif n >= 14:
        return "Bueno"
    elif n >= 11:
        return "Aprobado"
    else:
        return "Desaprobado"


def calcular_promedio(suma, n):
    return suma / n


print("\n=== RETO FINAL ===")

notas = []

for i in range(5):
    print(f"\nNota {i+1}:")
    n = leer_nota()
    notas.append(n)


# RESULTADOS
suma = sum(notas)
prom = calcular_promedio(suma, len(notas))
mayor = max(notas)
menor = min(notas)
aprobados = sum(1 for n in notas if es_aprobado(n))

print("\n--- RESULTADOS ---")
print("Promedio:", round(prom, 2))
print("Mayor:", mayor)
print("Menor:", menor)
print("Aprobados:", aprobados)

print("\nClasificaciones:")
for n in notas:
    print(n, "->", clasificar(n))