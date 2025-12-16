using KodlinjenDomain.Enums;

namespace KodlinjenDomain.Entities;
/// <summary>
/// Represents a user account in the system.
/// Can be either an adult (verified via BankID/Passport) or a child (verified via guardian).
/// The DisplayName is anonymous and NOT publicly searchable.
/// </summary>
public class User
{
	/// <summary>
	/// Unique identifier for the user
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Anonymous display name used within the application. 
	/// NOT publicly searchable - only social media usernames are searchable.
	/// </summary>
	public string DisplayName { get; set; }

	/// <summary>
	/// When the account was created
	/// </summary>
	public DateTime CreatedAt { get; set; }

	/// <summary>
	/// User's date of birth. 
	/// Used to automatically trigger age transition when child turns 18.
	/// </summary>
	public DateTime? DateOfBirth { get; set; }

	/// <summary>
	/// Current status of the account
	/// </summary>
	public AccountStatus Status { get; set; }

	/// <summary>
	/// Type of user - Adult or Child. 
	/// Adults must verify themselves, children are verified via guardians.
	/// </summary>
	public UserType Type { get; set; }

	// Navigation Properties

	/// <summary>
	/// Verification record (BankID/Passport).
	/// NULL for children - they are verified through guardian relationships.
	/// </summary>
	public Verification Verification { get; set; }

	/// <summary>
	/// Collection of social media accounts registered by this user.
	/// These usernames ARE publicly searchable for verification status.
	/// </summary>
	public ICollection<SocialMediaAccount> SocialMediaAccounts { get; set; }

	/// <summary>
	/// Relationships where this user is the GUARDIAN/PARENT.
	/// Used to manage child accounts. 
	/// NOT publicly visible. 
	/// </summary>
	public ICollection<UserRelationship> ChildRelationships { get; set; }

	/// <summary>
	/// Relationships where this user is the CHILD.
	/// Used to inherit verification from guardians.
	/// NOT publicly visible.
	/// </summary>
	public ICollection<UserRelationship> GuardianRelationships { get; set; }

	/// <summary>
	/// Verification links created by this user.
	/// Both adults and children (if verified via guardian) can create links.
	/// </summary>
	public ICollection<VerificationLink> CreatedLinks { get; set; }

	/// <summary>
	/// Reports submitted by this user against other accounts
	/// </summary>
	public ICollection<Report> SubmittedReports { get; set; }

	/// <summary>
	/// Notifications sent to this user
	/// </summary>
	public ICollection<Notification> Notifications { get; set; }
}
