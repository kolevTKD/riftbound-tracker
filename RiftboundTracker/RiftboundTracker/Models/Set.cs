using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RiftboundTracker.Models;

[Index("Acronym", Name = "UQ__Sets__CE4C9173E91C9E69", IsUnique = true)]
public partial class Set
{
    [Key]
    public int SetId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SetName { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string Acronym { get; set; } = null!;

    public DateOnly? ReleaseDate { get; set; }

    public int CardsCount { get; set; }

    [InverseProperty("Set")]
    public virtual ICollection<Card> Cards { get; set; } = new List<Card>();
}
