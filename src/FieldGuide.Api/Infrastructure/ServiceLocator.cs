namespace FieldGuide.Api.Infrastructure;

public static class ServiceLocator
{
    public static IServiceProvider Provider;

    public static T Get<T>()
    {
        return (T)Provider.GetService(typeof(T));
    }
}
