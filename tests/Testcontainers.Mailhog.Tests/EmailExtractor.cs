using System.Collections.Generic;
using System.Linq;

public record EmailRecord(string ID, string From, string[] To, string Subject, string Body);

public class MailHogMessageDto
{
    [JsonPropertyName("ID")]
    public string ID { get; set; }

    [JsonPropertyName("From")]
    public MailHogAddressDto From { get; set; }

    [JsonPropertyName("To")]
    public MailHogAddressDto[] To { get; set; }

    [JsonPropertyName("Content")]
    public MailHogContentDto Content { get; set; }
}

// Class that represents the 'From' and 'To' objects in the JSON.
public class MailHogAddressDto
{
    [JsonPropertyName("Mailbox")]
    public string Mailbox { get; set; }

    [JsonPropertyName("Domain")]
    public string Domain { get; set; }
}

// Class that represents the 'Content' object in the JSON.
public class MailHogContentDto
{
    [JsonPropertyName("Headers")]
    public Dictionary<string, string[]> Headers { get; set; }

    [JsonPropertyName("Body")]
    public string Body { get; set; }
}

/// <summary>
/// A static class to contain the extraction method.
/// </summary>
public static class EmailExtractor
{
    /// <summary>
    /// Extracts an EmailRecord object from a MailHog-formatted JSON string.
    /// Assumes the input JSON is a list of messages and processes the first one.
    /// </summary>
    /// <param name="json">The input JSON string.</param>
    /// <returns>The first extracted EmailRecord, or null if the extraction fails.</returns>
    public static EmailRecord ExtractEmailRecord(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            // Deserializes the JSON string into an array of DTO objects
            var MailHogMessages = JsonSerializer.Deserialize<MailHogMessageDto[]>(json);

            if (MailHogMessages == null || MailHogMessages.Length == 0)
            {
                return null;
            }

            // For this example, we extract only the first message from the array
            var firstMessage = MailHogMessages[0];

            // Extracts the sender's address by combining Mailbox and Domain
            var fromAddress = $"{firstMessage.From.Mailbox}@{firstMessage.From.Domain}";

            // Extracts the list of recipients
            var toAddresses = firstMessage.To.Select(t => $"{t.Mailbox}@{t.Domain}").ToArray();

            // Extracts the subject from the header dictionary
            var subject = firstMessage.Content.Headers.ContainsKey("Subject")
                ? firstMessage.Content.Headers["Subject"][0]
                : string.Empty;

            // Extracts the message body, removing extra line breaks and whitespace
            var body = firstMessage.Content.Body.Replace("\r\n", "").Trim();

            // Creates and returns the new EmailRecord
            return new EmailRecord(
                ID: firstMessage.ID,
                From: fromAddress,
                To: toAddresses,
                Subject: subject,
                Body: body
            );
        }
        catch (JsonException ex)
        {
            // In a real-world environment, you would log this error.
            Console.WriteLine($"JSON deserialization error: {ex.Message}");
            return null;
        }
    }
}
