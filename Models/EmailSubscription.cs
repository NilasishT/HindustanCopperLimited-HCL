using System;
using System.ComponentModel.DataAnnotations;

namespace Hindustancopperlimited.Models
{
    public class EmailSubscription
    {
        public int SubscriptionId { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Email { get; set; }

        public bool IsVerified { get; set; }

        public bool IsActive { get; set; }

        public string VerificationTokenHash { get; set; }

        public DateTime? TokenExpiryDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? VerifiedDate { get; set; }

        public DateTime? UnsubscribedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}