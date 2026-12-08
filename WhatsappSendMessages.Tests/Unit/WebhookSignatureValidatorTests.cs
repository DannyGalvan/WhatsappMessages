using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using WhatsappSendMessages.Configurations.Options;
using WhatsappSendMessages.Services.Webhooks;

namespace WhatsappSendMessages.Tests.Unit;

public class WebhookSignatureValidatorTests
{
    private static readonly byte[] Body = Encoding.UTF8.GetBytes("""{"entry":[]}""");

    private static WebhookSignatureValidator Create(string? secret) =>
        new(Options.Create(new WhatsAppWebhookOptions { AppSecret = secret }));

    private static string Sign(string secret, byte[] body) =>
        "sha256=" + Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), body)).ToLowerInvariant();

    [Fact]
    public void SinAppSecret_NoValida()
    {
        Assert.True(Create(null).IsValid(Body, null));
    }

    [Fact]
    public void FirmaCorrecta_EsValida()
    {
        Assert.True(Create("secreto").IsValid(Body, Sign("secreto", Body)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("sha256=zz")]
    [InlineData("md5=abc")]
    public void FirmaAusenteOMalFormada_EsInvalida(string? header)
    {
        Assert.False(Create("secreto").IsValid(Body, header));
    }

    [Fact]
    public void FirmaConOtroSecreto_EsInvalida()
    {
        Assert.False(Create("secreto").IsValid(Body, Sign("otro", Body)));
    }
}
