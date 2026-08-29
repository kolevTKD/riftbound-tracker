using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RiftboundTracker.Models;

[Index("SetId", "SequenceNumber", "VariantSuffix", Name = "UQ_Cards_Set_Sequence_Variant", IsUnique = true)]
public partial class Card
{
    [Key]
    public int CardId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string CardName { get; set; } = null!;

    public int SetId { get; set; }

    public int SequenceNumber { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string CardType { get; set; } = null!;

    public int? EnergyCost { get; set; }

    public int? PowerCost { get; set; }

    public int? Might { get; set; }

    [Unicode(false)]
    public string? Effect { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string Rarity { get; set; } = null!;

    public bool IsAltArt { get; set; }

    public bool IsSigned { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? VariantSuffix { get; set; }

    [InverseProperty("Card")]
    public virtual CollectionEntry? CollectionEntry { get; set; }

    [ForeignKey("SetId")]
    [InverseProperty("Cards")]
    public virtual Set Set { get; set; } = null!;
}
