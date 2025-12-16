using System;
using System.Collections.Generic;
using System.Text;
using KodlinjenDomain.Enums;

namespace KodlinjenDomain.Entities;
/// <summary>
/// Represents an administrator account with elevated privileges.
/// Administrators can review reports, manage flags, and take action on accounts.
/// Separate from regular users - admins don't have social media accounts in the system.
/// </summary>
public class Administrator
{
	/// <summary>
	/// Unique identifier for the administrator
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Administrator's username for login
	/// </summary>
	public string Username { get; set; }

	/// <summary>
	/// Administrator's email address
	/// </summary>
	public string Email { get; set; }

	/// <summary>
	/// Role/permission level of the administrator
	/// </summary>
	public AdminRole Role { get; set; }

	/// <summary>
	/// When the administrator account was created
	/// </summary>
	public DateTime CreatedAt { get; set; }

	/// <summary>
	/// Whether the administrator account is currently active
	/// </summary>
	public bool IsActive { get; set; }

	/// <summary>
	/// When the administrator last logged in
	/// </summary>
	public DateTime? LastLoginAt { get; set; }

	// Navigation Properties

	/// <summary>
	/// Reports reviewed by this administrator
	/// </summary>
	public ICollection<Report> ReviewedReports { get; set; }

	/// <summary>
	/// Flags created manually by this administrator
	/// </summary>
	public ICollection<Flag> CreatedFlags { get; set; }

	/// <summary>
	/// Audit log of actions performed by this administrator
	/// </summary>
	public ICollection<AuditLog> Actions { get; set; }
}
