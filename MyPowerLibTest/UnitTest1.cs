using Xunit;
using MyPowerLib;

namespace MyPowerLibTest
{
    public class UnitTest1
    {
        [Fact]
        public void Power_TwoNumbers_Works()
        {
            Assert.Equal(8, Power.MyPow(2, 3));
        }

        [Fact]
        public void Power_ThreeNumbers_Works()
        {
            Assert.Equal(4096, Power.MyPow(2, 3, 4));
        }
    }
}
