using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Method used for identity verification
/// </summary>
public enum VerificationType
{
	/// <summary>
	/// Swedish BankID verification
	/// </summary>
	BankID,

	/// <summary>
	/// Passport verification (similar to LinkedIn)
	/// </summary>
	Passport,

	/// <summary>
	/// Other verification methods
	/// </summary>
	Other
}
