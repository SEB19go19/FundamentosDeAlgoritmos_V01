// See https://aka.ms/new-console-template for more information

Console.WriteLine("dame tu peso porfavor");
float peso = Convert.ToSingle(Console.ReadLine());
Console.WriteLine("dame tu altura en metros");
float altura = Convert.ToSingle(Console.ReadLine());

float imc = peso / (altura*altura);

if (imc <18.5f)
{
    Console.WriteLine("Bajo peso");
}
if (18.5f < imc && imc <25)
{
    Console.WriteLine("Peso normal");
}
if (25f <= imc && imc < 30)
{
    Console.WriteLine("Sobrepeso");
}
if ( imc >=30)
{
    Console.WriteLine("Obesidad");
}