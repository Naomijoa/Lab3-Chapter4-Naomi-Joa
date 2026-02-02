using Xunit;
using MyRootLib;

namespace MyRootLibTest
{
    public class UnitTest1
    {
        [Fact]
        public void Add_Works()
        {
            Assert.Equal(5, Root.Add(2, 3));
        }

        [Fact]
        public void Sub_Works()
        {
            Assert.Equal(1, Root.Sub(3, 2));
        }

        [Fact]
        public void Mul_Works()
        {
            Assert.Equal(6, Root.Mul(2, 3));
        }

        [Fact]
        public void Div_Works()
        {
            Assert.Equal(2, Root.Div(6, 3));
        }
    }
}
