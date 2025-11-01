using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace פרקטיקוד_2
{
    internal class HtmlElement
    {
        public string id { get; set; }
        public string name { get; set; }
        public List<string> classes { get; set; }
        public List<string> attributes { get; set; }
        public string innerHtml { get; set; }
        public HtmlElement parent { get; set; }
        public List<HtmlElement> children { get; set; }

        public HtmlElement(string name)
        {
            this.name = name;
            this.classes = new List<string>();
            this.attributes = new List<string>();
            this.children = new List<HtmlElement>();
        }

        public IEnumerable<HtmlElement> Descendants()
        {
            Queue<HtmlElement> queue = new Queue<HtmlElement>();
            HtmlElement current;
            queue.Enqueue(this);
            while (queue.Count > 0)
            {
                current = queue.Dequeue();
                yield return current;
                for (int i = 0; i < current.children.Count; i++)
                {
                    queue.Enqueue(current.children[i]);
                }
            }
        }

        public IEnumerable<HtmlElement> Ancestors()
        {
            
            HtmlElement current=this;
            while (current!=null)
            {
                yield return current;
                current = current.parent;
            }
        }

        public HashSet<HtmlElement> FindBySelector(Selector selector)
        {
            HashSet<HtmlElement> results = new HashSet<HtmlElement>();
            FindBySelector(this,selector,results);
            return results;

        }
        public void FindBySelector(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            if(selector==null||element==null)
                return;
            var des = element.Descendants();
            var filtered = des.Where(d => matched(d, selector));
            if (selector.Child == null)
            {
                foreach (var f in filtered)
                {
                    results.Add(f);
                }
            }
            foreach (HtmlElement child in filtered)
            {
                FindBySelector(child, selector.Child,results);
            }
        }
            
        private bool matched(HtmlElement e,Selector selector)
        {
            if (selector.Id == e.id && selector.TagName == e.name && selector.Classes.Count == e.classes.Count)
            {
                foreach (string c in e.classes)
                {
                    if (!selector.Classes.Contains(c))
                    {
                        return false;
                    }
                }
            }
            else
                return false;   
            return true;
        }
    }
}
