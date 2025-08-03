namespace Testcontainers.MailHog;

/// <inheritdoc cref="ContainerBuilder{TBuilderEntity, TContainerEntity, TConfigurationEntity}" />
[PublicAPI]
public sealed class MailHogBuilder : ContainerBuilder<MailHogBuilder, MailHogContainer, MailHogConfiguration>
{
    public const string MailHogImage = "mailhog/mailhog:latest";

    public const ushort SmtpPort = 1025;

    public const ushort HttpPort = 8025;

    /// <summary>
    /// Initializes a new instance of the <see cref="MailHogBuilder" /> class.
    /// </summary>
    public MailHogBuilder()
        : this(new MailHogConfiguration())
    {
        DockerResourceConfiguration = Init().DockerResourceConfiguration;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MailHogBuilder" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    private MailHogBuilder(MailHogConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
        DockerResourceConfiguration = resourceConfiguration;
    }

    /// <inheritdoc />
    protected override MailHogConfiguration DockerResourceConfiguration { get; }

    /// <inheritdoc />
    public override MailHogContainer Build()
    {
        Validate();
        return new MailHogContainer(DockerResourceConfiguration);
    }

    /// <inheritdoc />
    protected override MailHogBuilder Init()
    {
        return base.Init()
            .WithImage(MailHogImage)
            .WithPortBinding(SmtpPort, true)
            .WithPortBinding(HttpPort, true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request =>
                request.ForPath("/").ForPort(HttpPort).ForResponseMessageMatching(IsInstanceHealthyAsync)));
    }

    /// <inheritdoc />
    protected override MailHogBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new MailHogConfiguration(resourceConfiguration));
    }

    /// <inheritdoc />
    protected override MailHogBuilder Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new MailHogConfiguration(resourceConfiguration));
    }

    /// <inheritdoc />
    protected override MailHogBuilder Merge(MailHogConfiguration oldValue, MailHogConfiguration newValue)
    {
        return new MailHogBuilder(new MailHogConfiguration(oldValue, newValue));
    }

    /// <summary>
    /// Determines whether the instance is healthy or not.
    /// </summary>
    /// <param name="response">The HTTP response that contains the health information.</param>
    /// <returns>A value indicating whether the instance is healthy or not.</returns>
    private static async Task<bool> IsInstanceHealthyAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync()
            .ConfigureAwait(false);

        return body.Contains("mailhogApp");       
    }
}