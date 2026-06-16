// 1. Una empresa desea desarrollar un programa en C# para analizar información de
// sus empleados. Primero, se deberá ingresar un número entero N, que representa la
// cantidad de empleados a procesar.
// Luego, para cada uno de los empleados, el programa deberá solicitar la edad y su
// sueldo
// El programa debe calcular:
// Cantidad de empleados mayores de 60 años
// Cantidad de empleados menores o iguales a 60 años
// Promedio de sueldos de todos los empleados
// Finaclmente mostrar los resultados obtenidos.
// int mayoresto60=0;
// int menoresto60=0;
// int sumasueldo=0;
// int Promediosueldo=0;
// Console.WriteLine("ingrese cantidad de empleados");
// int N =Convert.ToInt32(Console.ReadLine());

// for(int i=0;i<N; i++)
// {
//   Console.WriteLine("Ingrese la edad ");
//   int edad =Convert.ToInt32(Console.ReadLine());
//     if (edad<=60)
//     {
//         menoresto60=menoresto60+1;
//     }
//     else
//     {
//         mayoresto60=mayoresto60+1;
//     }
//     ;
//   Console.WriteLine("Ingrese el Sueldo ");
//   int sueldo =Convert.ToInt32(Console.ReadLine());  
//    sumasueldo=sumasueldo+sueldo; 
// };
//  Promediosueldo=sumasueldo/N;
//  Console.WriteLine($"La empresa cuenta con {mayoresto60} empleado mayor a 60 años "+ 
//  $"y  con {menoresto60} empleado menor a 60 años El promedio de sueldos es {Promediosueldo} ");

// 2. Se desea desarrollar un programa para el organismo ANSES que permita
// clasificar a las personas que se acogen a la jubilación.
// El programa deberá permitir el ingreso de datos de manera indeterminada, es
// decir, no se conoce previamente la cantidad de personas a procesar.
// La carga de datos finalizará cuando el usuario ingrese una edad igual a 0.
// Por cada persona, se deberán ingresar la edad y años de servicio
// Luego deberá determinar el tipo de jubilación que le corresponde según las
// siguientes condiciones:
// • Jubilación por Edad:
// Personas de 65 años o más y con menos de 30 años de servicio.
// • Jubilación por Antigüedad Joven:
// Personas de 64 años o menos y con más de 30 años de servicio.
// • Jubilación por Antigüedad Adulta:
// Personas de 65 años o más y con 30 años o más de servicio.
// Al finalizar la carga de datos, el programa deberá:
// Mostrar la cantidad de personas en cada tipo de jubilación.
// Informar el total de personas procesadas


// int jubilaciónporEdad=0;
// int jubilaciónporAntiguedad=0;
// int jubilaciónporAntiguedad_Adulta=0;
// int cantidadPersonasProcesadas=0;
// int Edadanses=1;
// Console.WriteLine("Bienvenido a anses");


// while (Edadanses!= 0)
// {
// Console.WriteLine("Ingrese edad");
//   Edadanses=Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("Ingrese años de servicios");
// int añosServicios=Convert.ToInt32(Console.ReadLine());
//  cantidadPersonasProcesadas++;
//     if (Edadanses>65 &&añosServicios<30)
//     {
//         jubilaciónporEdad++;
//     }else if(Edadanses<=64 && añosServicios>30){
//         jubilaciónporAntiguedad++;
//     }
//     else if(Edadanses>=65&& añosServicios >=30)
//     {
//         jubilaciónporAntiguedad_Adulta++;
//     }
// };

// Console.WriteLine($"cantidad de personas por edad {jubilaciónporEdad}");
// Console.WriteLine($"cantidad de personas por antiguedad {jubilaciónporAntiguedad}");
// Console.WriteLine($"cantidad de personas por antiguedad adulta {jubilaciónporAntiguedad_Adulta}");
// Console.WriteLine($"Cantidad de personas procesadas {cantidadPersonasProcesadas}");

// 3. Dado dos valores enteros que representan los límites de un intervalo cerrado [A, B],
// se solicita ingresar dichos valores por teclado.
// Luego, el programa deberá:
// Ingresar una cantidad indeterminada de valores enteros y la carga de datos finalizará
// cuando se ingrese el valor cero.
// Determinar cuántos de los valores ingresados se encuentran dentro del intervalo [A, B]
// y cuántos se encuentran fuera del mismo.
// Calcular la cantidad total de valores ingresados (sin contar el cero).
// Finalmente mostrar por pantalla:
// La cantidad de valores que están dentro del intervalo.
// La cantidad de valores que están fuera del intervalo.
// La cantidad total de valores ingresados.
using System;


int A, B;
int numero;
int dentro = 0;
int fuera = 0;
int total = 0;


    Console.Write("Ingrese el límite inferior A: ");
    A = Convert.ToInt32(Console.ReadLine());

    Console.Write("Ingrese el límite superior B: ");
    B = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Ingrese números (0 para finalizar): ");
    numero = Convert.ToInt32(Console.ReadLine());

    while (numero != 0)
    {
        total++;

        if (numero >= A && numero <= B)
        {
            dentro++;
        }
        else
        {
            fuera++;
        }

        numero = Convert.ToInt32(Console.ReadLine());
    }

    Console.WriteLine("Cantidad dentro del intervalo: " + dentro);
    Console.WriteLine("Cantidad fuera del intervalo: " + fuera);
    Console.WriteLine("Cantidad total de valores ingresados: " + total);






// METODOS

