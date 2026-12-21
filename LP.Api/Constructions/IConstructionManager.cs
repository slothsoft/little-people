namespace LP;

public interface IConstructionProvider : IProvider<string, ConstructionDescriptor>;
public interface IConstructionRegistry : IRegistry<string, ConstructionDescriptor>;
public interface IConstructionManager : IManager<string, ConstructionDescriptor>, IConstructionProvider, IConstructionRegistry;