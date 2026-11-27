namespace PortalTarefas.Tests;

public class PipelineGateTests
{
    [Fact]
    public void DeveBloquearPublicacaoQuandoFalhaDeliberadaForSolicitada()
    {
        var simularFalha = Environment.GetEnvironmentVariable("SIMULAR_FALHA_TESTE");

        Assert.False(
            string.Equals(simularFalha, "true", StringComparison.OrdinalIgnoreCase),
            "Falha deliberada para validar o bloqueio da publicação."
        );
    }
}
