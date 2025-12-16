using System;
using System.Collections.Generic;
using System.Text;
using KodlinjenDomain.Enums;

namespace KodlinjenDomain.Entities;

/// <summary>
/// Represents a report/complaint submitted by a user against another account. 
/// Can be filed against both verified and unverified accounts. 
/// Critical for grooming cases - if groomer is verified, report enables police action.
/// </summary>
public class Report
{
	/// <summary>
	/// Unique identifier for the report
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Reference to the user who submitted the report
	/// </summary>
	public Guid ReportedByUserId { get; set; }

	/// <summary>
	/// Reference to the verified user being reported (if account is verified).
	/// NULL if reporting an unverified account.
	/// </summary>
	public Guid? ReportedUserId { get; set; }

	/// <summary>
	/// Reference to the specific social media account being reported.
	/// Can be used to report either verified or unverified accounts. 
	/// </summary>
	public Guid? ReportedSocialMediaAccountId { get; set; }

	/// <summary>
	/// Type/category of the report (Grooming, Harassment, etc.)
	/// </summary>
	public ReportType Type { get; set; }

	/// <summary>
	/// Detailed description of the incident provided by the reporter
	/// </summary>
	public string Description { get; set; }

	/// <summary>
	/// Optional evidence (URLs to screenshots, chat logs, etc.).
	/// Could be JSON array of URLs or file references.
	/// </summary>
	public string Evidence { get; set; }

	/// <summary>
	/// When the report was submitted
	/// </summary>
	public DateTime CreatedAt { get; set; }

	/// <summary>
	/// Current status of the report
	/// </summary>
	public ReportStatus Status { get; set; }

	/// <summary>
	/// Severity level assigned to the report (can be set by system or admin)
	/// </summary>
	public ReportSeverity Severity { get; set; }

	/// <summary>
	/// Reference to the administrator who reviewed the report. 
	/// NULL if not yet reviewed.
	/// </summary>
	public Guid? ReviewedByAdminId { get; set; }

	/// <summary>
	/// When the report was reviewed by an administrator
	/// </summary>
	public DateTime? ReviewedAt { get; set; }

	/// <summary>
	/// Internal notes added by the administrator during review
	/// </summary>
	public string AdminNotes { get; set; }

	/// <summary>
	/// Description of action taken by administrator (e.g., "Account suspended", "Dismissed as false")
	/// </summary>
	public string AdminAction { get; set; }

	/// <summary>
	/// Whether a police report has been filed based on this report
	/// </summary>
	public bool IsPoliceReportFiled { get; set; }

	/// <summary>
	/// Police report reference number or case ID
	/// </summary>
	public string PoliceReportReference { get; set; }

	/// <summary>
	/// When the police report was filed
	/// </summary>
	public DateTime? PoliceReportFiledAt { get; set; }

	// Navigation Properties

	/// <summary>
	/// The user who submitted the report
	/// </summary>
	public User ReportedBy { get; set; }

	/// <summary>
	/// The verified user being reported (if applicable)
	/// </summary>
	public User ReportedUser { get; set; }

	/// <summary>
	/// The social media account being reported
	/// </summary>
	public SocialMediaAccount ReportedSocialMediaAccount { get; set; }

	/// <summary>
	/// The administrator who reviewed this report
	/// </summary>
	public Administrator ReviewedBy { get; set; }

	/// <summary>
	/// Flags that were created as a result of this report
	/// </summary>
	public ICollection<Flag> GeneratedFlags { get; set; }

	/// <summary>
	/// Notifications related to this report (status updates, etc.)
	/// </summary>
	public ICollection<Notification> Notifications { get; set; }
}
