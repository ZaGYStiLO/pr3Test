using Microsoft.VisualStudio.TestTools.UnitTesting;
using RegSys;

namespace RegSys.Tests
{
    [TestClass]
    public class RegistrationTests
    {
        private Reg valid;

        [TestInitialize]
        public void Setup()
        {
            valid = new Reg();
        }

        [TestMethod]
        public void ValidRegistration_ReturnsTrue()
        {
            bool result = valid.Val(
                "Ivan",
                "Password1!",
                "ivan@gmail.com");

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void LongUsername_ReturnsFalse()
        {
            bool result = valid.Val(
                "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",
                "Password1!",
                "ivan@gmail.com");

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ShortPassword_ReturnsFalse()
        {
            bool result = valid.Val(
                "Ivan",
                "Pass1!",
                "ivan@gmail.com");

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void PasswordWithoutUpper_ReturnsFalse()
        {
            bool result = valid.Val(
                "Ivan",
                "password1!",
                "ivan@gmail.com");

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void PasswordWithoutLower_ReturnsFalse()
        {
            bool result = valid.Val(
                "Ivan",
                "PASSWORD1!",
                "ivan@gmail.com");

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void PasswordWithoutDigit_ReturnsFalse()
        {
            bool result = valid.Val(
                "Ivan",
                "Password!",
                "ivan@gmail.com");

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void PasswordWithoutSpecial_ReturnsFalse()
        {
            bool result = valid.Val(
                "Ivan",
                "Password1",
                "ivan@gmail.com");

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void InvalidEmail_ReturnsFalse()
        {
            bool result = valid.Val(
                "Ivan",
                "Password1!",
                "ivangmail.com");

            Assert.IsFalse(result);
        }
    }
}