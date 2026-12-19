namespace LP;

public interface IPeopProvider : IProvider<string, PeopDescriptor>;
public interface IPeopRegistry : IRegistry<string, PeopDescriptor>;
public interface IPeopManager : IManager<string, PeopDescriptor>, IPeopProvider, IPeopRegistry;