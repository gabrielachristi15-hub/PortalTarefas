using PortalTarefas.Web.Validations;

namespace PortalTarefas.Tests;

public class PrazoFuturoAttributeTests
{
    private readonly PrazoFuturoAttribute _validacao = new();

    [Fact]
    public void DeveAceitarPrazoDeHoje()
    {
        Assert.True(_validacao.IsValid(DateTime.Today));
    }

    [Fact]
    public void DeveAceitarPrazoFuturo()
    {
        Assert.True(_validacao.IsValid(DateTime.Today.AddDays(1)));
    }

    [Fact]
    public void DeveRejeitarPrazoPassado()
    {
        Assert.False(_validacao.IsValid(DateTime.Today.AddDays(-1)));
    }

    [Fact]
    public void DeveAceitarValorNulo()
    {
        Assert.True(_validacao.IsValid(null));
    }

    [Fact]
    public void DeveRejeitarTipoInvalido()
    {
        Assert.False(_validacao.IsValid("amanha"));
    }
}
