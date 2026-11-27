using Tyuiu.BrovinII.Sprint1.Task7.V26.Lib;

namespace Tyuiu.BrovinII.Sprint1.Task7.V26.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            Assert.AreEqual(0.625, ds.Calculate(2, 2));
        }
    }
}
