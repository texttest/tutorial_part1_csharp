namespace TextTest.Tutorial.Supermarket.Model;

public class Offer
{
    public Offer(SpecialOfferType offerType, Product product, double argument)
    {
        OfferType = offerType;
        Argument = argument;
        Product = product;
    }

    internal SpecialOfferType OfferType { get; }
    internal Product Product { get; }
    internal double Argument { get; }
}
