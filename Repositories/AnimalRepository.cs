using Microsoft.Data.Sqlite;
using CrudAdo.Models;

namespace CrudAdo.Repositories
{
    // El repositorio concentra TODO el acceso a la base para la entidad Animal.
    // El resto del programa le pide animales y nunca toca el SQL directamente.
    // Fijate que cada metodo repite la misma estructura: abrir conexion (using),
    // armar el comando, agregar parametros uno por uno, ejecutar y -en los que
    // leen- mapear la fila al objeto propiedad por propiedad. Ese trabajo
    // repetido (el "boilerplate") es uno de los dolores que despues nos resuelve
    // Entity Framework.
    public class AnimalRepository
    {
        private readonly string _connectionString;

        public AnimalRepository(IConfiguration configuration)
        {
            string? cs = configuration.GetConnectionString("Animales");
            _connectionString = cs ?? throw new InvalidOperationException(
                "Falta el connection string 'Animales' en appsettings.json");
        }

        // Crea la tabla si no existe y siembra datos de ejemplo la primera vez.
        // Esto lo hacemos a mano, en SQL, separado de la clase Animal: nada
        // garantiza que la tabla y la clase coincidan. Mantener esa
        // correspondencia es justamente lo que EF resuelve con migraciones.
        public void InicializarBaseSiHaceFalta()
        {
            using (SqliteConnection conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                string crear = @"
                    CREATE TABLE IF NOT EXISTS animales (
                        id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        especie     TEXT    NOT NULL,
                        sexo        TEXT    NOT NULL,
                        reserva     TEXT    NOT NULL,
                        energia     INTEGER NOT NULL,
                        fecha_alta  TEXT    NOT NULL DEFAULT (datetime('now'))
                    );";

                using (SqliteCommand comando = new SqliteCommand(crear, conexion))
                {
                    comando.ExecuteNonQuery();
                }

                // Sembrar solo si la tabla esta vacia.
                using (SqliteCommand contar = new SqliteCommand("SELECT COUNT(*) FROM animales", conexion))
                {
                    long cantidad = Convert.ToInt64(contar.ExecuteScalar());
                    if (cantidad == 0)
                    {
                        string seed = @"
                            INSERT INTO animales (especie, sexo, reserva, energia) VALUES
                                ('leon',     'M', 'serengeti',  80),
                                ('leon',     'H', 'masai_mara',  75),
                                ('tortuga',  'H', 'galapagos',   40),
                                ('pinguino', 'M', 'patagonia',   60);";

                        using (SqliteCommand insertar = new SqliteCommand(seed, conexion))
                        {
                            insertar.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        // LEER TODOS.  SELECT -> recorrer el reader -> mapear cada fila a un Animal.
        public List<Animal> ObtenerTodos()
        {
            List<Animal> animales = new List<Animal>();

            using (SqliteConnection conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                string sql = "SELECT id, especie, sexo, reserva, energia, fecha_alta FROM animales ORDER BY id";

                using (SqliteCommand comando = new SqliteCommand(sql, conexion))
                using (SqliteDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        animales.Add(MapearAnimal(reader));
                    }
                }
            }

            return animales;
        }

        public List<Animal> ObtenerPorEspecie(string especie)
        {
            List<Animal> animales = new List<Animal>();

            using (SqliteConnection conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                string sql = $"SELECT id, especie, sexo, reserva, energia, fecha_alta FROM animales WHERE especie = '{especie}' ORDER BY id";

                using (SqliteCommand comando = new SqliteCommand(sql, conexion))
                using (SqliteDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        animales.Add(MapearAnimal(reader));
                    }
                }
            }

            return animales;
        }

        // LEER UNO POR ID.  El valor que viene de afuera viaja como parametro,
        // nunca concatenado al SQL: asi es imposible inyectar SQL.
        public Animal? ObtenerPorId(int id)
        {
            using (SqliteConnection conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                string sql = "SELECT id, especie, sexo, reserva, energia, fecha_alta FROM animales WHERE id = @id";

                using (SqliteCommand comando = new SqliteCommand(sql, conexion))
                {
                    SqliteParameter pId = new SqliteParameter("@id", SqliteType.Integer);
                    pId.Value = id;
                    comando.Parameters.Add(pId);

                    using (SqliteDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapearAnimal(reader);
                        }
                    }
                }
            }

            return null;  // no habia un animal con ese id
        }

        // CREAR.  El camino inverso al mapeo: del objeto a los parametros del INSERT.
        // No mandamos id ni fecha_alta: el id lo genera la base (AUTOINCREMENT) y
        // fecha_alta tiene un valor por defecto.
        public void Crear(Animal animal)
        {
            using (SqliteConnection conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                string sql = @"INSERT INTO animales (especie, sexo, reserva, energia)
                               VALUES (@especie, @sexo, @reserva, @energia)";

                using (SqliteCommand comando = new SqliteCommand(sql, conexion))
                {
                    comando.Parameters.Add(new SqliteParameter("@especie", SqliteType.Text)    { Value = animal.Especie });
                    comando.Parameters.Add(new SqliteParameter("@sexo",    SqliteType.Text)    { Value = animal.Sexo.ToString() });
                    comando.Parameters.Add(new SqliteParameter("@reserva", SqliteType.Text)    { Value = animal.Reserva });
                    comando.Parameters.Add(new SqliteParameter("@energia", SqliteType.Integer) { Value = animal.Energia });

                    comando.ExecuteNonQuery();
                }
            }
        }

        // ACTUALIZAR.  Mismo molde que Crear, con un parametro extra para el WHERE.
        public void Actualizar(Animal animal)
        {
            using (SqliteConnection conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                string sql = @"UPDATE animales
                               SET especie = @especie, sexo = @sexo,
                                   reserva = @reserva, energia = @energia
                               WHERE id = @id";

                using (SqliteCommand comando = new SqliteCommand(sql, conexion))
                {
                    comando.Parameters.Add(new SqliteParameter("@especie", SqliteType.Text)    { Value = animal.Especie });
                    comando.Parameters.Add(new SqliteParameter("@sexo",    SqliteType.Text)    { Value = animal.Sexo.ToString() });
                    comando.Parameters.Add(new SqliteParameter("@reserva", SqliteType.Text)    { Value = animal.Reserva });
                    comando.Parameters.Add(new SqliteParameter("@energia", SqliteType.Integer) { Value = animal.Energia });
                    comando.Parameters.Add(new SqliteParameter("@id",      SqliteType.Integer) { Value = animal.Id });

                    comando.ExecuteNonQuery();
                }
            }
        }

        // BORRAR.  Un solo parametro: el id del WHERE.
        public void Eliminar(int id)
        {
            using (SqliteConnection conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();

                string sql = "DELETE FROM animales WHERE id = @id";

                using (SqliteCommand comando = new SqliteCommand(sql, conexion))
                {
                    comando.Parameters.Add(new SqliteParameter("@id", SqliteType.Integer) { Value = id });
                    comando.ExecuteNonQuery();
                }
            }
        }

        // Seleccionamos todas las especies distintas
        public List<string> ObtenerEspeciesDistintas()
        {
            List<string> especies = new List<string>();
            using (SqliteConnection conexion = new SqliteConnection(_connectionString))
            {
                conexion.Open();
                string sql = "SELECT DISTINCT especie FROM animales ORDER BY especie";
                using (SqliteCommand comando = new SqliteCommand(sql, conexion))
                using (SqliteDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        especies.Add(reader.GetString(0));
                    }
                }
            }   
            return especies;
        }

        // El mapeo manual: convierte la fila actual del reader en un Animal,
        // propiedad por propiedad. Aca el dato pasa de "columna sin tipo" a
        // "propiedad tipada". Si la entidad tuviera 20 propiedades, serian 20
        // lineas, y este trabajo se repite en cada metodo que lee.
        private Animal MapearAnimal(SqliteDataReader reader)
        {
            Animal animal = new Animal();

            animal.Id = reader.GetInt32(reader.GetOrdinal("id"));
            animal.Especie = reader.GetString(reader.GetOrdinal("especie"));
            animal.Sexo = reader.GetString(reader.GetOrdinal("sexo"))[0];
            animal.Reserva = reader.GetString(reader.GetOrdinal("reserva"));
            animal.Energia = reader.GetInt32(reader.GetOrdinal("energia"));
            animal.FechaAlta = reader.GetDateTime(reader.GetOrdinal("fecha_alta"));

            return animal;
        }
    }
}
