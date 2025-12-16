using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Type of user account
/// </summary>
public enum UserType
{
	/// <summary>
	/// Adult user verified via BankID/Passport
	/// </summary>
	Adult,

	/// <summary>
	/// Child user verified through guardian relationship
	/// </summary>
	Child
}
