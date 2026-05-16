using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace BlenderTemplateManager
{
    class Program
    {
        static void Main(string[] args)
        {
            
            string filePath = "templates.json";

            
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Error: could not find " + filePath);
                Console.WriteLine("Make sure the file is in the same folder as the program.");
                return;
            }

            //read contents
            string jsonString = File.ReadAllText(filePath);

            // ??? getting stuck here
            List<ProjectTemplate> templates = JsonSerializer.Deserialize<List<ProjectTemplate>>(jsonString);

            //print-header
            Console.WriteLine("Blender Addon Template Catalog");
            Console.WriteLine("==============================");
            Console.WriteLine();

            //loop thru
            int counter = 1;
            foreach (ProjectTemplate t in templates)
            {
                Console.WriteLine("[" + counter + "] " + t.Name);
                Console.WriteLine("    Language:    " + t.Language);
                Console.WriteLine("    Author:      " + t.Author);
                Console.WriteLine("    Description: " + t.Description);
                Console.WriteLine("    Files:");

                //loop each
                foreach (TemplateFile f in t.Files)
                {
                    Console.WriteLine("      - " + f.Path + "  (" + f.Description + ")");
                }

                Console.WriteLine();
                counter = counter + 1;
            }

            Console.WriteLine("Total templates loaded: " + templates.Count);
            Console.WriteLine();
            Console.WriteLine("Press any key to exit");
            Console.ReadKey();
        }
    }

    //class creation    
    class ProjectTemplate
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public string Author { get; set; }
        public List<TemplateFile> Files { get; set; }
    }

    //another class 4 the files
    class TemplateFile
    {
        public string Path { get; set; }
        public string Description { get; set; }
    }
}