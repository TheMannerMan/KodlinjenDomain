using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Visibility of a social media account in searches
/// </summary>
public enum AccountVisibility
{
	/// <summary>
	/// Account is searchable by anyone
	/// </summary>
	Public,

	/// <summary>
	/// Account is not shown in public searches
	/// </summary>
	Private
}
