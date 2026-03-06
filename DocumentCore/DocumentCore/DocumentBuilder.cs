using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentCore
{
    public class DocumentBuilder
    {
        private List<IBlock> _blocks = new List<IBlock>();

        public void AddBlock(IBlock block) => _blocks.Add(block);

        public void RemoveBlock(int index)
        {
            if (index >= 0 && index < _blocks.Count)
                _blocks.RemoveAt(index);
        }

        public List<IBlock> GetBlocks() => _blocks;

        public string Build()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var block in _blocks)
            {
                sb.Append(block.Render());
            }
            return sb.ToString();
        }
    }
}
