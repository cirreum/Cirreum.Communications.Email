namespace Cirreum.Communications.Email;

/// <summary>
/// Defines the contract for an Email Service.
/// </summary>
public interface IEmailService {

	/// <summary>
	/// Sends a single email.
	/// </summary>
	/// <remarks>
	/// Implementations validate the message (recipients, content or template) before sending. A message that fails
	/// validation, or that the provider refuses, is returned as an unsuccessful <see cref="EmailResult"/> and not thrown.
	/// </remarks>
	/// <param name="message">The email message to send containing recipient, subject, content, and other email properties.</param>
	/// <param name="cancellationToken">A cancellation token to cancel the operation if needed.</param>
	/// <returns>A task that represents the asynchronous send operation. The task result contains an <see cref="EmailResult"/> with send status and any error details.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> is null.</exception>
	/// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is cancelled.</exception>
	Task<EmailResult> SendEmailAsync(
		EmailMessage message,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Sends bulk emails to multiple recipients using a shared template/message shape.
	/// The <paramref name="template"/> should include From, Subject, TemplateKey/Id and TemplateData shared across recipients.
	/// Implementations MAY fan out in batches and return per-recipient results.
	/// </summary>
	/// <remarks>
	/// An invalid address is reported as an unsuccessful result and does not stop delivery to the others. Match results
	/// by <see cref="EmailResult.EmailAddress"/>; their order is not guaranteed.
	/// </remarks>
	/// <param name="template">The email template containing shared properties like From, Subject, and template configuration.</param>
	/// <param name="recipients">The collection of email addresses to send the templated message to.</param>
	/// <param name="validateOnly">If true, only validates the email configuration without actually sending. Defaults to false.</param>
	/// <param name="cancellationToken">A cancellation token to cancel the operation if needed.</param>
	/// <returns>A task that represents the asynchronous bulk send operation. The task result contains an <see cref="EmailResponse"/> with overall status and per-recipient results.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="template"/> or <paramref name="recipients"/> is null.</exception>
	/// <exception cref="ArgumentException">Thrown when <paramref name="recipients"/> is empty.</exception>
	/// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is cancelled.</exception>
	Task<EmailResponse> SendBulkEmailAsync(
		EmailMessage template,
		IEnumerable<EmailAddress> recipients,
		bool validateOnly = false,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Sends bulk emails with per-recipient personalization (fully-formed <see cref="EmailMessage"/> objects).
	/// Implementations MAY chunk and parallelize subject to provider rate limits, returning one result per message.
	/// </summary>
	/// <remarks>
	/// An invalid message is reported as an unsuccessful result and does not stop the others. Match results by
	/// <see cref="EmailResult.EmailAddress"/>; their order is not guaranteed.
	/// </remarks>
	/// <param name="messages">The collection of fully-formed email messages to send, each with its own recipients and content.</param>
	/// <param name="validateOnly">If true, only validates the email messages without actually sending. Defaults to false.</param>
	/// <param name="cancellationToken">A cancellation token to cancel the operation if needed.</param>
	/// <returns>A task that represents the asynchronous bulk send operation. The task result contains an <see cref="EmailResponse"/> with overall status and per-message results.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="messages"/> is null.</exception>
	/// <exception cref="ArgumentException">Thrown when <paramref name="messages"/> is empty.</exception>
	/// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is cancelled.</exception>
	Task<EmailResponse> SendBulkEmailAsync(
		IEnumerable<EmailMessage> messages,
		bool validateOnly = false,
		CancellationToken cancellationToken = default);

}