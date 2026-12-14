using CsharpStore.Pages;
using NUnit.Framework;

namespace CsharpStore.Tests
{
    [TestFixture]
    public class LoginTests : BaseTest
    {
        // A customer account on the shared demo store
        private const string ValidEmail = "test@test.com";
        private const string ValidPassword = "test123";

        [Test]
        [Category("Smoke")]
        [Description("The home page opens with the store title and lists products")]
        public void HomePage_Opens_WithTitleAndProducts()
        {
            var home = new HomePage(Driver);

            Step("Open the home page");
            home.Open();

            Assert.Multiple(() =>
            {
                Assert.That(Driver.Title, Is.EqualTo("Test Store"));
                Assert.That(home.ProductCount, Is.GreaterThan(0), "The home page should list products");
            });
        }

        [Test]
        [Category("Smoke")]
        [Description("A registered customer can log in")]
        public void Login_WithValidCredentials_ShowsSignOut()
        {
            var login = new LoginPage(Driver);

            Step("Open the login page");
            login.Open();
            Step($"Log in as {ValidEmail}");
            login.Login(ValidEmail, ValidPassword);

            Assert.That(login.IsLoggedIn(), Is.True, "The Sign out link should appear after logging in");
        }

        [Test]
        [Category("Regression")]
        [Description("A wrong password shows an error and does not log in")]
        public void Login_WithWrongPassword_ShowsAuthenticationError()
        {
            var login = new LoginPage(Driver);

            Step("Open the login page");
            login.Open();
            Step("Log in with a wrong password");
            login.Login(ValidEmail, "WrongPass123");

            Assert.Multiple(() =>
            {
                Assert.That(login.ErrorMessage, Is.EqualTo("Authentication failed."));
                Assert.That(login.IsLoggedIn(), Is.False, "The user must not be logged in");
            });
        }

        [Test]
        [Category("Regression")]
        [Description("Empty email and password are blocked by the browser before the form is sent")]
        public void Login_WithEmptyFields_IsBlocked()
        {
            var login = new LoginPage(Driver);

            Step("Open the login page");
            login.Open();

            Assert.Multiple(() =>
            {
                Assert.That(login.IsEmailRequired, Is.True, "The email field should be marked required");
                Assert.That(login.IsPasswordRequired, Is.True, "The password field should be marked required");
            });

            Step("Click Sign in with both fields empty");
            login.Login("", "");

            Assert.Multiple(() =>
            {
                Assert.That(Driver.Url, Does.Contain("controller=authentication"), "The user should stay on the login page");
                Assert.That(login.IsLoggedIn(), Is.False, "The user must not be logged in");
            });
        }
    }
}
