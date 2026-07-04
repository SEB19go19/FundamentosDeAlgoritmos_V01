using System;


Console.Write("Ingrese el numero de viajes realizados en el dia");
int n = int.Parse(Console.ReadLine());

//creamso los arrays
double[] tarifas = new double[n];
bool[] picoHora = new bool[n];

//hacemos un bucle usando la cantidad de viajes realizados
for (int i = 0; i < n; i++)
{
    Console.WriteLine($"         Datos del viaje #{i + 1}      ");
    Console.WriteLine("=========================================");

    double distancia;
    int hora;
    int tipoVehiculo;
    bool datosValidos = false;

    do
    {
        //lee mos los datos
        Console.Write("Distancia del viaje: ");
        distancia = double.Parse(Console.ReadLine());

        Console.Write("Hora de salida (0-23): ");
        hora = int.Parse(Console.ReadLine());

        Console.WriteLine("Tipo de vehículo:");
        Console.WriteLine("  1. Económico\n  2. Confort\n  3. Premium\n  4. Moto");
        tipoVehiculo = int.Parse(Console.ReadLine());

        // usamso la funcion que he creado
        datosValidos = EsValido(distancia, hora, tipoVehiculo);

        if (!datosValidos)
        {
            Console.WriteLine("\nDatos inválidos detectados.");
            Console.WriteLine("- La distancia debe ser mayor a 0.");
            Console.WriteLine("- La hora debe estar en el rango de 0 a 23.");
            Console.WriteLine("- El tipo de vehículo debe ser una opción entre 1 y 4.\n");
        }

    } while (!datosValidos); // Repite 

    tarifas[i] = CalcularTarifa(distancia, hora, tipoVehiculo);
    picoHora[i] = EsHoraPico(hora);

    Console.WriteLine($"\n Los datos estan bien del viaje #{i + 1} -  Tarifa calculada: S/ {tarifas[i]}");
}

// Resumen total
Console.WriteLine("           RESUMEN FINAL DE CIERRE DE TURNO       ");
Console.WriteLine("=================================================");
Console.WriteLine($" Número total de viajes registrados : {n}");
Console.WriteLine($" Total ganado en el turno           : S/ {CalcularTotal(tarifas)}");
Console.WriteLine($" Tarifa promedio del día            : S/ {CalcularPromedio(tarifas)}");
Console.WriteLine($" Viaje más rentable (Máxima tarifa)  : S/ {EncontrarMaximo(tarifas)}");
Console.WriteLine($" Viaje más económico (Mínima tarifa) : S/ {EncontrarMinimo(tarifas)}");
Console.WriteLine($" Cantidad de viajes en hora pico     : {ContarHoraPico(picoHora)}");



static bool EsHoraPico(int hora)
{
    return (hora >= 7 && hora <= 9) || (hora >= 17 && hora <= 20);
}

static bool EsValido(double distancia, int hora, int tipoVehiculo)
{
    return distancia > 0 && (hora >= 0 && hora <= 23) && (tipoVehiculo >= 1 && tipoVehiculo <= 4);
}

static double CalcularTarifa(double distancia, int hora, int tipoVehiculo)
{
    double tarifaBase = 0;
    double costoKm = 0;

    switch (tipoVehiculo)
    {
        case 1:
            tarifaBase = 2.00; costoKm = 1.50; break;
        case 2:
            tarifaBase = 3.00; costoKm = 2.00; break;
        case 3: 
            tarifaBase = 5.00; costoKm = 3.00; break;
        case 4:
            tarifaBase = 1.50; costoKm = 1.00; break;
    }

    double subtotal = tarifaBase + (costoKm * distancia);

    if (EsHoraPico(hora))
    {
        subtotal *= 1.30;
    }

    if (distancia > 15)
    {
        double descuento = subtotal * 0.05;
        subtotal -= descuento;
    }

    double tarifaFinal = Math.Max(subtotal, 5.00);
    return Math.Round(tarifaFinal, 2);
}

static double CalcularTotal(double[] tarifas)
{
    double total = 0;
    foreach (double t in tarifas)
    {
        total += t;
    }
    return total;
}


static double CalcularPromedio(double[] tarifas)
{
    if (tarifas.Length == 0) return 0;
    return CalcularTotal(tarifas) / tarifas.Length;
}

//vemos el array y vemos el mayor
static double EncontrarMaximo(double[] tarifas)
{
    double max = tarifas[0];
    for (int i = 1; i < tarifas.Length; i++)
    {
        if (tarifas[i] > max)
        {
            max = tarifas[i];
        }
    }
    return max;
}

//vemos el array y vemos el menor
static double EncontrarMinimo(double[] tarifas)
{
    double min = tarifas[0];
    for (int i = 1; i < tarifas.Length; i++)
    {
        if (tarifas[i] < min)
        {
            min = tarifas[i];
        }
    }
    return min;
}

//nos devuelve un int con la cantidad de servicios tomados en la hroa pico
static int ContarHoraPico(bool[] picoHora)
{
    int contador = 0;
    foreach (bool esPico in picoHora)
    {
        if (esPico)
        {
            contador++;
        }
    }
    return contador;
}