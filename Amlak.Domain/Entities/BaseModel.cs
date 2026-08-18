namespace Amlak.Domain.Entities;

public abstract class BaseModel
{
    public int Id { get; set; }
    public bool Deleted { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
