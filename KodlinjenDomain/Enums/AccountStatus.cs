using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Status of a user account
/// </summary>
public enum AccountStatus
{
	/// <summary>
	/// Account is active and fully functional
	/// </summary>
	Active,

	/// <summary>
	/// Account has been suspended due to violations or flags
	/// </summary>
	Suspended,

	/// <summary>
	/// Account created but verification not yet completed
	/// </summary>
	PendingVerification,

	/// <summary>
	/// Child account where user has turned 18 and needs to re-verify as adult
	/// </summary>
	PendingAgeTransition,

	/// <summary>
	/// Account has been deleted (soft delete)
	/// </summary>
	Deleted
}
