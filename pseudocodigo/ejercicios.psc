Funcion r <- esPar(n)
    r <- n MOD 2 = 0
FinFuncion

Funcion f <- factorial(n)
    f <- 1
    Para i <- 1 Hasta n
        f <- f * i
    FinPara
FinFuncion

Funcion MostrarLinea(c, n)
    Para i <- 1 Hasta n
        Escribir Sin Saltar c
    FinPara
    Escribir ""
FinFuncion

Proceso prueba
    MostrarLinea("*", 10)
    Escribir esPar(4)
    Escribir factorial(5)
FinProceso