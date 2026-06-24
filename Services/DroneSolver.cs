using DroneParcial.Models;

namespace DroneParcial.Services;

public class DroneSolver
{
    private readonly int[] movX =
    {
        -2, -2, 2, 2,
        -1, -1, 1, 1
    };

    private readonly int[] movY =
    {
        -1, 1, -1, 1,
        -2, 2, -2, 2
    };

    public int[,]? Resolver(
        int n,
        int inicioX,
        int inicioY,
        out List<Movimiento> movimientos)
    {
        movimientos = new List<Movimiento>();

        int[,] tablero = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                tablero[i, j] = -1;
            }
        }

        int alcanzables = ContarAlcanzables(n, inicioX, inicioY);

        tablero[inicioX, inicioY] = 0;

        bool exito = ResolverRecursivo(
            tablero,
            inicioX,
            inicioY,
            1,
            alcanzables);

        if (!exito)
        {
            return null;
        }

        movimientos = ObtenerMovimientos(tablero);

        return tablero;
    }

    private bool ResolverRecursivo(
        int[,] tablero,
        int x,
        int y,
        int paso,
        int objetivo)
    {
        if (paso == objetivo)
        {
            return true;
        }

        var candidatos = ObtenerCandidatosOrdenados(tablero, x, y);

        foreach (var candidato in candidatos)
        {
            tablero[candidato.x, candidato.y] = paso;

            if (ResolverRecursivo(
                tablero,
                candidato.x,
                candidato.y,
                paso + 1,
                objetivo))
            {
                return true;
            }

            tablero[candidato.x, candidato.y] = -1;
        }

        return false;
    }

    private List<(int x, int y)> ObtenerCandidatosOrdenados(
        int[,] tablero,
        int x,
        int y)
    {
        List<(int x, int y, int grado)> lista = new();

        for (int i = 0; i < 8; i++)
        {
            int nuevoX = x + movX[i];
            int nuevoY = y + movY[i];

            if (EsValido(tablero, nuevoX, nuevoY))
            {
                int grado = CalcularGrado(tablero, nuevoX, nuevoY);

                lista.Add((nuevoX, nuevoY, grado));
            }
        }

        return lista
            .OrderBy(c => c.grado)
            .Select(c => (c.x, c.y))
            .ToList();
    }

    private int CalcularGrado(
        int[,] tablero,
        int x,
        int y)
    {
        int grado = 0;

        for (int i = 0; i < 8; i++)
        {
            int nuevoX = x + movX[i];
            int nuevoY = y + movY[i];

            if (EsValido(tablero, nuevoX, nuevoY))
            {
                grado++;
            }
        }

        return grado;
    }

    private bool EsValido(
        int[,] tablero,
        int x,
        int y)
    {
        int n = tablero.GetLength(0);

        return x >= 0 &&
               y >= 0 &&
               x < n &&
               y < n &&
               tablero[x, y] == -1;
    }

    private int ContarAlcanzables(
        int n,
        int inicioX,
        int inicioY)
    {
        bool[,] visitado = new bool[n, n];

        DFS(inicioX, inicioY, visitado, n);

        int total = 0;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (visitado[i, j])
                {
                    total++;
                }
            }
        }

        return total;
    }

    private void DFS(
        int x,
        int y,
        bool[,] visitado,
        int n)
    {
        visitado[x, y] = true;

        for (int i = 0; i < 8; i++)
        {
            int nuevoX = x + movX[i];
            int nuevoY = y + movY[i];

            if (nuevoX >= 0 &&
                nuevoY >= 0 &&
                nuevoX < n &&
                nuevoY < n &&
                !visitado[nuevoX, nuevoY])
            {
                DFS(nuevoX, nuevoY, visitado, n);
            }
        }
    }

    private List<Movimiento> ObtenerMovimientos(
        int[,] tablero)
    {
        int n = tablero.GetLength(0);

        List<Movimiento> lista = new();

        for (int paso = 0; paso < n * n; paso++)
        {
            bool encontrado = false;

            for (int i = 0; i < n && !encontrado; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (tablero[i, j] == paso)
                    {
                        lista.Add(new Movimiento
                        {
                            Paso = paso,
                            X = i,
                            Y = j
                        });

                        encontrado = true;
                        break;
                    }
                }
            }
        }

        return lista;
    }
}
