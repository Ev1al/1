using Xunit;
using _4Form;

namespace _4Form.Tests
{
    public class Form1Tests
    {
        [Fact]
        public void IsValidInput_WithValidLoginCredentials_ReturnsTrue()
        {
            var form = new Form1();
            Assert.True(form.IsValidInput("admin", "pass"));
        }

        [Fact]
        public void IsValidInput_WithEmptyLogin_ReturnsFalse()
        {
            var form = new Form1();
            Assert.False(form.IsValidInput("", "pass"));
        }

        [Fact]
        public void GetTargetFormName_ForAdmin_ReturnsForm2()
        {
            var form = new Form1();
            Assert.Equal("Form2", form.GetTargetFormName("ADMIN"));
        }

        [Fact]
        public void GetTargetFormName_ForUnknownUser_ReturnsNull()
        {
            var form = new Form1();
            Assert.Null(form.GetTargetFormName("unknown"));
        }

        [Fact]
        public void IsLoginTooLong_With21Chars_ReturnsTrue()
        {
            var form = new Form1();
            string login = new string('x', 21);
            Assert.True(form.IsLoginTooLong(login));
        }

        [Fact]
        public void IsLoginTooLong_With20Chars_ReturnsFalse()
        {
            var form = new Form1();
            string login = new string('x', 20);
            Assert.False(form.IsLoginTooLong(login));
        }
    }
}