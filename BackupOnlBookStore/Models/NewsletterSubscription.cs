using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BackupOnlBookStore.Models
{
    public class NewsletterSubscription
    {
        public int Id { get; set; }
        [EmailAddress, Required] public string Email { get; set; }
        public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
    }
}