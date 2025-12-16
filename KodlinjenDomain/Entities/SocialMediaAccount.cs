using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using KodlinjenDomain.Enums;

namespace KodlinjenDomain.Entities;

/// <summary>
/// Represents a username on a specific social media platform linked to a verified user.
/// These accounts ARE publicly searchable to check verification status.
/// Each username+platform combination can only be registered once (unique constraint).
/// </summary>
public class SocialMediaAccount
{
	/// <summary>
	/// Unique identifier for the social media account record
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Reference to the verified user who owns this social media account
	/// </summary>
	public Guid UserId { get; set; }

	/// <summary>
	/// Reference to the platform this account exists on
	/// </summary>
	public Guid PlatformId { get; set; }

	/// <summary>
	/// The username on the social media platform. 
	/// Must be unique per platform (enforced by database constraint).
	/// THIS is what users search for to check verification status.
	/// </summary>
	public string Username { get; set; }

	/// <summary>
	/// Optional direct URL/link to the actual social media profile
	/// </summary>
	public string ProfileUrl { get; set; }

	/// <summary>
	/// When this social media account was registered in the system
	/// </summary>
	public DateTime RegisteredAt { get; set; }

	/// <summary>
	/// Indicates if this is the primary account for this platform. 
	/// Allows users to have multiple accounts on same platform (e.g., personal + professional Facebook).
	/// </summary>
	public bool IsPrimary { get; set; }

	/// <summary>
	/// Visibility setting for this account in public searches
	/// </summary>
	public AccountVisibility Visibility { get; set; }

	// Navigation Properties

	/// <summary>
	/// The user who owns this social media account
	/// </summary>
	public User User { get; set; }

	/// <summary>
	/// The platform this account exists on
	/// </summary>
	public Platform Platform { get; set; }

	/// <summary>
	/// Verification links that target this specific social media account
	/// </summary>
	public ICollection<VerificationLink> TargetedByLinks { get; set; }

	/// <summary>
	/// Flags associated with this social media account
	/// </summary>
	public ICollection<Flag> Flags { get; set; }
}
