using System;
using System.Data.Linq;

namespace CajaComun.Datos
{
    [Serializable]
    public abstract class LINQEntityBase
    {
        public virtual void BeforeSubmit(CajaDataContext dc, ChangeAction action) { }
        public virtual void AfterSubmit(CajaDataContext dc, ChangeAction action) { }
    }
}
