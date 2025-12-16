using System;
using System.Collections.Generic;
using System.Text;
using KodlinjenDomain.Enums;

namespace KodlinjenDomain.Entities;

/// <summary>
/// Represents a warning flag on an account, indicating suspicious or confirmed harmful behavior.
/// Can be created automatically by the system or manually by administrators.
/// Flags can be public (visible to users searching) or admin-only. 
/// </summary>
public class Flag
{
	/// <summary>
	/// Unique identifier for the flag
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Reference to the verified user being flagged. 
	/// NULL if flagging an unverified account.
	/// </summary>
	public Guid? UserId { get; set; }

	/// <summary>
	/// Reference to the specific social media account being flagged. 
	/// NULL if flagging applies to the entire user.
	/// </summary>
	public Guid? SocialMediaAccountId { get; set; }

	/// <summary>
	/// Reference to the unverified account tracker being flagged.
	/// Used when flagging unverified accounts that receive many verification requests.
	/// </summary>
	public Guid? UnverifiedAccountTrackerId { get; set; }

	/// <summary>
	/// Type of flag (what triggered it)
	/// </summary>
	public FlagType Type { get; set; }

	/// <summary>
	/// Severity level of the flag
	/// </summary>
	public FlagSeverity Severity { get; set; }

	/// <summary>
	/// Human-readable reason for the flag
	/// </summary>
	public string Reason { get; set; }

	/// <summary>
	/// JSON data containing metrics/details that triggered the flag. 
	/// E.g., {"LinkCount": 15, "TimeSpan": "30 days", "ReportCount": 5}
	/// </summary>
	public string SystemData { get; set; }

	/// <summary>
	/// When the flag was created
	/// </summary>
	public DateTime CreatedAt { get; set; }

	/// <summary>
	/// Whether the flag is currently active. 
	/// Inactive flags are historical but don't show in searches.
	/// </summary>
	public bool IsActive { get; set; }

	/// <summary>
	/// When the flag was resolved/removed
	/// </summary>
	public DateTime? ResolvedAt { get; set; }

	/// <summary>
	/// Who can see this flag (all users or only admins)
	/// </summary>
	public FlagVisibility Visibility { get; set; }

	/// <summary>
	/// How the flag was created (automatic system detection or manual admin action)
	/// </summary>
	public FlagSource Source { get; set; }

	/// <summary>
	/// Reference to the administrator who created the flag (if manual).
	/// NULL for automatically generated flags.
	/// </summary>
	public Guid? CreatedByAdminId { get; set; }

	/// <summary>
	/// Reference to the report that triggered this flag (if applicable)
	/// </summary>
	public Guid? RelatedReportId { get; set; }

	// Navigation Properties

	/// <summary>
	/// The verified user being flagged
	/// </summary>
	public User User { get; set; }

	/// <summary>
	/// The social media account being flagged
	/// </summary>
	public SocialMediaAccount SocialMediaAccount { get; set; }

	/// <summary>
	/// The unverified account tracker being flagged
	/// </summary>
	public UnverifiedAccountTracker UnverifiedAccountTracker { get; set; }

	/// <summary>
	/// The administrator who created this flag (if manual)
	/// </summary>
	public Administrator CreatedBy { get; set; }

	/// <summary>
	/// The report that triggered this flag (if applicable)
	/// </summary>
	public Report RelatedReport { get; set; }
}
