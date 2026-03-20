namespace Generic_Crud.Entities.Metadata;

public interface IEntityMetadataProvider
{
    EntityMetadata? GetMetadata(string entityName);
    IReadOnlyDictionary<string, EntityMetadata> GetAll();
}
