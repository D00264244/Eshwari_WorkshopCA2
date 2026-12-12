using NUnit.Framework;
using WorkshopCA2App.Models;

namespace WorkshopCA2Tests
{
    public class RegistrationTests
    {
        [TestCase(22, true)]
        [TestCase(0, false)]
        [TestCase(121, false)]
        public void IsValidAgeChecksAllowedRange(int age, bool expected)
        {
            bool result = Registration.IsValidAge(age);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}