using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Current status of a report
/// </summary>
public enum ReportStatus
{
	/// <summary>
	/// Report submitted, awaiting review
	/// </summary>
	Pending,

	/// <summary>
	/// Administrator is currently reviewing the report
	/// </summary>
	UnderReview,

	/// <summary>
	/// Report has been resolved/closed
	/// </summary>
	Resolved,

	/// <summary>
	/// Report was dismissed as invalid or false
	/// </summary>
	Dismissed,

	/// <summary>
	/// Report has been escalated to law enforcement
	/// </summary>
	EscalatedToPolice
}
