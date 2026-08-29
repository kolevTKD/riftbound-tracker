using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RiftboundTracker.Models;

public partial class CollectionEntry
{
    [Key]
    public int CardId { get; set; }

    public int Quantity { get; set; }

    public int FoilQuantity { get; set; }

    [ForeignKey("CardId")]
    [InverseProperty("CollectionEntry")]
    public virtual Card Card { get; set; } = null!;
}
