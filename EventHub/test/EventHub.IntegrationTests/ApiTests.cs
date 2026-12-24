using System.Net;

namespace EventHub.IntegrationTests;

public class ApiTests
{
    // Local unit-test runs do not need a server. CI sets the URL after migrations.
    public class ApiFactAttribute : FactAttribute
    {
        public ApiFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EVENTHUB_URL")))
                Skip = "Set EVENTHUB_URL to run the HTTP tests against a disposable database.";
        }
    }

    private static HttpClient Client() => new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        BaseAddress = new Uri(Environment.GetEnvironmentVariable("EVENTHUB_URL")!),
        Timeout = TimeSpan.FromSeconds(15)
    };

    [ApiFact]
    public async Task La_api_puede_consultar_postgres()
    {
        using var client = Client();
        using var response = await client.GetAsync("/health/ready");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [ApiFact]
    public async Task El_catalogo_publico_devuelve_json()
    {
        using var client = Client();
        using var response = await client.GetAsync("/api/eventos");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        using var json = System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStreamAsync());
        Assert.True(json.RootElement.ValueKind is System.Text.Json.JsonValueKind.Array
            or System.Text.Json.JsonValueKind.Object);
    }

    [ApiFact]
    public async Task Mis_tickets_requiere_autenticacion()
    {
        using var client = Client();
        using var response = await client.GetAsync("/api/usuarios/me/tickets");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains(response.Headers.WwwAuthenticate, h => h.Scheme == "Bearer");
    }
}
