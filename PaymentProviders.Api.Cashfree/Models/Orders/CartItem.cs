using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Each item in the cart.</summary>
public class CartItem
{
    /// <summary>Unique identifier of the item.</summary>
    [JsonProperty("item_id")]
    public string? ItemId { get; set; }

    /// <summary>Name of the item.</summary>
    [JsonProperty("item_name")]
    public string? ItemName { get; set; }

    /// <summary>Description of the item.</summary>
    [JsonProperty("item_description")]
    public string? ItemDescription { get; set; }

    /// <summary>Tags attached to that item.</summary>
    [JsonProperty("item_tags")]
    public List<string>? ItemTags { get; set; }

    /// <summary>Item details url.</summary>
    [JsonProperty("item_details_url")]
    public string? ItemDetailsUrl { get; set; }

    /// <summary>Item image url.</summary>
    [JsonProperty("item_image_url")]
    public string? ItemImageUrl { get; set; }

    /// <summary>Original price.</summary>
    [JsonProperty("item_original_unit_price")]
    public decimal? ItemOriginalUnitPrice { get; set; }

    /// <summary>Discounted Price.</summary>
    [JsonProperty("item_discounted_unit_price")]
    public decimal? ItemDiscountedUnitPrice { get; set; }

    /// <summary>Currency of the item.</summary>
    [JsonProperty("item_currency")]
    public string? ItemCurrency { get; set; }

    /// <summary>Quantity if that item.</summary>
    [JsonProperty("item_quantity")]
    public decimal? ItemQuantity { get; set; }

    /// <summary>Variant identifier of the item.</summary>
    [JsonProperty("item_variant_id")]
    public string? ItemVariantId { get; set; }
}
