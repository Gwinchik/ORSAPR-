namespace HangerPlugin.Core.Tests
{
    using System.Linq;
    using NUnit.Framework;

    [TestFixture]
    public class ThreadStandardTests
    {
        [Test]
        public void All_ContainsThreadsInAscendingOrder()
        {
            Assert.That(
                ThreadStandard.All.Select(thread => thread.ToString()),
                Is.EqualTo(new[] { "M8x1", "M10x1", "M12x1", "M14x1.5" }));
            Assert.That(
                ThreadStandard.All.Select(thread => thread.Diameter),
                Is.EqualTo(new[] { 8.0, 10.0, 12.0, 14.0 }));
        }
    }
}
