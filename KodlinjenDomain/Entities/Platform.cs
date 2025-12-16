using System;
using System.Collections.Generic;
using System.Text;

namespace KodlinjenDomain.Entities;

/// <summary>
/// Represents a social media platform (Snapchat, Facebook, Instagram, etc.).
/// Used to categorize social media accounts and enable platform-specific searching.
/// </summary>
public class Platform
{
	/// <summary>
	/// Unique identifier for the platform
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Display name of the platform (e.g., "Snapchat", "Facebook", "Instagram")
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// URL to platform icon/logo for UI display
	/// </summary>
	public string IconUrl { get; set; }

	/// <summary>
	/// Whether this platform is currently active/supported. 
	/// Inactive platforms may be hidden from registration but existing accounts remain.
	/// </summary>
	public bool IsActive { get; set; }

	/// <summary>
	/// When the platform was added to the system
	/// </summary>
	public DateTime CreatedAt { get; set; }

	// Navigation Properties

	/// <summary>
	/// Social media accounts registered on this platform
	/// </summary>
	public ICollection<SocialMediaAccount> SocialMediaAccounts { get; set; }
}
