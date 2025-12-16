using KodlinjenDomain.Enums;

namespace KodlinjenDomain.Entities;

/// <summary>
/// Represents identity verification via BankID, Passport, or similar service.
/// Only used for adult accounts - children are verified through guardian relationships.
/// </summary>
public class Verification
{
	/// <summary>
	/// Unique identifier for the verification record
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Reference to the user this verification belongs to
	/// </summary>
	public Guid UserId { get; set; }

	/// <summary>
	/// Type of verification method used (BankID, Passport, etc.)
	/// </summary>
	public VerificationType Type { get; set; }

	/// <summary>
	/// Hashed identifier from the verification service. 
	/// MUST be hashed for privacy - never store raw personal identifiers.
	/// Used to prevent duplicate accounts from same person.
	/// </summary>
	public string VerificationIdentifierHash { get; set; }

	/// <summary>
	/// When the verification was successfully completed
	/// </summary>
	public DateTime VerifiedAt { get; set; }

	/// <summary>
	/// Optional expiration date for the verification. 
	/// Some verification types may require periodic renewal.
	/// </summary>
	public DateTime? ExpiresAt { get; set; }

	/// <summary>
	/// Current verification status. 
	/// May be set to false if verification is revoked or expired.
	/// </summary>
	public bool IsVerified { get; set; }

	// Navigation Properties

	/// <summary>
	/// The user account this verification belongs to
	/// </summary>
	public User User { get; set; }
}
