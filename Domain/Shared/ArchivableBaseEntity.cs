namespace Domain.Shared;

public abstract class ArchivableBaseEntity : BaseEntity
{
    public bool IsArchived { get; internal set; }
}