namespace ProjetoFinalDSIICrud.Models
{
    public class Partida
    {
        public int IdPartida { get; set; }
        public int IdCampeonato { get; set; }
        public int IdEquipe1 { get; set; }
        public int IdEquipe2 { get; set; }
        public int Rodada { get; set; }
        public string Status { get; set; } = StatusPartida.Agendada;
        public DateTime DataHora { get; set; } = DateTime.Now;

        // Campos de apoio aos métodos registrarResultado() e definirVencedor()
        public int? PlacarEquipe1 { get; set; }
        public int? PlacarEquipe2 { get; set; }
        public int? IdVencedor { get; set; }   // null = empate ou partida sem resultado

        // registrarResultado()
        public void RegistrarResultado(int placarEquipe1, int placarEquipe2)
        {
            PlacarEquipe1 = placarEquipe1;
            PlacarEquipe2 = placarEquipe2;
            Status = StatusPartida.Finalizada;
            DefinirVencedor();
        }

        // definirVencedor()
        public void DefinirVencedor()
        {
            if (PlacarEquipe1 is null || PlacarEquipe2 is null)
            {
                IdVencedor = null;
                return;
            }

            if (PlacarEquipe1 > PlacarEquipe2) IdVencedor = IdEquipe1;
            else if (PlacarEquipe2 > PlacarEquipe1) IdVencedor = IdEquipe2;
            else IdVencedor = null; // empate
        }
    }

    public static class StatusPartida
    {
        public const string Agendada = "Agendada";
        public const string EmAndamento = "EmAndamento";
        public const string Finalizada = "Finalizada";
        public const string Cancelada = "Cancelada";

        public static readonly string[] Validos = { Agendada, EmAndamento, Finalizada, Cancelada };
    }

    public class ResultadoDto
    {
        public int PlacarEquipe1 { get; set; }
        public int PlacarEquipe2 { get; set; }
    }
}
