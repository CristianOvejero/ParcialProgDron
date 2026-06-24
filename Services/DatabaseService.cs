using DroneParcial.Models;
using Npgsql;

namespace DroneParcial.Services;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int GuardarSimulacion(
        int n,
        int x,
        int y,
        List<Movimiento> movimientos)
    {
        using var conexion =
            new NpgsqlConnection(_connectionString);

        conexion.Open();

        using var transaccion =
            conexion.BeginTransaction();

        try
        {
            int masterId;

            string sqlMaster =
            """
            INSERT INTO tb_master_control
            (
                n,
                coord_x,
                coord_y
            )
            VALUES
            (
                @n,
                @x,
                @y
            )
            RETURNING id;
            """;

            using (var cmd =
                new NpgsqlCommand(
                    sqlMaster,
                    conexion,
                    transaccion))
            {
                cmd.Parameters.AddWithValue("n", n);
                cmd.Parameters.AddWithValue("x", x);
                cmd.Parameters.AddWithValue("y", y);

                masterId =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());
            }

            int i = 0;

            while (i < movimientos.Count)
            {
                Movimiento mov = movimientos[i];

                int pasoOfuscado;

                if (mov.Paso % 2 == 0)
                {
                    pasoOfuscado = mov.Paso * 2;
                }
                else
                {
                    pasoOfuscado = -mov.Paso;
                }

                string sqlDetalle =
                """
                INSERT INTO tb_det_log
                (
                    master_id,
                    paso,
                    coord_x,
                    coord_y
                )
                VALUES
                (
                    @master,
                    @paso,
                    @x,
                    @y
                );
                """;

                using var cmdDet =
                    new NpgsqlCommand(
                        sqlDetalle,
                        conexion,
                        transaccion);

                cmdDet.Parameters.AddWithValue(
                    "master",
                    masterId);

                cmdDet.Parameters.AddWithValue(
                    "paso",
                    pasoOfuscado);

                cmdDet.Parameters.AddWithValue(
                    "x",
                    mov.X);

                cmdDet.Parameters.AddWithValue(
                    "y",
                    mov.Y);

                cmdDet.ExecuteNonQuery();

                i++;
            }

            transaccion.Commit();

            return masterId;
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    public void MostrarUltimosCinco(
        int masterId)
    {
        using var conexion =
            new NpgsqlConnection(_connectionString);

        conexion.Open();

        string sql =
        """
        SELECT
            paso,
            coord_x,
            coord_y
        FROM tb_det_log
        WHERE master_id = @id
        ORDER BY id DESC
        LIMIT 5;
        """;

        using var cmd =
            new NpgsqlCommand(
                sql,
                conexion);

        cmd.Parameters.AddWithValue(
            "id",
            masterId);

        using var reader =
            cmd.ExecuteReader();

        while (reader.Read())
        {
            int pasoGuardado =
                reader.GetInt32(0);

            int coordX =
                reader.GetInt32(1);

            int coordY =
                reader.GetInt32(2);

            int pasoReal;

            if (pasoGuardado < 0)
            {
                pasoReal = pasoGuardado * -1;
            }
            else
            {
                pasoReal = pasoGuardado / 2;
            }

            Console.WriteLine(
                $"Paso: {pasoReal} -> ({coordX},{coordY})");
        }
    }
}