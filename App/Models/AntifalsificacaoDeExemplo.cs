using Microsoft.AspNetCore.Antiforgery;

namespace App.Models
{
    /// <summary>
    /// Só existe no modo de exemplo (desenvolvimento com DADOS_DE_EXEMPLO=1), em que a página abre embutida na
    /// prévia do VS Code, sem cookie, e nada vai ao banco: os dados ficam na memória. Nesse modo o envio é aceito
    /// sem o código antifalsificação. Fora dele esta classe se recusa a nascer, e quem confere o código de todo
    /// envio é a proteção do template, ligada para o app inteiro no Program.cs.
    /// </summary>
    public class AntifalsificacaoDeExemplo : IAntiforgery
    {
        private static readonly AntiforgeryTokenSet SemCodigo =
            new("exemplo", "exemplo", "__RequestVerificationToken", "RequestVerificationToken");

        public AntifalsificacaoDeExemplo(IWebHostEnvironment ambiente, IConfiguration configuracao)
        {
            if (!DadosDeExemplo.Ligados(ambiente, configuracao))
                throw new InvalidOperationException("A conferência de exemplo só vale no modo de exemplo.");
        }

        public AntiforgeryTokenSet GetAndStoreTokens(HttpContext httpContext) => SemCodigo;

        public AntiforgeryTokenSet GetTokens(HttpContext httpContext) => SemCodigo;

        public Task<bool> IsRequestValidAsync(HttpContext httpContext) => Task.FromResult(true);

        public Task ValidateRequestAsync(HttpContext httpContext) => Task.CompletedTask;

        public void SetCookieTokenAndHeader(HttpContext httpContext)
        {
        }
    }
}
