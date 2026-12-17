using System;

namespace Mushka.Legacy.Domain.Models
{
    public class SearchSuppliesFilter
    {
        public string SearchKey { get; set; }
        public Guid? ProductId { get; set; }
    }
}