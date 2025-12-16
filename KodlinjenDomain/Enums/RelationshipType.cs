using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Type of relationship between users
/// </summary>
public enum RelationshipType
{
	/// <summary>
	/// Legal guardian
	/// </summary>
	Guardian,

	/// <summary>
	/// Parent
	/// </summary>
	Parent,

	/// <summary>
	/// Other authorized caretaker
	/// </summary>
	Other
}
