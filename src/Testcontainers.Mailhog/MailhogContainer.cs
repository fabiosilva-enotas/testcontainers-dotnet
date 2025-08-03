namespace Testcontainers.MailHog;

/// <inheritdoc cref="DockerContainer" />
[PublicAPI]
public sealed class MailHogContainer : DockerContainer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MailHogContainer" /> class.
    /// </summary>
    /// <param name="configuration">The container configuration.</param>
    public MailHogContainer(MailHogConfiguration configuration)
        : base(configuration)
    {
    }

    /// <summary>
    /// Gets the SMTP port.
    /// </summary>
    public ushort SmtpPort => GetMappedPublicPort(MailHogBuilder.SmtpPort);

    /// <summary>
    /// Gets the Papercut base address.
    /// </summary>
    /// <returns>The Papercut base address.</returns>
    public string GetBaseAddress()
    {
        return new UriBuilder(Uri.UriSchemeHttp, Hostname, GetMappedPublicPort(MailHogBuilder.HttpPort)).ToString();
    }
}