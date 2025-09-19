using Microsoft.AspNetCore.Mvc;
using NuGet.Configuration;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml;
using XMLValidator.Models;

namespace XMLValidator.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public IActionResult Index(XMLandSchemaFileUpload files) 
        {
            var errors = new List<XmlValidationError>();

            if (files.XmlFile == null || files.SchemaFile == null) //server side checking incase client side is bypassed
            {
                return BadRequest("Both XML and Schema files must be provided.");
            }

            try 
            {
                //extract the xml and xsd file
                var schemaFile = files.SchemaFile;
                var xmlFile = files.XmlFile;

                var schemaReader = XmlReader.Create(schemaFile.OpenReadStream());
                var schemaSet = new XmlSchemaSet(); //initiate a collection (an object) to hold schema files
                schemaSet.Add(null, schemaReader);


                //set the validation settings
                var settings = new XmlReaderSettings();
                settings.ValidationType = ValidationType.Schema;
                settings.Schemas = schemaSet;


                //attach the event handler to settings
                settings.ValidationEventHandler += (s, e) =>
                {
                    if (s is XmlReader xmlReader) // Check if 's' can be cast to 'XmlReader'
                    {
                        errors.Add(new XmlValidationError
                        {
                            Element = xmlReader.Name ?? "Unknown", // Use null-coalescing operator to provide a default value
                            ErrorType = e.Severity.ToString(),
                            Line = e.Exception.LineNumber,
                            Column = e.Exception.LinePosition,
                            Message = e.Message
                        });
                    }
                    else
                    {
                        // Handle the case where 's' is not an XmlReader
                        errors.Add(new XmlValidationError
                        {
                            Element = "Unknown",
                            ErrorType = "Unknown",
                            Line = 0,
                            Column = 0,
                            Message = "An unexpected error occurred during validation."
                        });
                    }
                };

                //apply the settings while reading the xml file
                using (var xmlReader = XmlReader.Create(xmlFile.OpenReadStream(), settings))
                {
                    while (xmlReader.Read()) { }
                }
            }

            catch (Exception ex)
            {
                //handle general exceptions
                return BadRequest($"An error occurred: {ex.Message}");
            }

            if (errors.Any()) 
            {
                ViewBag.ErrorMsg = $"The following errors were found when validating XML file <strong>\"{files.XmlFile.FileName}\"</strong> against the schema <strong>\"{files.SchemaFile.FileName}\"</strong>.";
                return View("ValidationResult", errors);            
            }


            errors.Clear(); //or simply use a new empty list
            ViewBag.SuccessMsg = $"No errors found when validating XML file <strong>\"{files.XmlFile.FileName}\"</strong> against the schema <strong>\"{files.SchemaFile.FileName}\"</strong>.";


            return View("ValidationResult", errors);
        }

    }
}