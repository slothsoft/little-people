using System.Reflection;

namespace LP.Services;

public static class AssemblyUtils {

    private static readonly IDictionary<Assembly, ICollection<Assembly>> ReferencedAssemblies = new Dictionary<Assembly, ICollection<Assembly>>();

    public static IGameComponent[] FetchGameComponents(
        this AppDomain appDomain,
        Assembly? startAssembly = null)
    {
        return AppDomain.CurrentDomain
            .GetReferencedAssemblies(startAssembly: startAssembly, namePredicate: name => name.FullName.StartsWith("LP"))
            .SelectMany(a => a.GetTypes())
            .Where(t => typeof(IGameComponent).IsAssignableFrom(t) && t is {IsInterface: false, IsAbstract: false})
            .Select(t => (IGameComponent) Activator.CreateInstance(t)!)
            .ToArray();
    }
    
    public static IEnumerable<Assembly> GetReferencedAssemblies(
        this AppDomain appDomain,
        Assembly? startAssembly = null,
        Func<Assembly, bool>? assemblyPredicate = null,
        Func<AssemblyName, bool>? namePredicate = null) {
        startAssembly ??= Assembly.GetEntryAssembly()!;

        if (ReferencedAssemblies.TryGetValue(startAssembly, out var value)) {
            return value;
        }

        assemblyPredicate ??= _ => true;
        namePredicate ??= _ => true;

        var result = new Dictionary<string, Assembly>();

        var stack = new Stack<Assembly>();
        stack.Push(startAssembly);

        do {
            var poppedAssembly = stack.Pop();

            if (!assemblyPredicate(poppedAssembly)) {
                continue;
            }

            result[poppedAssembly.FullName!] = poppedAssembly;

            foreach (var reference in poppedAssembly.GetReferencedAssemblies()) {
                if (!result.ContainsKey(reference.FullName) && namePredicate(reference)) {
                    stack.Push(appDomain.Load(reference));
                }
            }
        } while (stack.Count > 0);

        ReferencedAssemblies[startAssembly] = result.Values;
        return result.Values;
    }
}