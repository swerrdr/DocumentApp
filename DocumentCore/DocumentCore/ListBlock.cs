using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentCore
{
    public class ListBlock : IBlock
    {
        private List<string> _items = new List<string>();

        public string GetName() => $"Список ({_items.Count} по Changing.)";

        public void SetContent(string content)
        {
            _items.Clear();
            if (!string.IsNullOrEmpty(content))
            {
                // Разделяем введенный текст на строки (стр. 7 PDF)
                string[] lines = content.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        _items.Add(line.Trim());
                }
            }
        }

        public string Render()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var item in _items)
            {
                sb.AppendLine($"- {item}");
            }
            return sb.ToString();
        }
    }
}
