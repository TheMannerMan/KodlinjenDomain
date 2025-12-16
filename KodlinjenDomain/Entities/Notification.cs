using System;
using System.Collections.Generic;
using System.Text;
using KodlinjenDomain.Enums;

namespace KodlinjenDomain.Entities;

/// <summary>
/// Represents a notification sent to a user about important events.
/// Examples: "Someone verified via your link", "Your report was reviewed", etc.
/// </summary>
public class Notification
{
	/// <summary>
	/// Unique identifier for the notification
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Reference to the user who should receive this notification
	/// </summary>
	public Guid UserId { get; set; }

	/// <summary>
	/// Type/category of the notification
	/// </summary>
	public NotificationType Type { get; set; }

	/// <summary>
	/// Title/subject of the notification
	/// </summary>
	public string Title { get; set; }

	/// <summary>
	/// Full message body of the notification
	/// </summary>
	public string Message { get; set; }

	/// <summary>
	/// When the notification was created
	/// </summary>
	public DateTime CreatedAt { get; set; }

	/// <summary>
	/// When the user read/viewed the notification. 
	/// NULL if not yet read.
	/// </summary>
	public DateTime? ReadAt { get; set; }

	/// <summary>
	/// Whether the notification has been read by the user
	/// </summary>
	public bool IsRead { get; set; }

	/// <summary>
	/// Priority level of the notification (affects display order)
	/// </summary>
	public NotificationPriority Priority { get; set; }

	/// <summary>
	/// Reference to related verification link (if notification is about a link).
	/// NULL if not related to a link.
	/// </summary>
	public Guid? RelatedVerificationLinkId { get; set; }

	/// <summary>
	/// Reference to related report (if notification is about a report).
	/// NULL if not related to a report.
	/// </summary>
	public Guid? RelatedReportId { get; set; }

	/// <summary>
	/// Reference to related flag (if notification is about a flag).
	/// NULL if not related to a flag.
	/// </summary>
	public Guid? RelatedFlagId { get; set; }

	// Navigation Properties

	/// <summary>
	/// The user who receives this notification
	/// </summary>
	public User User { get; set; }

	/// <summary>
	/// The verification link this notification relates to
	/// </summary>
	public VerificationLink RelatedVerificationLink { get; set; }

	/// <summary>
	/// The report this notification relates to
	/// </summary>
	public Report RelatedReport { get; set; }

	/// <summary>
	/// The flag this notification relates to
	/// </summary>
	public Flag RelatedFlag { get; set; }
}
