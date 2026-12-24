using System;
using System.Collections.Generic;
using Xunit;
using _26ege;


namespace Test26
{
    public class UnitTest1
    {
        [Theory]
        [InlineData("00:00:00", true)]
        [InlineData("11:59:59", true)]
        [InlineData("12:00:00", false)]
        [InlineData("23:59:59", false)]
        public void IsBeforeDeadlineWorks(string time, bool expected)
        {
            var t = new TimeStamp(time);
            Assert.Equal(expected, t.IsBeforeDeadline());
        }

        [Fact]
        public void FullLineClientIdIsCorrect()
        {
            var f = new FullLine("01:01:01 101 20000");
            Assert.Equal(101, f.Client.ID);
        }

        [Fact]
        public void FullLine_Parse_ClientIdIsCorrect()
        {
            var f = new FullLine("01:01:01 101 20000");
            Assert.Equal(101, f.Client.ID);
        }

        [Fact]
        public void FullLine_Parse_Time()
        {
            var f = new FullLine("01:02:03 101 20000");
            Assert.Equal(3, f.Time.Seconds);
        }

    }
}