using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Administrator role/permission level
/// </summary>
public enum AdminRole
{
	/// <summary>
	/// Full system access, can manage other admins
	/// </summary>
	SuperAdmin,

	/// <summary>
	/// Can review and act on reports, manage flags
	/// </summary>
	Moderator,

	/// <summary>
	/// Read-only access to reports and flags
	/// </summary>
	Reviewer,

	/// <summary>
	/// Can handle user support queries
	/// </summary>
	Support
}
