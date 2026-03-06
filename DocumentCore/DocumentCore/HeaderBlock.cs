namespace DocumentCore
{
    public class HeaderBlock : IBlock
    {
        private string _content = "";
        public string GetName() => string.IsNullOrEmpty(_content) ? "Заголовок" : $"Заголовок: {_content}";
        public void SetContent(string content) => _content = content;
        public string Render() => $"=== {_content} ===\r\n";
    }
}
