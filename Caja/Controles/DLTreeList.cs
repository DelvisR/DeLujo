using System.Linq;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;

namespace Caja.Controles
{
    public class DLTreeList : TreeList
    {
        //protected override bool DoFilterNode(TreeListNode node)
        //{
        //    if (node.Nodes != null && node.Nodes.Count > 0)
        //    {
        //        // If any child passes filter, then don't filter parent
        //        if (node.Nodes.Cast<TreeListNode>().Any(childNode => !DoFilterNode(childNode)))
        //        {
        //            node.Visible = true;
        //            return false;
        //        }

        //    }
        //    return base.DoFilterNode(node);
        //}
    }

}
