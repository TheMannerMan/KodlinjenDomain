using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Entities;

/// <summary>
/// Tracks how many verification links have been created for usernames that remain unverified.
/// Used to automatically flag suspicious accounts that receive many verification requests but never verify.
/// Scenario: Multiple children send links to "suspicious_user" but they never verify - likely a groomer.
/// Does NOT track WHO sent the links (privacy), only the COUNT.
/// </summary>
public class UnverifiedAccountTracker
{
	/// <summary>
	/// Unique identifier for the tracker record
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// The username being tracked (e.g., "suspicious_user123")
	/// </summary>
	public string Username { get; set; }

	/// <summary>
	/// Reference to the platform where this username exists
	/// </summary>
	public Guid PlatformId { get; set; }

	/// <summary>
	/// Total number of verification links created for this username. 
	/// Increments each time someone creates a link for this username.
	/// Used to trigger automatic flagging after threshold (e.g., 10 links).
	/// </summary>
	public int LinkCount { get; set; }

	/// <summary>
	/// When the first verification link was created for this username
	/// </summary>
	public DateTime FirstLinkCreatedAt { get; set; }

	/// <summary>
	/// When the most recent verification link was created for this username
	/// </summary>
	public DateTime LastLinkCreatedAt { get; set; }

	/// <summary>
	/// Whether this account has been automatically flagged as suspicious
	/// </summary>
	public bool IsFlagged { get; set; }

	/// <summary>
	/// When the automatic flag was created
	/// </summary>
	public DateTime? FlaggedAt { get; set; }

	// Navigation Properties

	/// <summary>
	/// The platform this username exists on
	/// </summary>
	public Platform Platform { get; set; }

	/// <summary>
	/// Flags associated with this unverified account
	/// </summary>
	public ICollection<Flag> Flags { get; set; }
}
