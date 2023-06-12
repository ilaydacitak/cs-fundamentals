using System.Collections.Generic;
using System.Linq;


namespace MainDAL
{
    public class Dal
    {
        LogoDBEntities sbtEntity = new LogoDBEntities();
        public List<TBLKRTMAS> List()
        {
             return sbtEntity.TBLKRTMAS.ToList();
        }
        public TBLKRTMAS speList(TBLKRTMAS certain)
        {

            /*List<TBLKRTMAS> certain = sbtEntity.TBLKRTMAS.Where(s => s.INCKEYNO == id)
                                                .FirstOrDefault<TBLKRTMAS>();*/
            return certain;
        }

        public void Add(TBLKRTMAS tbl)
        {
            sbtEntity.TBLKRTMAS.Add(tbl);

            sbtEntity.SaveChangesAsync();

        }

        public void Update(int id, TBLKRTMAS tbl)
        {
            TBLKRTMAS specific = sbtEntity.TBLKRTMAS.Where(s => s.INCKEYNO == id)
                                                .FirstOrDefault<TBLKRTMAS>();


            if (specific != null)
            {

                specific.KRTKODU = tbl.KRTKODU;
                specific.ACIKLAMA = tbl.ACIKLAMA;
                specific.NETBANKAKODU = tbl.NETBANKAKODU;
                specific.KRTTIPINCKEYNO = tbl.KRTTIPINCKEYNO;
                specific.KAYITYAPANKUL = tbl.KAYITYAPANKUL;
                specific.KAYITTARIHI = tbl.KAYITTARIHI;
                specific.DUZELTMEYAPANKUL = tbl.DUZELTMEYAPANKUL;
                specific.DUZELTMETARIHI = tbl.DUZELTMETARIHI;
                specific.C_YEDEK1 = tbl.C_YEDEK1;
                specific.C_YEDEK2 = tbl.C_YEDEK2;
                specific.I_YEDEK1 = tbl .I_YEDEK1;
                specific.I_YEDEK2 = tbl.I_YEDEK2;
                specific.F_YEDEK1 = tbl.F_YEDEK1;
                specific.F_YEDEK2 = tbl.F_YEDEK2;
                specific.D_YEDEK1 = tbl.D_YEDEK1;
                specific.D_YEDEK2 = (tbl.D_YEDEK2) ;
                specific.V_YEDEK1 = (tbl.V_YEDEK1) ;
                specific.V_YEDEK2 = (tbl.V_YEDEK2) ;


            }

            sbtEntity.SaveChanges();
        }

        public void Delete(int id)
        {

            TBLKRTMAS removeList = sbtEntity.TBLKRTMAS.Where(s => s.INCKEYNO == id)
                                                .FirstOrDefault<TBLKRTMAS>();
            if (removeList != null)
            {
                sbtEntity.TBLKRTMAS.Remove(removeList);

            }
            sbtEntity.SaveChanges();


        }



    }
}

