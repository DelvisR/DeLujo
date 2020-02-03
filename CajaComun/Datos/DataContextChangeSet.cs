using System.Data.Linq;

namespace CajaComun.Datos
{
    public struct DataContextChangeSet
    {
        public ChangeAction Tipo { get; set; }
        public object LinqObject { get; set; }
        public LINQEntityBase Entity
        {
            get { return LinqObject as LINQEntityBase; }
        }
        public ModifiedMemberInfo[] ModifyProperties { get; set; }
    }
}
