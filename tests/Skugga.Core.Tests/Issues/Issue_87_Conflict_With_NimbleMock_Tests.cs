namespace Skugga.Core.Tests.Issues
{
    public class Issue_87_Conflict_With_NimbleMock_Tests
    {
        public interface IThing
        {
            bool DoSomething();
        }

        // NimbleMock 1.0.0 on NuGet does not ship NimbleMock.SourceGenerator, so NimbleMock.Mock.Of<T>().Build()
        // throws at runtime. Keeping NimbleMock calls in an unexecuted method still exercises compile-time
        // source-generator coexistence (SkuggaGenerator must ignore NimbleMock.Mock.Of / Setup / Verify).
        private static void CompileTimeOnly_NimbleMockUsage()
        {
            var nimbleMock = NimbleMock.Mock.Of<IThing>()
                .Setup(x => x.DoSomething(), true)
                .Build();
            nimbleMock.Object.DoSomething();
            nimbleMock.Verify(x => x.DoSomething()).Once();
        }

        [Fact]
        public void Verify_NimbleMockAndSkugga_CompilesAndSkuggaSucceeds()
        {
            var skugga = Mock.Create<IThing>();
            skugga.Setup(x => x.DoSomething()).Returns(true);
            skugga.DoSomething().Should().BeTrue();
            skugga.Verify(x => x.DoSomething(), Times.AtLeast(1));
        }
    }
}
