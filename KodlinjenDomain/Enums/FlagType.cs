using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Type of flag/warning on an account
/// </summary>
public enum FlagType
{
	/// <summary>
	/// Unverified account received many verification requests but never verified. 
	/// Possible indicator of groomer avoiding identification.
	/// </summary>
	ExcessiveLinksWithoutVerification,

	/// <summary>
	/// Verified user creating unusually high number of verification links.
	/// May indicate groomer contacting many children.
	/// </summary>
	ExcessiveLinkCreation,

	/// <summary>
	/// User has registered too many child accounts.
	/// Possible attempt to bypass verification requirements.
	/// </summary>
	ExcessiveChildAccounts,

	/// <summary>
	/// Account has been reported multiple times by different users
	/// </summary>
	MultipleReports,

	/// <summary>
	/// Administrator manually flagged for review
	/// </summary>
	ManualReview,

	/// <summary>
	/// Account is under police investigation
	/// </summary>
	PoliceInvestigation,

	/// <summary>
	/// Confirmed groomer/predator based on investigation
	/// </summary>
	ConfirmedGroomer
}

