namespace PhoenixRewards.Services;

public sealed record RewardCalculation(
    decimal RewardDiscountAmount,
    decimal EligibleBalanceAfter,
    decimal TotalAmountAfterDiscount)
{
    public decimal EligibleBalanceEarned { get; init; }
    public decimal EligibleBalanceChange { get; init; }
}

public static class RewardTransactionCalculator
{
    public const decimal RewardThreshold = 100m;
    public const decimal RewardDiscount = 15m;

    public static bool CanRedeemReward(decimal eligibleBalance, decimal eligibleAmount)
    {
        return eligibleBalance >= RewardThreshold && eligibleAmount >= RewardDiscount;
    }

    public static RewardCalculation Calculate(
        decimal eligibleBalance,
        decimal eligibleAmount,
        decimal totalAmount,
        bool redeemReward)
    {
        if (eligibleBalance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(eligibleBalance));
        }

        if (eligibleAmount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(eligibleAmount));
        }

        if (totalAmount < eligibleAmount)
        {
            throw new ArgumentException("Total amount cannot be less than the eligible amount.", nameof(totalAmount));
        }

        if (redeemReward && !CanRedeemReward(eligibleBalance, eligibleAmount))
        {
            throw new InvalidOperationException("A reward can only be redeemed when the eligible balance is at least $100 and eligible purchases total at least $15.");
        }

        var discount = redeemReward ? RewardDiscount : 0m;
        var eligibleBalanceEarned = eligibleAmount - discount;
        var balanceAfter = eligibleBalance
            - (redeemReward ? RewardThreshold : 0m)
            + eligibleBalanceEarned;

        return new RewardCalculation(
            discount,
            balanceAfter,
            totalAmount - discount)
        {
            EligibleBalanceEarned = eligibleBalanceEarned,
            EligibleBalanceChange = balanceAfter - eligibleBalance
        };
    }
}
