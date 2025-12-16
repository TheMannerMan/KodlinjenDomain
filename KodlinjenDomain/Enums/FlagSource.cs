using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// How a flag was created
/// </summary>
public enum FlagSource
{
	/// <summary>
	/// Flag was automatically created by system detection rules
	/// </summary>
	Automatic,

	/// <summary>
	/// Flag was manually created by an administrator
	/// </summary>
	ManualAdmin,

	/// <summary>
	/// Flag was created as result of a user report
	/// </summary>
	Report
}
