using KodlinjenDomain.Enums;

namespace KodlinjenDomain.Entities;

/// <summary>
/// Represents a parent/guardian-child relationship.
/// Allows guardians to create and manage child accounts.
/// Children inherit verification status through active guardian relationships.
/// NOT publicly visible - relationships are private.
/// </summary>
public class UserRelationship
{
	/// <summary>
	/// Unique identifier for the relationship
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Reference to the guardian/parent user
	/// </summary>
	public Guid GuardianUserId { get; set; }

	/// <summary>
	/// Reference to the child user
	/// </summary>
	public Guid ChildUserId { get; set; }

	/// <summary>
	/// Type of relationship (Guardian, Parent, etc.)
	/// </summary>
	public RelationshipType Type { get; set; }

	/// <summary>
	/// When the relationship was established
	/// </summary>
	public DateTime CreatedAt { get; set; }

	/// <summary>
	/// When the relationship was disconnected (e.g., when child turns 18).
	/// NULL if relationship is still active.
	/// </summary>
	public DateTime? DisconnectedAt { get; set; }

	/// <summary>
	/// Whether the relationship is currently active. 
	/// Inactive relationships do not provide verification to the child.
	/// </summary>
	public bool IsActive { get; set; }

	// Navigation Properties

	/// <summary>
	/// The guardian/parent user in this relationship
	/// </summary>
	public User Guardian { get; set; }

	/// <summary>
	/// The child user in this relationship
	/// </summary>
	public User Child { get; set; }
}
