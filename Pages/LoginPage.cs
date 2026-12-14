using OpenQA.Selenium;

namespace CsharpStore.Pages
{
    public class LoginPage : BasePage
    {
        private readonly By _email = By.Id("field-email");
        private readonly By _password = By.Id("field-password");
        private readonly By _submit = By.Id("submit-login");
        private readonly By _signOut = By.CssSelector("a.logout");
        private readonly By _error = By.CssSelector(".alert-danger");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void Open()
        {
            base.Open("?controller=authentication");
        }

        public void Login(string email, string password)
        {
            Type(_email, email);
            Type(_password, password);
            Click(_submit);
            WaitForPageLoad();
        }

        public bool IsLoggedIn() => IsVisible(_signOut);

        public string ErrorMessage => TextOf(_error);

        /// <summary>True when the browser itself blocks an empty email (HTML "required" attribute).</summary>
        public bool IsEmailRequired => WaitForVisible(_email).GetDomAttribute("required") != null;

        public bool IsPasswordRequired => WaitForVisible(_password).GetDomAttribute("required") != null;
    }
}
