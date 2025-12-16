using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Type/category of report
/// </summary>
public enum ReportType
{
	/// <summary>
	/// Suspected grooming/child exploitation
	/// </summary>
	Grooming,

	/// <summary>
	/// Harassment or bullying
	/// </summary>
	Harassment,

	/// <summary>
	/// Suspicious behavior (e.g., contacting many children)
	/// </summary>
	SuspiciousBehavior,

	/// <summary>
	/// User pretending to be someone else
	/// </summary>
	Impersonation,

	/// <summary>
	/// Inappropriate content shared
	/// </summary>
	InappropriateContent,

	/// <summary>
	/// Other reason not covered above
	/// </summary>
	Other
}
