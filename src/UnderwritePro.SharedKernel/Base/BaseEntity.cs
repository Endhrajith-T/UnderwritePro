
namespace UnderwritePro.SharedKernel.Base;

public abstract class BaseEntity
{
	public Guid Id { get; protected set; } = Guid.NewGuid();
	public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
	public string? CreatedBy { get; set; }
	public DateTime? UpdatedDate { get; set; }
	public string? UpdatedBy { get; set; }
}