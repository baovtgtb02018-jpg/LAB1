namespace Lab8Capstone.Data
{
    public class TestDataRoot
    {
        public UserCredentials ValidUser { get; set; } = new();
        public InvalidLoginCase LockedUser { get; set; } = new();
        public List<InvalidLoginCase> InvalidLoginCases { get; set; } = new();
        public ProductData Products { get; set; } = new();
        public CheckoutData CheckoutInfo { get; set; } = new();
    }

    public class UserCredentials
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class InvalidLoginCase
    {
        public string CaseName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ExpectedError { get; set; } = string.Empty;

        public override string ToString() => CaseName;
    }

    public class ProductData
    {
        public string DefaultProductName { get; set; } = string.Empty;
        public string ExpectedInventoryTitle { get; set; } = string.Empty;
    }

    public class CheckoutData
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
    }
}
