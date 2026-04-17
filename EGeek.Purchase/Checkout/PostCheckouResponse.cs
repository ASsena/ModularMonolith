namespace EGeek.Purchase.Checkout
{
    public static partial class PostCheckoutUseCase
    {
        internal record PostCheckouResponse(bool Approved, string reason);       
    }
}
