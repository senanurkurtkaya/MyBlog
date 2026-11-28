using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlog.Business.Media.Markdown
{
    public static class MarkdownMediaExtractor
    {
        public static List<string>ExtractStorageKeys(string? markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
            {
                return new List<string>();
            }

            var storageKeys = new HashSet<string>(StringComparer.Ordinal);
            var document = Markdig.Markdown.Parse(markdown);

            foreach (var link in document.Descendants<LinkInline>())
            {
                var url =link.Url;

                if (string.IsNullOrWhiteSpace(url))
                {
                    continue;
                }

                if (!url.StartsWith("/media/", StringComparison.Ordinal))
                {
                    continue;
                }

                var storageKey = url.Substring("/media/".Length);

                if (string.IsNullOrWhiteSpace(storageKey))
                {
                    continue;
                }
                storageKeys.Add(storageKey);
            }
            return storageKeys.ToList();
        }       
    }
}
