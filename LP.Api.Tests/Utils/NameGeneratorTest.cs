namespace LP.Api.Tests.Utils;

[TestFixture]
public class NameGeneratorTest
{
    [Test]
    public void TestBirbNames()
    {
        for (var i= 0; i < 10; i++)
        {
            Console.WriteLine(NameGenerator.BirbInstance.GenerateName());
        }
    }
    
    [Test]
    public void TestSnailNames()
    {
        for (var i= 0; i < 10; i++)
        {
            Console.WriteLine(NameGenerator.SnailInstance.GenerateName());
        }
    }
    
    [Test]
    public void TestFishiNames()
    {
        for (var i= 0; i < 10; i++)
        {
            Console.WriteLine(NameGenerator.FishiInstance.GenerateName());
        }
    }
    
    [Test]
    public void TestDefaultNames()
    {
        var nameGenerator = new NameGenerator();
        for (var i= 0; i < 10; i++)
        {
            Console.WriteLine(nameGenerator.GenerateName());
        }
    }
}