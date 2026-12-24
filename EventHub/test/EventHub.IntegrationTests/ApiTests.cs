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

    [ApiFact]
    public async Task No_se_puede_crear_un_evento_sin_iniciar_sesion()
    {
        using var client = Client();
        using var payload = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
        using var response = await client.PostAsync("/api/eventos", payload);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains(response.Headers.WwwAuthenticate, h => h.Scheme == "Bearer");
    }

    [ApiFact]
    public async Task El_perfil_rechaza_un_token_invalido()
    {
        using var client = Client();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "invalid-test-token");
        using var response = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [ApiFact]
    public async Task Consultar_un_evento_inexistente_devuelve_404()
    {
        using var client = Client();
        using var response = await client.GetAsync($"/api/eventos/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
