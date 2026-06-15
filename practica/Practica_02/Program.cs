// See https://aka.ms/new-console-template for more information

//Variables
using System.Timers;

string nombre;
double distancia;
int hora;
int tipoVehiculo;

double totalFinal = 0;
bool horaPico=false;

//Datos de los carros
string modeloDelCarro = "";
double tarifaBase = 0;
double costoKlm = 0;


//Ingreso de datos - almacenamiento
Console.WriteLine("Dame tu nombre");
nombre = Console.ReadLine();

Console.WriteLine("Cual es la distancia");
distancia = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("que hora es");
hora = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("tipo de vehiculo");
tipoVehiculo = Convert.ToInt32(Console.ReadLine()); 


switch (tipoVehiculo)
{
    case 1:
        modeloDelCarro = "Economico";
        tarifaBase = 2.00;
        costoKlm = 1.5;
        break;
    case 2:
        modeloDelCarro = "Confortable";
        tarifaBase = 3.00;
        costoKlm = 2;
        break;
    case 3:
        modeloDelCarro = "Premium";
        tarifaBase = 5.00;
        costoKlm = 3;
        break;
    case 4:
        modeloDelCarro = "Moto";
        tarifaBase = 1.50;
        costoKlm = 1;
        break;
    default:
        Console.WriteLine("alternativa no valida");
        break;
}


double FuncionCalcularPrecio (double tBase, double cKML, double dis, int hora)
{
    double subtotal1 = tBase + (cKML * dis);

    //vemos la hora
    if (hora >= 7 && hora <= 9 || hora >= 17 && hora <=20)
    {
        subtotal1 = subtotal1* 1.30;
        horaPico = true;
    }
    else
    {
        horaPico =false;
    }

    //vemos la distancia
    if (distancia > 15)
    {
        double descuento = subtotal1 * 0.05;
        subtotal1 = (subtotal1 - descuento);
    }
    
    //vemos el minimo
    if(subtotal1 < 5)
    {
        totalFinal = 5;
    }
    else
    {
        totalFinal = subtotal1;
    }

    return totalFinal;
}

Console.WriteLine($"{nombre} ,tienes que pagar: ");
Console.WriteLine(FuncionCalcularPrecio(tarifaBase, costoKlm, distancia, tipoVehiculo));


