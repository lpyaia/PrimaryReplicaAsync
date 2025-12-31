namespace WebApp.Domain.Exceptions;

public class EntityAlreadyExistsException : DomainException
{
    public string EntityName { get; }
    public string PropertyName { get; }
    public object PropertyValue { get; }

    public EntityAlreadyExistsException(
        string entityName,
        string propertyName,
        object propertyValue
    )
        : base(
            $"{entityName} already exists. {propertyName} = '{propertyValue}'",
            "ENTITY_ALREADY_EXISTS"
        )
    {
        EntityName = entityName;
        PropertyName = propertyName;
        PropertyValue = propertyValue;
    }
}
