using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BibliotekaAPI.Models
{
    public class Copy
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        [ForeignKey("BookId")]
        [JsonIgnore]
        public Book Book { get; set; }

        
        public string InventoryNumber { get; set; } = Guid.NewGuid().ToString().Substring(0, 8);
    }
}