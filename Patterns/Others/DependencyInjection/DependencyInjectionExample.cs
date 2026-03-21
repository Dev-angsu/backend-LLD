using System;

namespace DesignPatternsAPI.Patterns.Others.DependencyInjection
{
    /// <summary>
    /// Dependency Injection (DI) is a design pattern that achieves Inversion of Control (IoC) 
    /// between classes and their dependencies.
    /// 
    /// It solves the problem of tight coupling by:
    /// 1. Removing hardcoded dependencies within a class.
    /// 2. Allowing dependencies to be swapped (e.g., for testing or configuration).
    /// 3. Managing object lifetimes automatically (via a DI Container).
    /// </summary>

    // --- The Abstraction ---
    public interface ILoggerService
    {
        string Log(string message);
        Guid GetCorrelationId();
    }

    // --- Concrete Implementation ---
    public class SimpleLoggerService : ILoggerService
    {
        private readonly Guid _correlationId = Guid.NewGuid();

        public string Log(string message) => $"[Logger] {message} (ID: {_correlationId})";
        public Guid GetCorrelationId() => _correlationId;
    }

    // 1. CONSTRUCTOR INJECTION (Most Common/Recommended)
    // Dependencies are provided via the constructor.
    // Pro: Requirements are explicit, dependencies can be immutable (readonly).
    public class ConstructorInjectionDemo
    {
        private readonly ILoggerService _logger;

        public ConstructorInjectionDemo(ILoggerService logger)
        {
            _logger = logger;
        }

        public string ProcessData() => _logger.Log("Processed via Constructor Injection");
    }

    // 2. PROPERTY INJECTION (Setter Injection)
    // Dependencies are provided via public properties.
    // Pro: Allows optional dependencies.
    // Con: Harder to enforce initialization; hidden dependencies.
    public class PropertyInjectionDemo
    {
        // In real web apps, Property Injection often requires manual assignment or specific DI libraries (like Autofac).
        // Standard MS DI container primarily supports Constructor Injection.
        public ILoggerService Logger { get; set; } = null!;

        public string ProcessData()
        {
            if (Logger == null) return "Error: Logger not provided!";
            return Logger.Log("Processed via Property (Setter) Injection");
        }
    }

    // 3. METHOD INJECTION
    // Dependencies are passed as arguments to a specific method.
    // Pro: Useful when only one specific method needs a dependency, or when dependency varies per call.
    public class MethodInjectionDemo
    {
        public string ProcessData(ILoggerService logger)
        {
            return logger.Log("Processed via Method Injection");
        }
    }

    /// <summary>
    /// Service Lifetimes in .NET:
    /// - Transient: Created every time they are requested.
    /// - Scoped: Created once per client request (within a single HTTP request).
    /// - Singleton: Created once the first time they are requested, shared globally.
    /// </summary>
    public interface ILifetimeService
    {
        Guid Id { get; }
    }

    public class TransientService : ILifetimeService { public Guid Id { get; } = Guid.NewGuid(); }
    public class ScopedService : ILifetimeService { public Guid Id { get; } = Guid.NewGuid(); }
    public class SingletonService : ILifetimeService { public Guid Id { get; } = Guid.NewGuid(); }
}
