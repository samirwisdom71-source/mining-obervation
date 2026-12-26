namespace MiningObservatory.TEST
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

      
        public void Test1()
        {
            Assert.Equals(1, 0);
        }  

        [Test]
        public void Test2()
        {
            Assert.Equals(1, 1);
        }
    }
}