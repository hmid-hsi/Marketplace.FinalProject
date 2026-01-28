namespace Domain.Frameworks.Abstracts
{
    public interface IMainEntity :
        IEntity<Guid>,ICreatedEntity,ISoftDeletedEntity, IDescribedEntity, ITitledEntity
    {

    }
}
