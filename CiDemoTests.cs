using NUnit.Framework;

namespace SeleniumTest
{
    public class CiDemoTests
    {
        [Test]
        public void Test_CI_Demo()
        {
            Assert.That(1 + 1, Is.EqualTo(3)); // cố tình sai
        }
    }
}
