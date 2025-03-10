using System.Reflection;

namespace LP.Services;

public static class AssemblyUtils {

    private static ICollection<Assembly>? _referencedAssemblies;

    public static IEnumerable<Assembly> GetReferencedAssemblies(
        this AppDomain appDomain,
        Assembly? startAssembly = null,
        Func<Assembly, bool>? assemblyPredicate = null,
        Func<AssemblyName, bool>? namePredicate = null) {
        if (_referencedAssemblies != null) {
            return _referencedAssemblies;
        }

        startAssembly ??= Assembly.GetEntryAssembly()!;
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
            Console.WriteLine(poppedAssembly.FullName + ": " + poppedAssembly);

            foreach (var reference in poppedAssembly.GetReferencedAssemblies()) {
                if (!result.ContainsKey(reference.FullName) && namePredicate(reference)) {
                    stack.Push(appDomain.Load(reference));
                }
            }
        } while (stack.Count > 0);

        _referencedAssemblies = result.Values;
        return _referencedAssemblies;
    }
}