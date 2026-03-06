using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentCore
{
    public class TableBlock : IBlock
    {
        private List<List<string>> _rows = new List<List<string>>();
        private int _columns = 0;

        public string GetName() => $"Таблица ({_rows.Count} стр.)";

        public void SetContent(string content)
        {
            _rows.Clear();
            if (string.IsNullOrEmpty(content)) return;

            string[] lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                // Разделяем ячейки по символу | или ;
                string[] cells = line.Split(new[] { '|', ';' }, StringSplitOptions.RemoveEmptyEntries);
                List<string> row = new List<string>();
                foreach (var cell in cells) row.Add(cell.Trim());

                if (row.Count > 0)
                {
                    _rows.Add(row);
                    if (row.Count > _columns) _columns = row.Count;
                }
            }
        }

        public string Render()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var row in _rows)
            {
                sb.Append("| ");
                foreach (var cell in row)
                {
                    sb.Append(cell.PadRight(15) + " | "); // Выравнивание для красоты
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
