using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Severity level of a flag
/// </summary>
public enum FlagSeverity
{
	/// <summary>
	/// Informational, minor concern
	/// </summary>
	Low,

	/// <summary>
	/// Suspicious behavior warranting caution
	/// </summary>
	Medium,

	/// <summary>
	/// Likely threat, strong warning
	/// </summary>
	High,

	/// <summary>
	/// Confirmed threat, critical warning
	/// </summary>
	Critical
}
