namespace Amlak.Domain.Common;

public abstract class BaseModel
{
    public int Id { get; set; }
    public bool Deleted { get; set; } = false;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
}
