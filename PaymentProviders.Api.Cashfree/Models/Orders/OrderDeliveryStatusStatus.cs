namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Delivery status of order.</summary>
public static class OrderDeliveryStatusStatus
{
    public const string AwaitingPickup = "AWAITING_PICKUP";

    public const string Cancelled = "CANCELLED";

    public const string SelfFulfilled = "SELF_FULFILLED";

    public const string PickedUp = "PICKED_UP";

    public const string Shipped = "SHIPPED";

    public const string InTransit = "IN_TRANSIT";

    public const string DelayCourierCompanyIssues = "DELAY_COURIER_COMPANY_ISSUES";

    public const string DelayIncorrectAddress = "DELAY_INCORRECT_ADDRESS";

    public const string DelaySellerIssues = "DELAY_SELLER_ISSUES";

    public const string ReachedDestinationHub = "REACHED_DESTINATION_HUB";

    public const string OutForDelivery = "OUT_FOR_DELIVERY";

    public const string Delivered = "DELIVERED";

    public const string PotentialRtoDeliveryAttempted = "POTENTIAL_RTO_DELIVERY_ATTEMPTED";

    public const string Rto = "RTO";

    public const string Lost = "LOST";

    public const string Damaged = "DAMAGED";

    public const string Untrackable404 = "UNTRACKABLE_404";

    public const string ManualInterventionBrokenUrl = "MANUAL_INTERVENTION_BROKEN_URL";

    public const string AssociatedWithReturnPickup = "ASSOCIATED_WITH_RETURN_PICKUP";

    public const string Unserviceable = "UNSERVICEABLE";
}
