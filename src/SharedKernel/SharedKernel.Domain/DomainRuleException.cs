namespace SharedKernel.Domain;

public abstract class DomainRuleException(string title, string details) : Exception(details)
{
    public string Title { get; } = title;
}
