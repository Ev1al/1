using Microsoft.VisualStudio.TestTools.UnitTesting;
using _4Form;

namespace _4Form.Tests
{
    [TestClass]
    public class Form1Tests
    {
        // 🧪 Проверка: IsValidInput — валидные данные
        [TestMethod]
        public void IsValidInput_ValidLoginAndPassword_ReturnsTrue()
        {
            // Arrange
            var form = new Form1();
            string login = "admin";
            string password = "admin";

            // Act
            bool result = form.IsValidInput(login, password);

            // Assert
            Assert.IsTrue(result);
        }

        // 🧪 Проверка: IsValidInput — null значения
        [TestMethod]
        public void IsValidInput_NullLoginAndPassword_ReturnsFalse()
        {
            // Arrange
            var form = new Form1();

            // Act
            bool result = form.IsValidInput(null, null);

            // Assert
            Assert.IsFalse(result);
        }

        // 🧪 Проверка: GetTargetFormName — для "admin"
        [TestMethod]
        public void GetTargetFormName_AdminLogin_ReturnsForm2()
        {
            // Arrange
            var form = new Form1();
            string login = "admin";

            // Act
            string result = form.GetTargetFormName(login);

            // Assert
            Assert.AreEqual("Form2", result);
        }

        // 🧪 Проверка: GetTargetFormName — для "klad" (регистронезависимо)
        [TestMethod]
        public void GetTargetFormName_KladWithDifferentCase_ReturnsForm3()
        {
            // Arrange
            var form = new Form1();
            string login = "Klad"; // Проверяем регистронезависимость

            // Act
            string result = form.GetTargetFormName(login);

            // Assert
            Assert.AreEqual("Form3", result);
        }

        // 🧪 Проверка: GetTargetFormName — для несуществующего логина
        [TestMethod]
        public void GetTargetFormName_UnknownLogin_ReturnsNull()
        {
            // Arrange
            var form = new Form1();
            string login = "RUS";

            // Act
            string result = form.GetTargetFormName(login);

            // Assert
            Assert.IsNull(result);
        }

        // 🧪 Проверка: IsLoginTooLong — логин длиной 21 символ
        [TestMethod]
        public void IsLoginTooLong_LoginExceeds20Chars_ReturnsTrue()
        {
            // Arrange
            var form = new Form1();
            string login = "adminadminadminadminadmin"; // 25 символов

            // Act
            bool result = form.IsLoginTooLong(login);

            // Assert
            Assert.IsTrue(result);
        }
    }
}