// 4. Se desea desarrollar un programa en C# que permita registrar el paso de vehículos
// por un puesto de peaje.
// El sistema debe considerar los siguientes tipos de vehículos y sus respectivas tarifas:
// • Código 1: Autos → $1500
// • Código 2: Camionetas → $2000
// • Código 3: Motos → $1000
// El programa deberá permitir ingresar de forma repetitiva el tipo de vehículo mediante
// su código y la carga de datos finalizará cuando el usuario ingrese el valor 0.
// Por cada vehículo ingresado, se deberá:
// Contabilizar la cantidad de vehículos por tipo.
// Calcular la cantidad total de vehículos que pasaron por el peaje.
// Determinar el porcentaje que representa cada tipo de vehículo respecto del total.
// Calcular la recaudación total por cada tipo de vehículo.
// Calcular la recaudación total general.
// Finalmente, el programa deberá mostrar todos los resultados obtenidos.

// using System.Data;

// int Autos=0;
// int totalautos=0;
// int Camionetas=0;
// int totalCamioneta=0;
// int Motos=0;
// int totalMotos=0;
// int reacaudacionTotal=0;
// int totalvehiculos=0;
//  int codigo=1;

// while(codigo!=0)

// {
//     Console.WriteLine("Ingrese el codigo");
//      codigo=Convert.ToInt32(Console.ReadLine());
//     switch (codigo)
//     {
//         case 1:
//         Autos++;
//         totalautos= totalautos+1500;
//         reacaudacionTotal=reacaudacionTotal+1500;
//         totalvehiculos++;
//         break;
//         case 2:
//         Camionetas++;
//         totalCamioneta=totalCamioneta+2000;
//         reacaudacionTotal=reacaudacionTotal+2000;
//         totalvehiculos++;
//         break;
//         case 3:
//         Motos++;
//         totalMotos=totalMotos+1000;
//         reacaudacionTotal=reacaudacionTotal+1000;
//         totalvehiculos++;
//         break;
//         default:
//         Console.WriteLine("Error en la operacion");
//         break;
//     }
    
// }
// double porcentajeAutos = (double)Autos * 100 / totalvehiculos;
// double porcentajecamionetas=(double)Camionetas*100/totalvehiculos;
// double porcentajeMotos=(double)Motos*100/totalvehiculos;
// Console.WriteLine("cantidad de autos registrados "+Autos);
// Console.WriteLine("Cantidad de camionetas registrados "+Camionetas);
// Console.WriteLine("Cantidad de motos registradas "+Motos);
// Console.WriteLine("Cantidad de vehiculos que pasaron por el peaje "+totalvehiculos);
// Console.WriteLine("recaudado de autos es "+totalautos);
// Console.WriteLine("recaudado de camionetas es "+totalCamioneta);
// Console.WriteLine("recaudado de motos es "+totalMotos);
// Console.WriteLine("Total recaudado es "+ reacaudacionTotal);
// Console.WriteLine("El porcentaje Autos que pasaron "+porcentajeAutos+"%");
// Console.WriteLine("El porcentaje camionetas que pasaron "+porcentajecamionetas+"%");
// Console.WriteLine("El porcentaje de Motos que pasaron "+porcentajeMotos+"%");



// 5. Se desea desarrollar un programa en C# para la veterinaria Cruz Morada que
// permita calcular el costo de los servicios brindados a una mascota.
// El usuario deberá ingresar una opción según el servicio requerido:
// 1: Servicio de baño → $10.000
// 2: Servicio de peluquería → $15.000
// 3: Vacunación → $20.000
// 4: Baño + Peluquería + Vacunación
// 0: Salir
// El programa deberá determinar el costo total según el servicio seleccionado y en el
// caso de la opción combinada, se deberá calcular el total sumando el valor de cada
// servicio correspondiente.
// Si la opción ingresada no es válida, mostrar un mensaje de error y finalmente, el
// programa deberá:
// Mostrar el monto total a pagar por el propietario de la mascota.

// Console.WriteLine("Bienvenido ala vetrinaria Cruz");
// int opcion=1;
// int factura=0;
// while (opcion != 0)
// {
//     Console.WriteLine("1:servicio de baño ->$10.000");
//     Console.WriteLine("2:servicio de peluqueria ->$15.000 ");
//     Console.WriteLine("3:Vacunacion -> $20.000");
//     Console.WriteLine("4:baño +peluqueria+vacunacion");
//     Console.WriteLine("0:Salir");
//     opcion=Convert.ToInt32(Console.ReadLine());
//     switch (opcion)
//     {
//         case 1:
//         factura=factura+10000;
//         break;
//         case 2:
//         factura=factura+15000;
//         break;
//         case 3:
//         factura=factura+20000;
//         break;
//         case 4:
//         factura=factura+10000+20000+15000;
//         break;
//         default:
//         Console.WriteLine("la opcion ingresada es invalida");
//         break;
//     }
// }
// Console.WriteLine("El total a pagar es "+factura+"$");

//  se tiene dos matrices de orden mn de valores enteros 
// A) solicitar al usuario el valo de m y n llenar con 0 la matriz a
// B)Realizar la carga de elemento de la matriz a 
// C) analizar cada elemento de la matriz B si es impar negativo o multiplo de 10 en caso de que asi sea darle
// ala matriz a el valor 1 caso contrario el valor 7 
// D)listar la matriz a
Console.WriteLine("Cantida de finlas");
int fila=int.Parse(Console.ReadLine()!);

Console.WriteLine("Cantida de Columnas");
int columna=int.Parse(Console.ReadLine()!);

int [,] matrizA=new int [fila,columna];
int [,]matrizB=new int[fila,columna];

// Carga
for(int i = 0; i < fila; i++)
{
    for(int c = 0; i < matrizA.GetLength(i); c++)
    {
        matrizA[i,c]=0;
    }
    ;
}
for(int i = 0; i < fila; i++)
{
    for(int c = 0; i < matrizA.GetLength(i); c++)
    {
        Console.WriteLine("|",matrizA[i,c],"|");
    }
    ;
}

;
