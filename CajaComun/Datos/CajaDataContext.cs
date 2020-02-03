using System.Data.Linq;
using System.Linq;
using System.Linq.Dynamic;

namespace CajaComun.Datos
{
    public partial class CajaDataContext
    {
        public TipoSubmit Tipo { get; set; }

        public string[] CamposBitacora { get; set; }

        partial void OnCreated()
        {
            Connection.ConnectionString = DataHelper.ObtenerCadenaConexion();
            
            CommandTimeout = 0;

            Tipo = TipoSubmit.CamposControlyBitacora;
        }

        public void SubmitChanges(TipoSubmit tipo, params string[] camposBitacora)
        {
            Tipo = tipo;

            CamposBitacora = camposBitacora;

            SubmitChanges();
        }

        public override void SubmitChanges(ConflictMode failureMode)
        {

            if (Tipo == TipoSubmit.Directo)
            {
                try
                {
                    base.SubmitChanges(ConflictMode.ContinueOnConflict);
                        
                }
                catch (ChangeConflictException cce) //Capturo los conflictos de BD y lo Escribo en la tabla Excepcion
                {
                    TrataConflicto(cce);
                }

                return;
            }

            var tablasModificadas = GetChangeSet().Inserts.Union(GetChangeSet().Updates).Union(GetChangeSet().Deletes)
                                    .Select(s => s.GetRealTableName()).Distinct().ToList();

            if (!tablasModificadas.Any() /*|| SeguridadTabla.EstaViolada(tablasModificadas.ToArray())*/) return;

            //Busco todas las tablas que pueden ser borradas en Cascada
            var tablasDependientes = DataHelper.ObtenerTablasDependientes(GetChangeSet().Deletes.Select(s => s.GetType()).Distinct().ToList());
            if (tablasDependientes.Any(s=>!tablasModificadas.Contains(s.GetRealTableName())))
                tablasModificadas.AddRange(tablasDependientes.Where(s=>!tablasModificadas.Contains(s.GetRealTableName())).Select(type => type.GetRealTableName()));

            if (!Tipo.HasFlag(TipoSubmit.SinCamposControl))
            {
                //Actualizo campos Control a las adiciones y Modificaciones y Disparo el Evento BeforeSubmit
                DataHelper.ActualizarCamposControl(GetChangeSet().Inserts);
                DataHelper.ActualizarCamposControl(GetChangeSet().Updates, false);
            }

            var changeSet = GetChangeSet().Inserts.Select(s => new DataContextChangeSet { Tipo = ChangeAction.Insert, LinqObject = s })
                    .Union(GetChangeSet().Updates.Select(s => new DataContextChangeSet { Tipo = ChangeAction.Update, LinqObject = s, ModifyProperties = GetTable(s.GetType()).GetModifiedMembers(s) }))
                    .Union(GetChangeSet().Deletes.Select(s => new DataContextChangeSet { Tipo = ChangeAction.Delete, LinqObject = s })).ToList();

            foreach (var cSet in changeSet)
                cSet.Entity.BeforeSubmit(this, cSet.Tipo);

            if (!Tipo.HasFlag(TipoSubmit.SinBitacora))
            {
                DataHelper.CrearBitacoraConCambios(this, changeSet, CamposBitacora);
                tablasModificadas.Add("Bitacora");
            }

            try
            {
                SeguridadTabla.BloquearTabla(tablasModificadas.ToArray());

                base.SubmitChanges(ConflictMode.ContinueOnConflict);

                //Actualizo campos Control a las adiciones y Modificaciones y Disparo el Evento BeforeSubmit
                foreach (var cSet in changeSet)
                    cSet.Entity.AfterSubmit(this, cSet.Tipo);
            }
            catch (ChangeConflictException cce) //Capturo los conflictos de BD y lo Escribo en la tabla Excepcion
            {
                TrataConflicto(cce);
            }
            finally
            {
                SeguridadTabla.DesbloquearTabla(tablasModificadas.ToArray());
            }
        }

        void TrataConflicto(ChangeConflictException cce)
        {
            var msg = cce.ToString();
            foreach (var occ in ChangeConflicts)
            {
                var metatable = Mapping.GetTable(occ.Object.GetType());
                msg += string.Format("\nTabla: {0}", metatable.TableName);
                foreach (var mcc in occ.MemberConflicts)
                {
                    msg += string.Format("\nCampo: {0}", mcc.Member.Name);
                    msg += string.Format("\nValor a Salvar: {0}", mcc.CurrentValue);
                    msg += string.Format("\nValor Original: {0}", mcc.OriginalValue);
                    msg += string.Format("\nValor en BD: {0}", mcc.DatabaseValue);
                }

                occ.Resolve(RefreshMode.KeepCurrentValues); //Fuerzo a que utilice mis valores en lugar de los de la BD
            }

            ComunExceptionHelper.AgregarException(msg);

            //Vuelvo a Salvar con el objetivo de que salve los Cambios que forcé a hacer
            base.SubmitChanges(); 
        }
    }
}
