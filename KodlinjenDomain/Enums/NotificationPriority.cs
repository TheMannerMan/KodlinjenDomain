using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Enums;

/// <summary>
/// Priority level of a notification
/// </summary>
public enum NotificationPriority
{
	/// <summary>
	/// Low priority, informational
	/// </summary>
	Low,

	/// <summary>
	/// Normal priority
	/// </summary>
	Normal,

	/// <summary>
	/// High priority, requires attention
	/// </summary>
	High,

	/// <summary>
	/// Urgent, requires immediate attention
	/// </summary>
	Urgent
}
