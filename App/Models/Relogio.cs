namespace App.Models
{
    /// <summary>Datas no horário de Brasília, seja qual for o fuso da máquina onde o app roda.</summary>
    public static class Relogio
    {
        private static readonly TimeZoneInfo Brasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        public static DateTime Agora => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Brasilia);

        public static DateTime Hoje => Agora.Date;
    }
}
