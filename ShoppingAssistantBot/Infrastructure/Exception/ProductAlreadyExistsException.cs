public class ProductAlreadyExistsException : Exception
{
    public string ProductName { get; }
    public string ErrorKey { get; }

    public ProductAlreadyExistsException(string productName, string errorKey, string message) : base(message)
    {
        ProductName = productName;
        ErrorKey = errorKey;
    }
}