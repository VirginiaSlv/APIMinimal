namespace Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Horario
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdHorario { get; set; }
    public int DiaSemana { get; set; }
    public string HorarioAtendimento { get; set; } = string.Empty;

    public int IdMonitor { get; set; }
    public Monitoria? Monitor { get; set; }
}