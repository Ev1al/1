using Xunit;
using _4Form;

namespace _4Form.Tests
{
    public class Form1Tests
    {
        // Тест 1: Проверка валидного ввода
        [Fact]
        public void IsValidInput_WithValidLoginAndPassword_ReturnsTrue()
        {
            // Arrange
            var form = new Form1();
            string login = "admin";
            string password = "secret123";

            // Act
            bool result = form.IsValidInput(login, password);

            // Assert
            Assert.True(result);
        }

        // Тест 2: Проверка пустого логина
        [Fact]
        public void IsValidInput_WithEmptyLogin_ReturnsFalse()
        {
            // Arrange
            var form = new Form1();
            string login = "";
            string password = "secret123";

            // Act
            bool result = form.IsValidInput(login, password);

            // Assert
            Assert.False(result);
        }

        // Тест 3: Проверка роли "admin" → "Form2"
        [Fact]
        public void GetTargetFormName_ForAdmin_ReturnsForm2()
        {
            // Arrange
            var form = new Form1();
            string login = "ADMIN"; // регистр не важен

            // Act
            string result = form.GetTargetFormName(login);

            // Assert
            Assert.Equal("Form2", result);
        }

        // Тест 4: Проверка неизвестного пользователя → null
        [Fact]
        public void GetTargetFormName_ForUnknownUser_ReturnsNull()
        {
            // Arrange
            var form = new Form1();
            string login = "superuser";

            // Act
            string result = form.GetTargetFormName(login);

            // Assert
            Assert.Null(result);
        }

        // Тест 5: Логин длиннее 20 символов → true
        [Fact]
        public void IsLoginTooLong_With21Chars_ReturnsTrue()
        {
            // Arrange
            var form = new Form1();
            string login = "123456789012345678901"; // 21 символ

            // Act
            bool result = form.IsLoginTooLong(login);

            // Assert
            Assert.True(result);
        }

        // Тест 6: Логин ровно 20 символов → false
        [Fact]
        public void IsLoginTooLong_With20Chars_ReturnsFalse()
        {
            // Arrange
            var form = new Form1();
            string login = "12345678901234567890"; // 20 символов

            // Act
            bool result = form.IsLoginTooLong(login);

            // Assert
            Assert.False(result);
        }
    }
}