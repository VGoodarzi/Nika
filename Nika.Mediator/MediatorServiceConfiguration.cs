using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Nika.Mediator;

public class MediatorServiceConfiguration
{
    public List<Assembly> AssembliesToRegister { get; } = new();

    public List<ServiceDescriptor> BehaviorsToRegister { get; } = new();

    public MediatorServiceConfiguration RegisterServicesFromAssemblyContaining<T>()
    {
        return this.RegisterServicesFromAssemblyContaining(typeof(T));
    }

    public MediatorServiceConfiguration RegisterServicesFromAssemblyContaining(Type type)
    {
        return this.RegisterServicesFromAssembly(type.Assembly);
    }

    public MediatorServiceConfiguration RegisterServicesFromAssembly(Assembly assembly)
    {
        this.AssembliesToRegister.Add(assembly);
        return this;
    }

    public MediatorServiceConfiguration AddBehavior<TServiceType, TImplementationType>(
        ServiceLifetime serviceLifetime = ServiceLifetime.Transient)
    {
        return this.AddBehavior(typeof(TServiceType), typeof(TImplementationType), serviceLifetime);
    }

    public MediatorServiceConfiguration AddBehavior<TImplementationType>(
        ServiceLifetime serviceLifetime = ServiceLifetime.Transient) where TImplementationType : IPipelineBehavior
    {
        return this.AddBehavior(typeof(TImplementationType), serviceLifetime);
    }

    public MediatorServiceConfiguration AddBehavior(
        Type implementationType,
        ServiceLifetime serviceLifetime = ServiceLifetime.Transient)
    {


        if (TryGetInterfaceType(typeof(IPipelineBehavior<,>), out Type interfaceType))
        {
            this.BehaviorsToRegister.Add(new ServiceDescriptor(interfaceType, implementationType, serviceLifetime));

            return this;
        }


        if (TryGetInterfaceType(typeof(IPipelineBehavior<>), out interfaceType))
        {
            this.BehaviorsToRegister.Add(new ServiceDescriptor(interfaceType, implementationType, serviceLifetime));

            return this;
        }

        throw new InvalidOperationException($"{implementationType.Name} must implement  {typeof(IPipelineBehavior).FullName}");

        bool TryGetInterfaceType(Type genericType, out Type specificType)
        {
            specificType = null!;

            var foundInterface = implementationType.FindInterfaces((iType, _) =>
                iType.IsGenericType &&
                iType.GetGenericTypeDefinition() == genericType, null).FirstOrDefault();

            if (foundInterface is null)
                return false;

            specificType = foundInterface;
            return true;
        }
    }

    public MediatorServiceConfiguration AddBehavior(
        Type serviceType,
        Type implementationType,
        ServiceLifetime serviceLifetime = ServiceLifetime.Transient)
    {
        this.BehaviorsToRegister.Add(new ServiceDescriptor(serviceType, implementationType, serviceLifetime));
        return this;
    }
}


