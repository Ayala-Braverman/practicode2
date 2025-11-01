using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using פרקטיקוד_2;
var html = await Load("https://forum.netfree.link:20907/");
var cleanHtml=new Regex("\\s").Replace(html," ");
var htmlLines= new Regex("<(.*?)>").Split(cleanHtml).Where(s=>s.Length>0).ToList();
HtmlElement root = new HtmlElement("html");
HtmlElement current = root;

var attributeRegex = new Regex("([a-zA-Z-]+)=\"([^\"]*)\"");


for (int i = 0; i < htmlLines.Count; i++)
{
    string line = htmlLines[i];
    var parts = line.Split(new[] { ' ' }, 2);
    string firstWord = parts[0];
    string restOfLine = parts.Length > 1 ? parts[1] : "";
    if (firstWord == "html/")
    {
        break;
    }
    if (firstWord.StartsWith("/"))
    {
        
        if (current.parent != null)
        {
            current = current.parent;
        }
    }
    
    else if (HtmlHelper.Instance.arr1.Contains(firstWord))
    {
        
        HtmlElement newElement = new HtmlElement(firstWord);
        newElement.parent = current;
        current.children.Add(newElement);
        if (!string.IsNullOrEmpty(restOfLine))
        {
            string attributesString = restOfLine.EndsWith("/") ? restOfLine.TrimEnd('/').Trim() : restOfLine;

            var matches = attributeRegex.Matches(attributesString);
            foreach (Match match in matches)
            {
                string attrName = match.Groups[1].Value;
                string attrValue = match.Groups[2].Value;

                if (attrName == "id")
                {
                    newElement.id = attrValue;
                }
                else if (attrName == "class")
                {
                    var classList = attrValue.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    newElement.classes.AddRange(classList);
                }
                else
                {
                    newElement.attributes.Add($"{attrName}=\"{attrValue}\"");
                }
            }
        }
        bool isSelfClosing = restOfLine.EndsWith("/") || HtmlHelper.Instance.arr2.Contains(firstWord);

        if (!isSelfClosing)
        {
            current = newElement;
        }
    }
    else
    { 
        current.innerHtml = line;
    }
}



async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}

var selector = Selector.Parse("li.nav-item");

HashSet<HtmlElement> matchingElements = root.FindBySelector(selector);

foreach (var el in matchingElements)
{
    Console.WriteLine(el.name + " " + el.id);
    for(int i = 0; i < el.classes.Count; i++)
    {
        Console.WriteLine(el.classes[i]);
    }
}
