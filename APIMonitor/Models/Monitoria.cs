using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models;

public class Monitoria
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdMonitor { get; set; }
    public string RA { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Apelido { get; set; } = string.Empty;

    public ICollection<Horario> Horarios { get; set; } = new List<Horario>();
}