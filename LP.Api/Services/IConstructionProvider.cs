namespace LP;

public interface IConstructionProvider {
    ConstructionDescriptor Get(string id);
    IEnumerable<ConstructionDescriptor> FindAll();
}