using System.Collections.Generic;

public class Digimon
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Nivel { get; set; }
    public string Tipo { get; set; }
    public string Elemento { get; set; }

    // Relación 1 a muchos
    public virtual ICollection<Ataque> Ataques { get; set; }
}