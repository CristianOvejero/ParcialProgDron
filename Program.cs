using DroneParcial.Models;
using DroneParcial.Services;
using Microsoft.Extensions.Configuration;

IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

string connectionString =
    config.GetConnectionString("Postgres")
    ?? throw new Exception("No se encontró la cadena de conexión Postgres.");

Console.WriteLine("=== SIMULADOR DE DRON ===");

int n;

do
{
    Console.Write("Ingrese N (mayor o igual a 1): ");
}
while (!int.TryParse(Console.ReadLine(), out n) || n < 1);

int x;

do
{
    Console.Write($"Posición inicial X (entre 0 y {n - 1}): ");
}
while (!int.TryParse(Console.ReadLine(), out x) ||
       x < 0 ||
       x >= n);

int y;

do
{
    Console.Write($"Posición inicial Y (entre 0 y {n - 1}): ");
}
while (!int.TryParse(Console.ReadLine(), out y) ||
       y < 0 ||
       y >= n);

DroneSolver solver = new();

List<Movimiento> movimientos;

int[,]? tablero =
    solver.Resolver(
        n,
        x,
        y,
        out movimientos);

if (tablero == null)
{
    Console.WriteLine();
    Console.WriteLine("SIN SOLUCIÓN");
    return;
}

Console.WriteLine();
Console.WriteLine("RECORRIDO:");

for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        if (tablero[i, j] == -1)
        {
            Console.Write(" . ");
        }
        else
        {
            Console.Write($"{tablero[i, j],4}");
        }
    }

    Console.WriteLine();
}

DatabaseService db =
    new DatabaseService(connectionString);

int idGenerado =
    db.GuardarSimulacion(
        n,
        x,
        y,
        movimientos);

Console.WriteLine();
Console.WriteLine($"Simulación guardada. ID = {idGenerado}");

Console.WriteLine();
Console.WriteLine("ÚLTIMOS 5 MOVIMIENTOS:");

db.MostrarUltimosCinco(idGenerado);