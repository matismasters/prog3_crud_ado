namespace CrudAdo.Models
{
    // La entidad del dominio: representa una fila de la tabla 'animales'.
    // A diferencia del Dictionary<string, object> que devolvia la consola del
    // Safari, un Animal tiene tipos reales, lo cuida el compilador y concentra
    // las reglas del dominio en un solo lugar. Eso es encapsulamiento.
    public class Animal
    {
        public static readonly string[] EspeciesValidas = new string[] {
            "leon",
"suricata",
"facoquero",
"mandril",
"mono",
"jirafa",
"elefante",
"okapi",
"rinoceronte negro",
"orice",
"antilope",
"bufalo africano",
"guepardo",
"nu",
"cebra",
"hipopotamo",
"cocodrilo del nilo",
"calao",
"avestruz",
"flamenco",
"ciguena",
"buitre",
"serpiente",
"tortuga",
"pez",
"termita",
"gusano",
"larva",
"mariposa" };
        public int Id { get; set; }
        public string Especie { get; set; } = "";
        public char Sexo { get; set; }
        public string Reserva { get; set; } = "";
        public int Energia { get; set; }
        public DateTime FechaAlta { get; set; }

        // Helpers para mostrar datos
        public string SexoString => Sexo == 'M' ? "Masculino" : "Femenino";

        public string FechaAltaString => FechaAlta.ToString("yyyy-MM-dd HH:mm");

        public bool ValidacionesExtras => EspeciesValidas.Contains(Especie);
    }
}
