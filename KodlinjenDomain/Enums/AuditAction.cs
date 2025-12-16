using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Type of action recorded in audit log
/// </summary>
public enum AuditAction
{
	// User actions
	AccountCreated,
	AccountVerified,
	AccountDeleted,
	SocialMediaAccountAdded,
	SocialMediaAccountRemoved,

	// Link actions
	LinkCreated,
	LinkUsed,
	LinkExpired,

	// Report actions
	ReportSubmitted,
	ReportReviewed,
	ReportResolved,
	ReportEscalated,

	// Flag actions
	FlagAdded,
	FlagRemoved,
	FlagUpdated,

	// Admin actions
	AccountSuspended,
	AccountUnsuspended,
	AdminAction
}
