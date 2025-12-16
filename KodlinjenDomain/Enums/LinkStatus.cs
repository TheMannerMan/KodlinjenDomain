using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Status of a verification link
/// </summary>
public enum LinkStatus
{
	/// <summary>
	/// Link created but not yet opened
	/// </summary>
	Pending,

	/// <summary>
	/// Link was opened but recipient did not complete verification
	/// </summary>
	Viewed,

	/// <summary>
	/// Recipient successfully verified through the link
	/// </summary>
	Verified,

	/// <summary>
	/// Link has passed its expiration date
	/// </summary>
	Expired,

	/// <summary>
	/// Link was cancelled by the creator
	/// </summary>
	Revoked
}
