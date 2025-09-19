using System.ComponentModel.DataAnnotations;

namespace XMLValidator.Models
{
    public class XMLandSchemaFileUpload
    {
        [Display(Name = "XML File")]
        public IFormFile? XmlFile { get; set; }
        
        [Display(Name = "Schema File")]
        public IFormFile? SchemaFile { get; set; }
    }
}
