using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Type of notification
/// </summary>
public enum NotificationType
{
	/// <summary>
	/// Someone verified their account via a link you created
	/// </summary>
	LinkVerified,

	/// <summary>
	/// A verification link you created has expired
	/// </summary>
	LinkExpired,

	/// <summary>
	/// Your report has been successfully submitted
	/// </summary>
	ReportSubmitted,

	/// <summary>
	/// Status of your report has changed
	/// </summary>
	ReportUpdated,

	/// <summary>
	/// Your account has been flagged
	/// </summary>
	AccountFlagged,

	/// <summary>
	/// Child account has turned 18 and requires verification
	/// </summary>
	VerificationRequired,

	/// <summary>
	/// New guardian was added to a child account
	/// </summary>
	NewGuardianAdded,

	/// <summary>
	/// System detected suspicious activity related to your account
	/// </summary>
	SuspiciousActivity
}
