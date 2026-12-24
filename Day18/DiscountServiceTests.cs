
using System;
using NUnit.Framework;

// DISCOUNT SERVICE
public class DiscountService
{
    public decimal ApplyDiscount(
        decimal price,
        decimal couponDiscount,
        decimal loyaltyDiscount)
    {
        if (price < 0 ||
            couponDiscount < 0 ||
            loyaltyDiscount < 0)
        {
            throw new ArgumentException(
                "Values cannot be negative.");
        }

        decimal totalDiscount =
            couponDiscount + loyaltyDiscount;

        decimal maximumDiscount = price * 0.30m;

        totalDiscount = Math.Min(
            totalDiscount,
            maximumDiscount);

        return price - totalDiscount;
    }
}

// NUNIT TEST CASES
[TestFixture]
public class DiscountServiceTests
{
    private DiscountService service = null!;

    [SetUp]
    public void Setup()
    {
        service = new DiscountService();
    }

    // TEST 1: Coupon and loyalty together
    [Test]
    public void ApplyDiscount_CouponAndLoyalty_ShouldNotApplyTwice()
    {
        decimal result = service.ApplyDiscount(
            1000, 100, 50);

        Assert.That(result, Is.EqualTo(850));
    }

    // TEST 2: Coupon only
    [Test]
    public void ApplyDiscount_CouponOnly()
    {
        decimal result = service.ApplyDiscount(
            1000, 100, 0);

        Assert.That(result, Is.EqualTo(900));
    }

    // TEST 3: Loyalty only
    [Test]
    public void ApplyDiscount_LoyaltyOnly()
    {
        decimal result = service.ApplyDiscount(
            1000, 0, 50);

        Assert.That(result, Is.EqualTo(950));
    }

    // TEST 4: Discount cap
    [Test]
    public void ApplyDiscount_ShouldNotExceedThirtyPercent()
    {
        decimal result = service.ApplyDiscount(
            1000, 200, 200);

        Assert.That(result, Is.EqualTo(700));
    }

    // TEST 5: Discount below cap
    [Test]
    public void ApplyDiscount_BelowCap()
    {
        decimal result = service.ApplyDiscount(
            1000, 100, 100);

        Assert.That(result, Is.EqualTo(800));
    }

    // TEST 6: Negative discount
    [Test]
    public void ApplyDiscount_NegativeDiscount_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            service.ApplyDiscount(1000, -100, 50));
    }

    // TEST 7: Zero discount
    [Test]
    public void ApplyDiscount_ZeroDiscount()
    {
        decimal result = service.ApplyDiscount(
            1000, 0, 0);

        Assert.That(result, Is.EqualTo(1000));
    }

    // TEST 8: Zero price
    [Test]
    public void ApplyDiscount_ZeroPrice()
    {
        decimal result = service.ApplyDiscount(
            0, 0, 0);

        Assert.That(result, Is.EqualTo(0));
    }

    // TEST 9: High discount
    [Test]
    public void ApplyDiscount_HighDiscount_ShouldApplyCap()
    {
        decimal result = service.ApplyDiscount(
            1000, 800, 500);

        Assert.That(result, Is.EqualTo(700));
    }

    // TEST 10: Negative price
    [Test]
    public void ApplyDiscount_NegativePrice_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            service.ApplyDiscount(-1000, 100, 50));
    }

    // TEST 11: Exact discount cap
    [Test]
    public void ApplyDiscount_ExactThirtyPercent()
    {
        decimal result = service.ApplyDiscount(
            1000, 200, 100);

        Assert.That(result, Is.EqualTo(700));
    }

    // TEST 12: Strong assertion
    [Test]
    public void ApplyDiscount_ShouldReturnCorrectFinalPrice()
    {
        decimal result = service.ApplyDiscount(
            1000, 100, 50);

        Assert.That(result, Is.EqualTo(850));
    }
}
