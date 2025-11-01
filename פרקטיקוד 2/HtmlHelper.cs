using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace פרקטיקוד_2
{
    internal class HtmlHelper
    {
        private readonly static HtmlHelper instance= new HtmlHelper();
        public static HtmlHelper Instance => instance;
        private HtmlHelper()
        {
            var content1 = File.ReadAllText("seed/HtmlTags.json");
            var content2 = File.ReadAllText("seed/HtmlVoidTags.json");
            arr1 = JsonSerializer.Deserialize<string[]>(content1);
            arr2 = JsonSerializer.Deserialize<string[]>(content2);
        }

        public string[] arr1 { get; set; }
        public string[] arr2 { get; set; }
        
    }
}
