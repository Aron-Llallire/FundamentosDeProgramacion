Funcion r <- DniValido(dni)
    r <- (Longitud(dni) == 8)
FinFuncion

Algoritmo MesaDePartes
    Definir codigos, nombres, dnis, tipos Como Cadena
    Definir codigo, nombre, dni, tipo, buscado, temp Como Cadena
    Definir opcion, n, i, j Como Entero
    Definir encontrado Como Logico
    Dimension codigos[100], nombres[100], dnis[100], tipos[100]
    n <- 0
	
    Repetir
        Escribir "=== MESA DE PARTES ESSALUD ==="
        Escribir "1. Registrar"
        Escribir "2. Buscar por codigo"
        Escribir "3. Listar ordenado"
        Escribir "4. Salir"
        Leer opcion
		
        Segun opcion Hacer
            1:
                Escribir "Codigo (ej. ESS-001):"
                Leer codigo
                Escribir "Nombre del asegurado:"
                Leer nombre
                Escribir "DNI (8 digitos):"
                Leer dni
                Escribir "Tipo (Subsidio, Reclamo, Historia):"
                Leer tipo
                Si DniValido(dni) Entonces
                    n <- n + 1
                    codigos[n] <- Mayusculas(codigo)
                    nombres[n] <- nombre
                    dnis[n] <- dni
                    tipos[n] <- tipo
                    Escribir "Expediente guardado."
                Sino
                    Escribir "DNI invalido, debe tener 8 digitos."
                FinSi
            2:
                Escribir "Codigo a buscar:"
                Leer buscado
                buscado <- Mayusculas(buscado)
                encontrado <- Falso
                Para i <- 1 Hasta n Hacer
                    Si codigos[i] == buscado Entonces
                        Escribir codigos[i], " | ", nombres[i], " | ", dnis[i], " | ", tipos[i]
                        encontrado <- Verdadero
                    FinSi
                FinPara
                Si NO encontrado Entonces
                    Escribir "No se encontro."
                FinSi
            3:
                Para i <- 1 Hasta n-1 Hacer
                    Para j <- 1 Hasta n-i Hacer
                        Si codigos[j] > codigos[j+1] Entonces
                            temp <- codigos[j]
                            codigos[j] <- codigos[j+1]
                            codigos[j+1] <- temp
                            temp <- nombres[j]
                            nombres[j] <- nombres[j+1]
                            nombres[j+1] <- temp
                            temp <- dnis[j]
                            dnis[j] <- dnis[j+1]
                            dnis[j+1] <- temp
                            temp <- tipos[j]
                            tipos[j] <- tipos[j+1]
                            tipos[j+1] <- temp
                        FinSi
                    FinPara
                FinPara
                Para i <- 1 Hasta n Hacer
                    Escribir codigos[i], " | ", nombres[i], " | ", dnis[i], " | ", tipos[i]
                FinPara
            4:
                Escribir "Saliendo..."
            De Otro Modo:
                Escribir "Opcion no valida."
        FinSegun
    Hasta Que opcion == 4
FinAlgoritmo