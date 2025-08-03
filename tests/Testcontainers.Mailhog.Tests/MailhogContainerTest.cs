namespace Testcontainers.MailHog;

public sealed class MailHogContainerTest : IAsyncLifetime
{
    private readonly MailHogContainer _mailhogContainer = new MailHogBuilder().Build();

    public async ValueTask InitializeAsync()
    {
        await _mailhogContainer.StartAsync()
            .ConfigureAwait(false);
    }

    public ValueTask DisposeAsync()
    {
        return _mailhogContainer.DisposeAsync();
    }

    [Fact]
    [Trait(nameof(DockerCli.DockerPlatform), nameof(DockerCli.DockerPlatform.Linux))]
    public async Task ReceivesSentMessage()
    {
        // Given
        const string subject = "Test";

        using var smtpClient = new SmtpClient(_mailhogContainer.Hostname, _mailhogContainer.SmtpPort);

        using var httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri(_mailhogContainer.GetBaseAddress());

        // When
        smtpClient.Send("from@example.com", "to@example.com", subject, "A test message");

        var messagesJson = await httpClient.GetStringAsync("/api/v1/messages", TestContext.Current.CancellationToken)
            .ConfigureAwait(true);
        var messages = EmailExtractor.ExtractEmailRecord(messagesJson);

        //Then
        Assert.True(messages.Subject == subject);
    }

    private readonly struct Message
    {
        [JsonConstructor]
        public Message(string id, string subject, int size, DateTime createdAt)
        {
            ID = id;
            Subject = subject;
            Size = size;
            CreatedAt = createdAt;
        }

        [JsonPropertyName("ID")]
        public string ID { get; }

        [JsonPropertyName("Content.Headers.Subject")]
        public string Subject { get; }

        [JsonPropertyName("Content.Size")]
        public int Size { get; }

        [JsonPropertyName("Created")]
        public DateTime CreatedAt { get; }
    }
}