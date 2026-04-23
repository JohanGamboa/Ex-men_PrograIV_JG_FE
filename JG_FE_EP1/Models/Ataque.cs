using System.ComponentModel.DataAnnotations;

public class Ataque
{
    public int Id { get; set; }
    public string NombreAtaque { get; set; }
    public string TipoAtaque { get; set; }
    public int PoderBase { get; set; }

    [Required]
    public int DigimonId { get; set; }


    public virtual Digimon Digimon { get; set; }
}