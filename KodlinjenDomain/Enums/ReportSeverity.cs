using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Severity level of a report
/// </summary>
public enum ReportSeverity
{
	/// <summary>
	/// Minor issue, informational
	/// </summary>
	Low,

	/// <summary>
	/// Concerning behavior requiring attention
	/// </summary>
	Medium,

	/// <summary>
	/// Serious violation or threat
	/// </summary>
	High,

	/// <summary>
	/// Critical threat requiring immediate action
	/// </summary>
	Critical
}
