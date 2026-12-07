using Lab8Capstone.Core;
using Lab8Capstone.Data;
using Lab8Capstone.Pages;
using Lab8Capstone.Utilities;

namespace Lab8Capstone.Tests
{
    [TestFixture]
    public class LoginTests : BaseTest
    {
        [Test]
        public void Login_WithValidCredentials_ShouldNavigateToInventory()
        {
            UserCredentials validUser = TestDataReader.Data.ValidUser;
            string expectedTitle = TestDataReader.Data.Products.ExpectedInventoryTitle;

            LoginPage loginPage = new(Driver);
            TestLogger.Info($"Logging in with valid user '{validUser.Username}'");
            InventoryPage inventoryPage = loginPage.LoginAs(validUser.Username, validUser.Password);

            Assert.Multiple(() =>
            {
                Assert.That(inventoryPage.IsLoaded(), Is.True, "Inventory page should be loaded.");
                Assert.That(inventoryPage.GetTitle(), Is.EqualTo(expectedTitle));
                Assert.That(inventoryPage.GetProductCount(), Is.GreaterThan(0));
            });
        }

        [Test]
        public void Login_WithLockedOutUser_ShouldDisplayLockedError()
        {
            InvalidLoginCase lockedUser = TestDataReader.Data.LockedUser;

            LoginPage loginPage = new(Driver);
            TestLogger.Info($"Attempting login with locked user '{lockedUser.Username}'");
            loginPage.LoginAs(lockedUser.Username, lockedUser.Password);

            Assert.Multiple(() =>
            {
                Assert.That(loginPage.IsErrorDisplayed(), Is.True, "Error message should be displayed.");
                Assert.That(loginPage.GetErrorMessage(), Does.Contain(lockedUser.ExpectedError));
            });
        }

        [TestCaseSource(typeof(TestDataReader), nameof(TestDataReader.GetInvalidLoginCases))]
        public void Login_WithInvalidCredentials_ShouldDisplayExpectedError(InvalidLoginCase testCase)
        {
            LoginPage loginPage = new(Driver);
            TestLogger.Info($"Running invalid login case: {testCase.CaseName}");
            loginPage.LoginAs(testCase.Username, testCase.Password);

            Assert.Multiple(() =>
            {
                Assert.That(loginPage.IsErrorDisplayed(), Is.True, "Error message should be displayed.");
                Assert.That(loginPage.GetErrorMessage(), Does.Contain(testCase.ExpectedError));
            });
        }
    }
}
