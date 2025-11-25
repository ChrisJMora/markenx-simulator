using System;
using Markenx.Domain.Models;

public class Program
{
  public static void Main(string[] args)
  {
    // 1. Define dimensions
    var priceSensitivity = new DimensionDefinition("PriceSensitivity", "Reaction to price");
    var socialRecognition = new DimensionDefinition("SocialRecognition", "Need for status");

    // 2. Create consumer from documents
    DNI dni = new DNI("Carlos", "Luna", age: 25, income: 100);
    ConsumerProfile consumer = new ConsumerProfile();

    RuleEngine.ApplyDemographicRules(
        dni,
        consumer,
        priceSensitivity,
        socialRecognition
    );

    // 3. Create product
    ProductProfile product = new ProductProfile();
    product.Set(priceSensitivity, 0.7f);
    product.Set(socialRecognition, 0.8f);

    // 4. Apply a market action
    var promo = new MarketAction("Holiday Discount", "Reduces perceived price");
    promo.AddEffect(priceSensitivity, -0.5f);
    promo.AddEffect(socialRecognition, +0.1f);
    product.ApplyAction(promo);

    // 5. Compute acceptance
    float acceptance = DistanceMetric.ComputeAcceptance(consumer, product);

    Console.WriteLine($"Acceptance: {acceptance * 100f}%");
  }
}
