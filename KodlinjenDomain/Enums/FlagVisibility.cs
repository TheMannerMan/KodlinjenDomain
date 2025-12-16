using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Who can see a flag
/// </summary>
public enum FlagVisibility
{
	/// <summary>
	/// Flag is visible to all users when searching
	/// </summary>
	Public,

	/// <summary>
	/// Flag is only visible to administrators
	/// </summary>
	AdminOnly
}
