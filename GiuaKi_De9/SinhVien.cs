using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiuaKi_De9
{
    internal class SinhVien
    {
        public string MSSV;
        public string Ten;

        public SinhVien()
        {
            this.MSSV = "";
            this.Ten = "";
        }
        public SinhVien(string mssv, string ten)
        {
            this.MSSV = mssv;
            this.Ten = ten;
        }
    }
}
