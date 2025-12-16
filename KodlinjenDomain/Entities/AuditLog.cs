using System;
using System.Collections.Generic;
using System.Text;
using KodlinjenDomain.Enums;

namespace KodlinjenDomain.Entities;

/// <summary>
/// Records important actions and events in the system for security and compliance.
/// Critical for tracking administrator actions, user activity, and investigating incidents.
/// Especially important for grooming cases that may lead to legal proceedings.
/// </summary>
public class AuditLog
{
	/// <summary>
	/// Unique identifier for the audit log entry
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Reference to the user who performed the action (if applicable).
	/// NULL for system-generated events or administrator actions.
	/// </summary>
	public Guid? UserId { get; set; }

	/// <summary>
	/// Reference to the administrator who performed the action (if applicable).
	/// NULL for user actions or system-generated events.
	/// </summary>
	public Guid? AdminId { get; set; }

	/// <summary>
	/// Type of action performed
	/// </summary>
	public AuditAction Action { get; set; }

	/// <summary>
	/// Type of entity affected (e.g., "User", "Report", "Flag", "VerificationLink")
	/// </summary>
	public string EntityType { get; set; }

	/// <summary>
	/// ID of the specific entity affected
	/// </summary>
	public Guid? EntityId { get; set; }

	/// <summary>
	/// JSON containing additional details about the action. 
	/// Can include before/after values, reasons, metadata, etc.
	/// </summary>
	public string Details { get; set; }

	/// <summary>
	/// IP address from which the action was performed
	/// </summary>
	public string IpAddress { get; set; }

	/// <summary>
	/// User agent (browser/device) information
	/// </summary>
	public string UserAgent { get; set; }

	/// <summary>
	/// Exact timestamp when the action occurred
	/// </summary>
	public DateTime Timestamp { get; set; }

	// Navigation Properties

	/// <summary>
	/// The user who performed the action (if applicable)
	/// </summary>
	public User User { get; set; }

	/// <summary>
	/// The administrator who performed the action (if applicable)
	/// </summary>
	public Administrator Admin { get; set; }
}
