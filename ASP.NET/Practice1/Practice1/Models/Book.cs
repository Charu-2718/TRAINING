using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Practice1.Models
{
    public class Book
    {
        // attribute comes from DataAnnotations 

        //why no required for id?
        //It’s a non-nullable value type —
        //it always has some value (default 0),
        //so [Required] doesn’t add any validation
        public int Id { get; set; }

        [Required, StringLength(20)]//mark as [Required] and limit lengths
        public string Title { get; set; } = string.Empty;//initializing the Title property with an empty string
        //if it is null it may cause NullReferenceException 

        [Required, StringLength(15)] //mark as [Required] and limit lengths
        public string Author { get; set; } = string.Empty;

        [StringLength(200)]// limit length and could be null
        [DataType(DataType.MultilineText)]//gives a textarea in scaffolding
        public string? Description { get; set; }
    }
}
