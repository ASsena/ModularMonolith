namespace EGeek.Purchase.Checkout
{
    public static partial class PostCheckoutUseCase
    {
        internal record PostCheckouRequest(string ZipCode, string CardNumber, string CardholderName, DateTime ExpirationDate, string Cvv);       
    }
}
